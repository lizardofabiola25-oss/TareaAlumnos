using System;
using System.Collections.Generic;
using System.Linq;

namespace TareaAlumnos
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creamos la lista de alumnos
            List<Alumno> alumnos = new List<Alumno>()
            {
                new Alumno("Ana", "Lopez", new DateTime(2005, 5, 10), 85),
                new Alumno("Carlos", "Martinez", new DateTime(2004, 8, 20), 90),
                new Alumno("Sofia", "Gomez", new DateTime(2005, 3, 15), 70),
                new Alumno("Luis", "Perez", new DateTime(2003, 12, 1), 88),
                new Alumno("Maria", "Lopez", new DateTime(2005, 5, 10), 95),
                new Alumno("Pedro", "Ramirez", new DateTime(2004, 11, 25), 60),
                new Alumno("Lucia", "Fernandez", new DateTime(2003, 7, 9), 75),
                new Alumno("Jorge", "Castro", new DateTime(2005, 1, 30), 80)
            };

            // Filtro por apellido
            Console.WriteLine("Filtro por apellido Lopez:");
            var filtroApellido = alumnos.Where(a => a.Apellido == "Lopez");

            foreach (var alumno in filtroApellido)
            {
                alumno.Mostrar();
            }

            // Filtro por fecha de nacimiento
            Console.WriteLine("Filtro por fecha de nacimiento 10/05/2005:");
            var filtroFecha = alumnos.Where(a => a.FechaNacimiento == new DateTime(2005, 5, 10));

            foreach (var alumno in filtroFecha)
            {
                alumno.Mostrar();
            }

            // Filtro por nota
            Console.WriteLine("Filtro por nota 90:");
            var filtroNota = alumnos.Where(a => a.Nota == 90);

            foreach (var alumno in filtroNota)
            {
                alumno.Mostrar();
            }

            // Promedio de notas
            double promedio = alumnos.Average(a => a.Nota);
            Console.WriteLine("Promedio de la clase: " + promedio);

            Console.ReadLine();
        }
    }
}