using System;

namespace Ej2
{
    public delegate bool VerificarPalindromo(string cadena);

    internal class Program
    {
        private static void Main()
        {
            VerificarPalindromo esPalindromo = delegate (string cadena)
            {
                string texto = cadena.ToLower();
                for (int i = 0, j = texto.Length - 1; i < j; i++, j--)
                {
                    if (texto[i] != texto[j])
                    {
                        return false;
                    }
                }
                return true;
            };

            string[] palabras = { "radar", "puerta" };
            foreach (string palabra in palabras)
            {
                Console.WriteLine($"'{palabra}' es un palíndromo: {esPalindromo(palabra)}");
            }
        }
    }
}
