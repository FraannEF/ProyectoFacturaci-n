using System;

namespace Proyecto
{
    // Representa un producto simple
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Stock { get; set; }
        public decimal Precio { get; set; }

        public Producto() { }

        public Producto(int id, string nombre, int stock, decimal precio)
        {
            Id = id;
            Nombre = nombre;
            Stock = stock;
            Precio = precio;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}