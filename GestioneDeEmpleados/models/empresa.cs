

namespace ejercicio
{
    public class Empresa
    {
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public List<Empleado> ListaEmpleados { get; set; }
        public List<Cliente> ListaClientes { get; set; }

        public Empresa(string nombre, string direccion)
        {
            Nombre = nombre;
            Direccion = direccion;
            ListaEmpleados = new List<Empleado>();
            ListaClientes = new List<Cliente>();
        }

        // 🔹 Empleados
        public void AgregarEmpleado(Empleado empleado) => ListaEmpleados.Add(empleado);

        public void EliminarEmpleado(string nombre, string apellido)
        {
            var empleado = ListaEmpleados.FirstOrDefault(e => e.Nombre == nombre && e.Apellido == apellido);
            if (empleado != null) ListaEmpleados.Remove(empleado);
        }

        public void MostrarTodosLosEmpleados()
        {
            if (!ListaEmpleados.Any())
            {
                Console.WriteLine("No hay empleados registrados.");
                return;
            }
            foreach (var empleado in ListaEmpleados) empleado.MostrarInformacion();
        }

        // 🔹 Clientes
        public void AgregarCliente(Cliente cliente) => ListaClientes.Add(cliente);

        public void EliminarCliente(string nombre, string apellido)
        {
            var cliente = ListaClientes.FirstOrDefault(c => c.Nombre == nombre && c.Apellido == apellido);
            if (cliente != null) ListaClientes.Remove(cliente);
        }

        public void MostrarTodosLosClientes()
        {
            if (!ListaClientes.Any())
            {
                Console.WriteLine("No hay clientes registrados.");
                return;
            }
            foreach (var cliente in ListaClientes) cliente.MostrarInformacion();
        }
    }
}
