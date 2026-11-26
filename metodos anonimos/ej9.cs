using System;
using System.Collections.Generic;

namespace Ej9
{
    public class Producto
    {
        public string Nombre { get; set; }
        public int Cantidad { get; set; }

        public Producto(string nombre, int cantidad)
        {
            Nombre = nombre;
            Cantidad = cantidad;
        }
    }

    public delegate bool Filtro(Producto producto);

    internal class Program
    {
        private static void MostrarProductosFiltrados(List<Producto> productos, Filtro filtro)
        {
            foreach (Producto p in productos)
            {
                if (filtro(p))
                {
                    Console.WriteLine($"- {p.Nombre} (Cantidad: {p.Cantidad})");
                }
            }
        }

        private static void Main()
        {
            List<Producto> productos = new List<Producto>
            {
                new Producto("Televisor", 10),
                new Producto("Microondas", 3),
                new Producto("Refrigerador", 7),
                new Producto("Lavadora", 2)
            };

            int minimo = 5;
            Filtro cantidadMayor = delegate (Producto p)
            {
                return p.Cantidad > minimo;
            };

            Console.WriteLine($"Productos con cantidad mayor a {minimo}:");
            MostrarProductosFiltrados(productos, cantidadMayor);
        }
    }
}
