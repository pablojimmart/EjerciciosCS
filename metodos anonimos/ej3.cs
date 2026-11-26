using System;

namespace Ej3
{
    public delegate double ConvertirTemperatura(double celsius);

    internal class Program
    {
        private static void Main()
        {
            ConvertirTemperatura aFahrenheit = delegate (double celsius)
            {
                return celsius * 9 / 5 + 32;
            };

            double[] temperaturas = { 0, 30 };
            foreach (double c in temperaturas)
            {
                Console.WriteLine($"{c}°C -> {aFahrenheit(c)}°F");
            }
        }
    }
}
