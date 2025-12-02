using System;

namespace Proyecto
{
    // Representa un cliente simple
    public class Cliente
    {
        // Mantener comentarios y añadir campos de contacto
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string DNI { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }

        public Cliente() { }

        // Constructor antiguo (compatibilidad)
        public Cliente(int id, string nombre, string dni)
        {
            Id = id;
            Nombre = nombre;
            DNI = dni;
        }

        // Nuevo constructor completo
        public Cliente(int id, string nombre, string dni, string telefono, string direccion)
        {
            Id = id;
            Nombre = nombre;
            DNI = dni;
            Telefono = telefono;
            Direccion = direccion;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}