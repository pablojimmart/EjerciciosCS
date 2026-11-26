using System;

namespace Ej8
{
    public delegate bool Operacion(int numero);

    internal class Program
    {
        private static void ProcesarNumero(int numero, Operacion operacion)
        {
            Console.WriteLine($"El número {numero} es par: {operacion(numero)}");
        }

        private static void Main()
        {
            Operacion esPar = delegate (int numero)
            {
                return numero % 2 == 0;
            };

            ProcesarNumero(4, esPar);
            ProcesarNumero(7, esPar);
        }
    }
}
