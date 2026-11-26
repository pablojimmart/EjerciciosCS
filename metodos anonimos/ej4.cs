using System;

namespace Ej4
{
    public delegate bool EsMayorQueDiez(int numero);

    internal class Program
    {
        private static void Main()
        {
            EsMayorQueDiez esMayor = delegate (int numero)
            {
                return numero > 10;
            };

            int[] numeros = { 8, 15 };
            foreach (int n in numeros)
            {
                Console.WriteLine($"{n} es mayor que 10: {esMayor(n)}");
            }
        }
    }
}
