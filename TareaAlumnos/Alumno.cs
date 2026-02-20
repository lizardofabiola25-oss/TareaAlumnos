using System;

namespace TareaAlumnos
{
    public class Alumno
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public double Nota { get; set; }

        // Constructor
        public Alumno(string nombre, string apellido, DateTime fechaNacimiento, double nota)
        {
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fechaNacimiento;
            Nota = nota;
        }

        public void Mostrar()
        {
            Console.WriteLine("Nombre: " + Nombre + " " + Apellido);
            Console.WriteLine("Fecha de Nacimiento: " + FechaNacimiento.ToShortDateString());
            Console.WriteLine("Nota: " + Nota);
            Console.WriteLine("-------------------------");
        }
    }
}
