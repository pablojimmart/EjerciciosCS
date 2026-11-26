using System;

namespace Ej5
{
    public delegate bool CompararLongitud(string a, string b);

    internal class Program
    {
        private static void Main()
        {
            CompararLongitud mismaLongitud = delegate (string a, string b)
            {
                return a.Length == b.Length;
            };

            string palabra1 = "gato";
            string palabra2 = "perro";
            Console.WriteLine($"Las palabras '{palabra1}' y '{palabra2}' tienen la misma longitud: {mismaLongitud(palabra1, palabra2)}");
        }
    }
}
