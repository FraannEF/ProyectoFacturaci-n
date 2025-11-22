    using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Proyecto
{
    // Es importante utilizar la biblioteca de clases MySql,
    // en particular, Data.MySqlClient
    public class Conexion
    {
        //ATRIBUTOS DE CLASE
        private const string servidor = "server=127.0.0.1";
        private const string puerto = "port=3306";
        private const string username = "uid=root";
        private const string password = "pwd=root";
        private const string bd = "database=miBaseDeDatos";
        //ATRIBUTOS DE INSTANCIA
        private String cadenaConexion;
        //CONSTRUCTOR
        public Conexion()
        {
            cadenaConexion = servidor + ";" + puerto + ";" + username
            + ";" + password + ";" + bd;
        }
        //SERVICIOS
        public MySqlConnection getConexion()
        {
            return new MySqlConnection(cadenaConexion);
        }

        // Método estático de conveniencia usado por el modelo (abre la conexión)
        public static MySqlConnection ObtenerConexion()
        {
            string cadena = servidor + ";" + puerto + ";" + username + ";" + password + ";" + bd;
            var conn = new MySqlConnection(cadena);
            conn.Open();
            return conn;
        }
    }
}
