using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Proyecto
{
    public class modeloUsuario
    {
        // Verifica si el usuario ya existe en la base de datos (busca por columna 'usuario')
        public bool existeUsuario(string usuario)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string sql = "SELECT COUNT(*) FROM Usuarios WHERE usuario = @usuario";
                MySqlCommand cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@usuario", usuario ?? string.Empty);

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                return cantidad > 0;
            }
        }

        // Registra un nuevo usuario en la base de datos (tabla Usuarios)
        public bool registrarUsuario(Usuario user)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string sql = "INSERT INTO Usuarios (usuario, password, Nombre, Id_Tipo) VALUES (@usuario, @password, @nombre, @idTipo)";
                MySqlCommand cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@usuario", user.usuario ?? string.Empty);
                cmd.Parameters.AddWithValue("@password", user.password ?? string.Empty); // ya debe venir hasheada
                cmd.Parameters.AddWithValue("@nombre", user.Nombre ?? string.Empty);
                cmd.Parameters.AddWithValue("@idTipo", user.IdTipo);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Devuelve DataTable con todos los usuarios (sin mostrar password si no se desea)
        public DataTable ObtenerTodos()
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string consulta = "SELECT Id_user, usuario, Nombre, Id_Tipo FROM Usuarios";
                MySqlCommand comando = new MySqlCommand(consulta, conexion);
                MySqlDataAdapter mysqldt = new MySqlDataAdapter(comando);
                DataTable dt = new DataTable();
                mysqldt.Fill(dt);
                return dt;
            }
        }

        // Devuelve los tipos de usuario para llenar el ComboBox.
        // Prueba varios nombres comunes de tabla hasta encontrar el que exista en la BD.
        public DataTable ObtenerTipos()
        {
            string[] posiblesTablas = new[] { "tipoUsuarios", "tipousuarios", "tipo_usuarios", "tipo_usuario" };
            using (var conexion = Conexion.ObtenerConexion())
            {
                foreach (var tabla in posiblesTablas)
                {
                    try
                    {
                        string consulta = $"SELECT Id_Tipo, Nombre FROM `{tabla}`";
                        MySqlCommand comando = new MySqlCommand(consulta, conexion);
                        MySqlDataAdapter mysqldt = new MySqlDataAdapter(comando);
                        DataTable dt = new DataTable();
                        mysqldt.Fill(dt);
                        // Si la consulta no falla, devolvemos el resultado (aunque pueda estar vacío)
                        return dt;
                    }
                    catch (MySqlException)
                    {
                        // La tabla no existe o la consulta falló: probar siguiente candidato
                        continue;
                    }
                }
            }
            throw new InvalidOperationException("No se encontró la tabla de tipos de usuarios. Compruebe el nombre de la tabla en la base de datos.");
        }
    }
}
