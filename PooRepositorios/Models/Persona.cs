namespace PooRepositorios.Models
{
    public abstract class Persona
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Edad { get; set; }

        public Persona() { }

        public Persona(int id, string nombre, string apellido, int edad)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
            Edad = edad;
        }

        public override string ToString()
        {
            return $"{Id} - {Nombre} {Apellido} - {Edad} años";
        }
    }
}
