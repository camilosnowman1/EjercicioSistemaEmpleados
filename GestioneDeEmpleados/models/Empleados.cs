
namespace ejercicio
{
    public class Empleado : Persona
    {
        public string Posicion { get; set; }
        public decimal Salario { get; set; }

        public Empleado(string nombre, string apellido, int edad, string posicion, decimal salario)
            : base(nombre, apellido, edad)
        {
            Posicion = posicion;
            Salario = salario;
        }

        private decimal CalcularBonificacion()
        {
            return Salario * 0.10m;
        }

        public override void MostrarInformacion()
        {
            decimal salarioConBonificacion = Salario + CalcularBonificacion();
            Console.WriteLine($"Empleado: {Nombre} {Apellido}, Edad: {Edad}, Cargo: {Posicion}, Salario con Bonificación: {salarioConBonificacion:C2}");
        }
    }
}
