using PooRepositorios.Interfaces;
using PooRepositorios.Models;
using PooRepositorios.Repositories;

public class ClienteServicio
{
    private readonly IClienteRepositorio _repositorio = new ClienteRepositorio();

    public List<Cliente> ObtenerClientes()
    {
        return _repositorio.ObtenerTodos();
    }

    public Cliente? ObtenerClientePorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public void CrearCliente(Cliente cliente)
    {
        _repositorio.Agregar(cliente);
    }

    public void ActualizarCliente(Cliente cliente)
    {
        _repositorio.Actualizar(cliente);
    }

    public void EliminarCliente(int id)
    {
        _repositorio.Eliminar(id);
    }
}
