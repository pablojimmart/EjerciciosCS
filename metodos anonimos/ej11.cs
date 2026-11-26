using System;
using System.Collections.Generic;

namespace Ej11
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string Categoria { get; set; }

        public Libro(string titulo, string categoria)
        {
            Titulo = titulo;
            Categoria = categoria;
        }
    }

    public delegate bool FiltroLibros(Libro libro);

    internal class Program
    {
        private static void MostrarLibrosPorCategoria(List<Libro> libros, FiltroLibros filtro)
        {
            foreach (Libro l in libros)
            {
                if (filtro(l))
                {
                    Console.WriteLine($"- {l.Titulo}");
                }
            }
        }

        private static void Main()
        {
            List<Libro> libros = new List<Libro>
            {
                new Libro("El Hobbit", "Ficción"),
                new Libro("Breve historia del tiempo", "Ciencia"),
                new Libro("Harry Potter", "Ficción"),
                new Libro("Cosmos", "Divulgación")
            };

            string categoria = "Ficción";
            FiltroLibros deFiccion = delegate (Libro l)
            {
                return l.Categoria == categoria;
            };

            Console.WriteLine($"Libros de la categoría {categoria}:");
            MostrarLibrosPorCategoria(libros, deFiccion);
        }
    }
}
