using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Proyecto
{
    // DAO para la tabla 'ventas' (nro_factura PK, forma_pago, iva, total, id_cliente)
    public static class VentaDAO
    {
        // Inserta una venta. Recibe DNI del cliente para resolver Id_cliente.
        // Lanza InvalidOperationException si el cliente no existe.
        public static void Agregar(string dniCliente, Venta venta)
        {
            if (venta == null) throw new ArgumentNullException(nameof(venta));
            if (string.IsNullOrWhiteSpace(dniCliente)) throw new ArgumentException("DNI del cliente es obligatorio.");
            if (string.IsNullOrWhiteSpace(venta.FormaPago)) throw new ArgumentException("Forma de pago obligatoria.");

            using (var conexion = Conexion.ObtenerConexion())
            {
                if (conexion.State != ConnectionState.Open) conexion.Open();

                // Obtener id_cliente a partir del dni (ahora consulta la tabla clientes)
                int idCliente = ObtenerIdClientePorDNI(conexion, dniCliente);
                if (idCliente <= 0)
                    throw new InvalidOperationException("No se encontró cliente con el DNI indicado.");

                using (var cmd = new MySqlCommand("INSERT INTO ventas (forma_pago, iva, total, id_cliente) VALUES (@forma, @iva, @total, @id_cliente)", conexion))
                {
                    cmd.Parameters.Add("@forma", MySqlDbType.VarChar).Value = venta.FormaPago ?? string.Empty;
                    cmd.Parameters.Add("@iva", MySqlDbType.Decimal).Value = venta.IVA;
                    cmd.Parameters.Add("@total", MySqlDbType.Decimal).Value = venta.Total;
                    cmd.Parameters.Add("@id_cliente", MySqlDbType.Int32).Value = idCliente;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Devuelve todas las ventas (incluye DNI del cliente mediante JOIN) para bind al DataGridView
        public static DataTable ObtenerTodos()
        {
            using (var conexion = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(
                "SELECT v.nro_factura AS NroFactura, v.forma_pago AS FormaPago, v.iva AS IVA, v.total AS Total, v.id_cliente AS IdCliente, c.dni AS DNI " +
                "FROM ventas v LEFT JOIN clientes c ON v.id_cliente = c.id_cliente ORDER BY v.nro_factura DESC", conexion))
            using (var adapter = new MySqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // aobtiene Id del cliente por DNI, 0 si no existe
        private static int ObtenerIdClientePorDNI(MySqlConnection conexion, string dni)
        {
            // consultar la tabla 'clientes' por su columna Id (no la tabla ventas)
            using (var cmd = new MySqlCommand("SELECT id_cliente FROM clientes WHERE dni = @dni LIMIT 1", conexion))
            {
                cmd.Parameters.Add("@dni", MySqlDbType.VarChar).Value = dni ?? string.Empty;
                object o = cmd.ExecuteScalar();
                if (o == null || o == DBNull.Value) return 0;
                return Convert.ToInt32(o);
            }
        }
    }
}