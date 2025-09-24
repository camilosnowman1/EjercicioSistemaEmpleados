using System;

namespace ejercicio
{
    class Program
    {
        static void Main(string[] args)
        {
            Empresa empresa = new Empresa("TechSoft", "Calle 123, Ciudad");

            // 🔹 Agregar empleados
            empresa.AgregarEmpleado(new Empleado("Juan", "Pérez", 30, "Supervisor", 2500));
            empresa.AgregarEmpleado(new Empleado("María", "García", 28, "Desarrollador", 3000));

            // 🔹 Agregar clientes
            empresa.AgregarCliente(new Cliente("Carlos", "López", 35, "carlos@mail.com", "123456789"));
            empresa.AgregarCliente(new Cliente("Ana", "Martínez", 40, "ana@mail.com", "987654321"));

            Console.WriteLine("=== Lista de Empleados ===");
            empresa.MostrarTodosLosEmpleados();

            Console.WriteLine("\n=== Lista de Clientes ===");
            empresa.MostrarTodosLosClientes();

            Console.WriteLine("\n=== Eliminando Cliente Ana Martínez ===");
            empresa.EliminarCliente("Ana", "Martínez");
            empresa.MostrarTodosLosClientes();
        }
    }
}
