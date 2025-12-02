using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Proyecto
{
    // DAO que persiste productos en la tabla 'productos'
    public static class ProductoDAOS
    {
        // Inserta un producto en la tabla productos (nombre es PK)
        public static void Agregar(Producto p)
        {
            if (p == null) return;
            if (string.IsNullOrWhiteSpace(p.Nombre)) throw new ArgumentException("El nombre del producto es obligatorio.");

            using (var conexion = Conexion.ObtenerConexion())
            {
                // Comprobar existencia por PK 'nombre'
                using (var check = new MySqlCommand("SELECT COUNT(*) FROM productos WHERE nombre = @nombre", conexion))
                {
                    check.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = p.Nombre;
                    var existe = Convert.ToInt32(check.ExecuteScalar()) > 0;
                    if (existe)
                        throw new InvalidOperationException("Ya existe un producto con ese nombre.");
                }

                // Insertar nuevo registro
                using (var cmd = new MySqlCommand("INSERT INTO productos (nombre, stock, precio) VALUES (@nombre, @stock, @precio)", conexion))
                {
                    cmd.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = p.Nombre ?? string.Empty;
                    cmd.Parameters.Add("@stock", MySqlDbType.Int32).Value = p.Stock;
                    cmd.Parameters.Add("@precio", MySqlDbType.Decimal).Value = p.Precio;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Devuelve todos los productos como DataTable para bind al DataGridView
        public static DataTable ObtenerTodos()
        {
            using (var conexion = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand("SELECT nombre AS Nombre, stock AS Stock, precio AS Precio FROM productos", conexion))
            using (var adapter = new MySqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Devuelve un Producto por su nombre (PK) o null si no existe
        public static Producto ObtenerPorNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre es obligatorio.");

            using (var conexion = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand("SELECT nombre, stock, precio FROM productos WHERE nombre = @nombre LIMIT 1", conexion))
            {
                cmd.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = nombre;
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    var prod = new Producto
                    {
                        Nombre = reader.GetString("nombre"),
                        Stock = reader.GetInt32("stock"),
                        Precio = reader.GetDecimal("precio")
                    };
                    return prod;
                }
            }
        }

        // Actualiza stock y precio de un producto; devuelve true si se actualizó, false si no existe
        public static bool Actualizar(Producto p)
        {
            if (p == null) throw new ArgumentNullException(nameof(p));
            if (string.IsNullOrWhiteSpace(p.Nombre)) throw new ArgumentException("El nombre del producto es obligatorio.");

            using (var conexion = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand("UPDATE productos SET stock = @stock, precio = @precio WHERE nombre = @nombre", conexion))
            {
                cmd.Parameters.Add("@stock", MySqlDbType.Int32).Value = p.Stock;
                cmd.Parameters.Add("@precio", MySqlDbType.Decimal).Value = p.Precio;
                cmd.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = p.Nombre;
                var afectados = cmd.ExecuteNonQuery();
                return afectados > 0;
            }
        }

        // Elimina un producto por nombre; devuelve true si se eliminó, false si no existía
        public static bool Eliminar(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre es obligatorio.");

            using (var conexion = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand("DELETE FROM productos WHERE nombre = @nombre", conexion))
            {
                cmd.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = nombre;
                var afectados = cmd.ExecuteNonQuery();
                return afectados > 0;
            }
        }
    }
}