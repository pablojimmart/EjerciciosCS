using System;

namespace Ej6
{
    public delegate long CalcularFactorial(int n);

    internal class Program
    {
        private static void Main()
        {
            CalcularFactorial factorial = delegate (int n)
            {
                long resultado = 1;
                for (int i = 2; i <= n; i++)
                {
                    resultado *= i;
                }
                return resultado;
            };

            int[] numeros = { 4, 6 };
            foreach (int n in numeros)
            {
                Console.WriteLine($"Factorial de {n} es {factorial(n)}");
            }
        }
    }
}
