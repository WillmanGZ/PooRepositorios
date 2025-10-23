using PooRepositorios.Models;

namespace PooRepositorios.Interfaces
{
    public interface IClienteRepositorio
    {
        List<Cliente> ObtenerTodos();
        Cliente? ObtenerPorId(int id);
        void Agregar(Cliente cliente);
        void Actualizar(Cliente cliente);
        void Eliminar(int id);
    }
}
