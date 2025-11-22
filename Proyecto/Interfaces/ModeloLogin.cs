using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto
{
    public class ModeloLogin
    {
        private MySqlConnection miConexion;
        private string sql = "";
        private MySqlCommand comando;
        private MySqlDataReader reader;
        public Usuario buscarUsuario(Usuario u)
        {
            Usuario usuarioResultante = null;
            Conexion c = new Conexion(); //Instancia de la clase conexión
            miConexion = c.getConexion();
            miConexion.Open();
            // Ajustado para usar la columna 'usuario' de la tabla 'Usuarios' y evitar ambigüedades
            sql = "SELECT * FROM Usuarios WHERE usuario = @user LIMIT 1";
            comando = new MySqlCommand(sql, miConexion);
            comando.Parameters.AddWithValue("@user", u.usuario ?? string.Empty);
            reader = comando.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    usuarioResultante = new Usuario();
                    usuarioResultante.Id = Convert.ToInt32(reader["Id_user"]);
                    usuarioResultante.usuario = reader["usuario"].ToString();
                    usuarioResultante.password = reader["password"].ToString();
                    usuarioResultante.Nombre = reader["Nombre"].ToString();
                    usuarioResultante.IdTipo = Convert.ToInt32(reader["Id_Tipo"]);
                }
            }
            miConexion.Close();
            return usuarioResultante;
        }
    }
}
