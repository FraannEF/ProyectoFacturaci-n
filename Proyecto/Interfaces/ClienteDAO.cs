using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Proyecto
{
    // DAO para tabla 'clientes' (dni PK, nombre, telefono, direccion)
    public static class ClienteDAO
    {
        public static void Agregar(Cliente c)
        {
            if (c == null) throw new ArgumentNullException(nameof(c));
            if (string.IsNullOrWhiteSpace(c.DNI)) throw new ArgumentException("DNI obligatorio.");
            if (string.IsNullOrWhiteSpace(c.Nombre)) throw new ArgumentException("Nombre obligatorio.");

            using (var conexion = Conexion.ObtenerConexion())
            using (var cmdCheck = new MySqlCommand("SELECT COUNT(*) FROM clientes WHERE dni = @dni", conexion))
            {
                cmdCheck.Parameters.Add("@dni", MySqlDbType.VarChar).Value = c.DNI;
                var existe = Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0;
                if (existe)
                    throw new InvalidOperationException("Ya existe un cliente con ese DNI.");

                using (var cmd = new MySqlCommand("INSERT INTO clientes (dni, nombre, telefono, direccion) VALUES (@dni, @nombre, @telefono, @direccion)", conexion))
                {
                    cmd.Parameters.Add("@dni", MySqlDbType.VarChar).Value = c.DNI;
                    cmd.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = c.Nombre ?? string.Empty;
                    cmd.Parameters.Add("@telefono", MySqlDbType.VarChar).Value = c.Telefono ?? string.Empty;
                    cmd.Parameters.Add("@direccion", MySqlDbType.VarChar).Value = c.Direccion ?? string.Empty;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable ObtenerTodos()
        {
            using (var conexion = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand("SELECT dni AS DNI, nombre AS Nombre, telefono AS Telefono, direccion AS Direccion FROM clientes", conexion))
            using (var adapter = new MySqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}