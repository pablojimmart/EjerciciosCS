using System;
using System.Collections.Generic;

namespace Ej10
{
    public class Empleado
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public Empleado(string nombre, int edad)
        {
            Nombre = nombre;
            Edad = edad;
        }
    }

    public delegate bool FiltroEmpleado(Empleado empleado);

    internal class Program
    {
        private static void FiltrarEmpleados(List<Empleado> empleados, FiltroEmpleado filtro)
        {
            foreach (Empleado e in empleados)
            {
                if (filtro(e))
                {
                    Console.WriteLine($"- {e.Nombre} (Edad: {e.Edad})");
                }
            }
        }

        private static void Main()
        {
            List<Empleado> empleados = new List<Empleado>
            {
                new Empleado("Ana", 35),
                new Empleado("Carlos", 28),
                new Empleado("Luis", 42),
                new Empleado("Marta", 25)
            };

            FiltroEmpleado mayorDe30 = delegate (Empleado e)
            {
                return e.Edad > 30;
            };

            Console.WriteLine("Empleados mayores de 30 años:");
            FiltrarEmpleados(empleados, mayorDe30);
        }
    }
}
