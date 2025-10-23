using PooRepositorios.Models;
using PooRepositorios.Repositories;

var repositorio = new ClienteRepositorio();
var servicio = new ClienteServicio();

int opcion;
do
{
    Console.Clear();
    Console.WriteLine("=== GESTIÓN DE CLIENTES ===");
    Console.WriteLine("1. Listar clientes");
    Console.WriteLine("2. Crear cliente");
    Console.WriteLine("3. Actualizar cliente");
    Console.WriteLine("4. Eliminar cliente");
    Console.WriteLine("5. Buscar cliente por ID");
    Console.WriteLine("0. Salir");
    Console.Write("\nSeleccione una opción: ");

    opcion = int.Parse(Console.ReadLine() ?? "0");
    Console.Clear();

    switch (opcion)
    {
        case 1:
            Console.WriteLine("Listado de clientes:\n");
            foreach (var c in servicio.ObtenerClientes())
                Console.WriteLine(c);
            break;

        case 2:
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();
            Console.Write("Edad: ");
            int edad = int.Parse(Console.ReadLine());
            Console.Write("Email: ");
            string email = Console.ReadLine();

            servicio.CrearCliente(new Cliente(id, nombre, apellido, edad, email));
            Console.WriteLine("Cliente agregado exitosamente.");
            break;

        case 3:
            Console.Write("Ingrese el ID del cliente a actualizar: ");
            int idActualizar = int.Parse(Console.ReadLine());
            var clienteExistente = servicio.ObtenerClientePorId(idActualizar);

            if (clienteExistente != null)
            {
                Console.Write("Nuevo nombre: ");
                clienteExistente.Nombre = Console.ReadLine();
                Console.Write("Nuevo apellido: ");
                clienteExistente.Apellido = Console.ReadLine();
                Console.Write("Nueva edad: ");
                clienteExistente.Edad = int.Parse(Console.ReadLine());
                Console.Write("Nuevo email: ");
                clienteExistente.Email = Console.ReadLine();

                servicio.ActualizarCliente(clienteExistente);
                Console.WriteLine("Cliente actualizado correctamente.");
            }
            else
            {
                Console.WriteLine("Cliente no encontrado.");
            }
            break;

        case 4:
            Console.Write("Ingrese el ID del cliente a eliminar: ");
            int idEliminar = int.Parse(Console.ReadLine());
            servicio.EliminarCliente(idEliminar);
            Console.WriteLine("Cliente eliminado correctamente.");
            break;

        case 5:
            Console.Write("Ingrese el ID del cliente: ");
            int idBuscar = int.Parse(Console.ReadLine());
            var cliente = servicio.ObtenerClientePorId(idBuscar);
            Console.WriteLine(cliente != null ? cliente.ToString() : "Cliente no encontrado.");
            break;

        case 0:
            Console.WriteLine("Saliendo...");
            break;

        default:
            Console.WriteLine("Opción inválida.");
            break;
    }

    Console.WriteLine("\nPresione una tecla para continuar...");
    Console.ReadKey();

} while (opcion != 0);