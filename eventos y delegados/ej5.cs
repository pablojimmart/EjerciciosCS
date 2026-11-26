using System;

namespace Ej5
{
    public class EnergiaEventArgs : EventArgs
    {
        public double ConsumoActual { get; }
        public double Umbral { get; }

        public EnergiaEventArgs(double consumoActual, double umbral)
        {
            ConsumoActual = consumoActual;
            Umbral = umbral;
        }
    }

    public class MonitorEnergia
    {
        public double Umbral { get; }
        public double ConsumoTotal { get; private set; }

        public event EventHandler<EnergiaEventArgs>? ConsumoExcesivoDetectado;

        public MonitorEnergia(double umbral)
        {
            Umbral = umbral;
        }

        public void RegistrarConsumo(double kw)
        {
            ConsumoTotal += kw;
            Console.WriteLine($"\n[MonitorEnergia] Consumo actual: {kw:F2} kW (umbral {Umbral:F2} kW)");
            if (kw > Umbral)
            {
                OnConsumoExcesivoDetectado(new EnergiaEventArgs(kw, Umbral));
            }
        }

        protected virtual void OnConsumoExcesivoDetectado(EnergiaEventArgs e)
        {
            ConsumoExcesivoDetectado?.Invoke(this, e);
        }
    }

    public class ServicioNotificacion
    {
        public void EnviarAdvertencia(object? sender, EnergiaEventArgs e)
        {
            Console.WriteLine($"  [ServicioNotificacion] Advertencia: consumo de {e.ConsumoActual:F2} kW supera el límite de {e.Umbral:F2} kW.");
        }
    }

    public class ServicioAjusteAutomatizado
    {
        public void AjustarDispositivos(object? sender, EnergiaEventArgs e)
        {
            double exceso = e.ConsumoActual - e.Umbral;
            Console.WriteLine($"  [ServicioAjusteAutomatizado] Exceso de {exceso:F2} kW. Reduciendo climatización y apagando dispositivos en standby...");
        }
    }

    internal class Program
    {
        private static void Main()
        {
            var monitor = new MonitorEnergia(3.5);
            var notificacion = new ServicioNotificacion();
            var ajuste = new ServicioAjusteAutomatizado();

            monitor.ConsumoExcesivoDetectado += notificacion.EnviarAdvertencia;
            monitor.ConsumoExcesivoDetectado += ajuste.AjustarDispositivos;

            double[] lecturas = { 1.8, 2.9, 4.2, 3.1, 5.6 };
            foreach (var kw in lecturas)
            {
                monitor.RegistrarConsumo(kw);
            }
        }
    }
}
