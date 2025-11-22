using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto
{
    public class ControlLogin
    {
        private string generarSHA1(string cadena)
        {
            if (cadena == null) cadena = string.Empty;
            byte[] data = Encoding.UTF8.GetBytes(cadena);
            byte[] result;
            using (var sha = new SHA1CryptoServiceProvider())
            {
                result = sha.ComputeHash(data);
            }
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
            {
                if (result[i] < 16)
                {
                    sb.Append("0");
                }
                sb.Append(result[i].ToString("x"));
            }
            return sb.ToString();
        }

        // Valida credenciales contra la base de datos usando ModeloLogin
        public bool usuarioValido(Usuario u)
        {
            if (u == null || string.IsNullOrEmpty(u.usuario)) return false;
            ModeloLogin modelo = new ModeloLogin();
            Usuario desdeBd = modelo.buscarUsuario(u);
            if (desdeBd == null) return false;
            string hashIngresado = generarSHA1(u.password);
            return string.Equals(hashIngresado, desdeBd.password, StringComparison.OrdinalIgnoreCase);
        }

        public string ctrlRegistroUsuarios(Usuario user)
        {
            modeloUsuario modelo = new modeloUsuario();
            string rta = "";
            if ((user == null) ||
                (string.IsNullOrEmpty(user.usuario)) ||
                (string.IsNullOrEmpty(user.password)) ||
                (string.IsNullOrEmpty(user.PasswordConfirma)) ||
                (user.IdTipo < 0) ||
                (string.IsNullOrEmpty(user.Nombre)))
                rta = "Datos incompletos";
            else
            {
                if (user.password == user.PasswordConfirma)
                {
                    // existeUsuario espera un string (nombre de usuario)
                    if (modelo.existeUsuario(user.usuario))
                        rta = "¡El nombre de usuario " + user.usuario + " no disponible!";
                    else
                    {
                        user.password = generarSHA1(user.password);

                        if (modelo.registrarUsuario(user))
                            rta = "¡Alta exitosa!";
                        else
                            rta = "¡Error inesperado!";
                    }
                }
                else
                    rta = "¡Las contraseñas no coinciden";
            }
            return rta;
        }
    }
}
