using System;

namespace Ej1
{
    public delegate int Multiplicar(int a, int b);

    internal class Program
    {
        private static void Main()
        {
            Multiplicar multiplicar = delegate (int a, int b)
            {
                return a * b;
            };

            Console.WriteLine($"4 * 3 = {multiplicar(4, 3)}");
            Console.WriteLine($"7 * 5 = {multiplicar(7, 5)}");
        }
    }
}
