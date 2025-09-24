
namespace ejercicio
{
    public class Cliente : Persona
    {
        public string Email { get; set; }
        public string Telefono { get; set; }

        public Cliente(string nombre, string apellido, int edad, string email, string telefono)
            : base(nombre, apellido, edad)
        {
            Email = email;
            Telefono = telefono;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"Cliente: {Nombre} {Apellido}, Edad: {Edad}, Email: {Email}, Teléfono: {Telefono}");
        }
    }
}
