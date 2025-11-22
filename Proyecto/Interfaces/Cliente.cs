namespace Proyecto
{
    // Representa un cliente simple
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string DNI { get; set; }

        public Cliente() { }

        public Cliente(int id, string nombre, string dni)
        {
            Id = id;
            Nombre = nombre;
            DNI = dni;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}