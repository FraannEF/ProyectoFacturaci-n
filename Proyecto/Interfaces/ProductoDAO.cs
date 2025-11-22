using System.Collections.Generic;
using System.Linq;

namespace Proyecto
{
    // DAO en memoria para productos (temporal, para compilar y probar)
    public static class ProductoDAO
    {
        private static readonly List<Producto> productos = new List<Producto>();

        // Agrega un producto y asigna un Id incremental
        public static void Agregar(Producto p)
        {
            if (p == null) return;
            p.Id = productos.Count > 0 ? productos.Max(x => x.Id) + 1 : 1;
            productos.Add(p);
        }

        // Devuelve todos los productos (lista nueva para evitar exposición directa)
        public static List<Producto> ObtenerTodos()
        {
            return productos.Select(x => new Producto(x.Id, x.Nombre, x.Stock, x.Precio)).ToList();
        }
    }
}