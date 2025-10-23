using PooRepositorios.Data;
using PooRepositorios.Interfaces;
using PooRepositorios.Models;

namespace PooRepositorios.Repositories
{
    public class ClienteRepositorio : IClienteRepositorio
    {
        public List<Cliente> ObtenerTodos()
        {
            return Database.Clientes;
        }

        public Cliente? ObtenerPorId(int id)
        {
            return Database.Clientes.FirstOrDefault(c => c.Id == id);
        }

        public void Agregar(Cliente cliente)
        {
            Database.Clientes.Add(cliente);
        }

        public void Actualizar(Cliente cliente)
        {
            var existente = ObtenerPorId(cliente.Id);
            if (existente != null)
            {
                existente.Nombre = cliente.Nombre;
                existente.Apellido = cliente.Apellido;
                existente.Edad = cliente.Edad;
                existente.Email = cliente.Email;
            }
        }

        public void Eliminar(int id)
        {
            var cliente = ObtenerPorId(id);
            if (cliente != null)
                Database.Clientes.Remove(cliente);
        }
    }
}
