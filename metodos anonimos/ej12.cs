using System;
using System.Collections.Generic;

namespace Ej12
{
    public class Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int AnioFabricacion { get; set; }

        public Vehiculo(string marca, string modelo, int anioFabricacion)
        {
            Marca = marca;
            Modelo = modelo;
            AnioFabricacion = anioFabricacion;
        }
    }

    public delegate bool FiltroVehiculo(Vehiculo vehiculo);

    internal class Program
    {
        private static void MostrarVehiculosAntiguos(List<Vehiculo> vehiculos, FiltroVehiculo filtro)
        {
            foreach (Vehiculo v in vehiculos)
            {
                if (filtro(v))
                {
                    Console.WriteLine($"- {v.Marca} {v.Modelo} ({v.AnioFabricacion})");
                }
            }
        }

        private static void Main()
        {
            List<Vehiculo> vehiculos = new List<Vehiculo>
            {
                new Vehiculo("Toyota", "Corolla", 2005),
                new Vehiculo("Ford", "Focus", 2015),
                new Vehiculo("Honda", "Civic", 2008),
                new Vehiculo("Seat", "León", 2019)
            };

            int anioLimite = 2010;
            FiltroVehiculo anteriorA2010 = delegate (Vehiculo v)
            {
                return v.AnioFabricacion < anioLimite;
            };

            Console.WriteLine($"Vehículos fabricados antes de {anioLimite}:");
            MostrarVehiculosAntiguos(vehiculos, anteriorA2010);
        }
    }
}
