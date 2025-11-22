using System.Collections.Generic;
using System.Linq;

namespace Proyecto
{
    // DAO en memoria para clientes (temporal, para compilar y probar)
    public static class ClienteDAO
    {
        private static readonly List<Cliente> clientes = new List<Cliente>();

        public static void Agregar(Cliente c)
        {
            if (c == null) return;
            c.Id = clientes.Count > 0 ? clientes.Max(x => x.Id) + 1 : 1;
            clientes.Add(c);
        }

        public static List<Cliente> ObtenerTodos()
        {
            return clientes.Select(x => new Cliente(x.Id, x.Nombre, x.DNI)).ToList();
        }
    }
}