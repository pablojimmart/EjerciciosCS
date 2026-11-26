using System;

namespace Ej7
{
    public delegate int ContarCaracteres(string cadena);

    internal class Program
    {
        private static void Main()
        {
            ContarCaracteres contar = delegate (string cadena)
            {
                return cadena.Length;
            };

            string[] palabras = { "mundo", "programa" };
            foreach (string palabra in palabras)
            {
                Console.WriteLine($"La palabra '{palabra}' tiene {contar(palabra)} caracteres");
            }
        }
    }
}
