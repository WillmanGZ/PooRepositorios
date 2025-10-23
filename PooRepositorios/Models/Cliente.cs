namespace PooRepositorios.Models
{
    public class Cliente : Persona
    {
        public string Email { get; set; }

        public Cliente() : base() { }

        public Cliente(int id, string nombre, string apellido, int edad, string email)
            : base(id, nombre, apellido, edad)
        {
            Email = email;
        }

        public override string ToString()
        {
            return base.ToString() + $" - Email: {Email}";
        }
    }
}
