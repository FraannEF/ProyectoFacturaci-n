using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto
{
    public class Usuario
    {
        //ATRIBUTOS -> convertidos a properties públicas para evitar recursión
        public Usuario() { }

        public Usuario(string un, string pass)
        {
            usuario = un;
            password = pass;
        }

        public int Id { get; set; }           // Mapea a Id_user
        public string usuario { get; set; }  // Mapea a usuario
        public string password { get; set; } // Mapea a password (hashed en BD)
        public string PasswordConfirma { get; set; } // Solo para confirmación en UI
        public string Nombre { get; set; }   // Mapea a Nombre (nombre y apellido)
        public int IdTipo { get; set; }      // Mapea a Id_Tipo
    }
}
