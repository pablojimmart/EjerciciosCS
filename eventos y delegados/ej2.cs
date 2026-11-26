using System;

namespace Ej2
{
    public class TemperaturaEventArgs : EventArgs
    {
        public double TemperaturaActual { get; }
        public double Umbral { get; }

        public TemperaturaEventArgs(double temperaturaActual, double umbral)
        {
            TemperaturaActual = temperaturaActual;
            Umbral = umbral;
        }
    }

    public class ControlTemperatura
    {
        public double Umbral { get; }

        public event EventHandler<TemperaturaEventArgs>? TemperaturaAlta;

        public ControlTemperatura(double umbral)
        {
            Umbral = umbral;
        }

        public void ActualizarTemperatura(double temperatura)
        {
            Console.WriteLine($"\n[ControlTemperatura] Lectura: {temperatura:F1} ºC (umbral {Umbral:F1} ºC)");
            if (temperatura > Umbral)
            {
                OnTemperaturaAlta(new TemperaturaEventArgs(temperatura, Umbral));
            }
        }

        protected virtual void OnTemperaturaAlta(TemperaturaEventArgs e)
        {
            TemperaturaAlta?.Invoke(this, e);
        }
    }

    public class ServicioAlerta
    {
        public void EnviarAlerta(object? sender, TemperaturaEventArgs e)
        {
            Console.WriteLine($"  [ServicioAlerta] ¡ALERTA! Temperatura de {e.TemperaturaActual:F1} ºC supera el umbral de {e.Umbral:F1} ºC.");
        }
    }

    public class ServicioRegistroTemperatura
    {
        public void RegistrarTemperatura(object? sender, TemperaturaEventArgs e)
        {
            Console.WriteLine($"  [ServicioRegistroTemperatura] {DateTime.Now:HH:mm:ss} - Registrada temperatura alta: {e.TemperaturaActual:F1} ºC (+{e.TemperaturaActual - e.Umbral:F1} ºC sobre el umbral).");
        }
    }

    internal class Program
    {
        private static void Main()
        {
            var control = new ControlTemperatura(30.0);
            var alerta = new ServicioAlerta();
            var registro = new ServicioRegistroTemperatura();

            control.TemperaturaAlta += alerta.EnviarAlerta;
            control.TemperaturaAlta += registro.RegistrarTemperatura;

            double[] lecturas = { 24.5, 28.0, 31.2, 29.9, 35.7 };
            foreach (var t in lecturas)
            {
                control.ActualizarTemperatura(t);
            }
        }
    }
}
