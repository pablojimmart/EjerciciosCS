using System;
using System.Collections.Generic;

namespace Ej4
{
    public class IntrusoEventArgs : EventArgs
    {
        public string NombreSensor { get; }
        public TimeSpan HoraDeteccion { get; }

        public IntrusoEventArgs(string nombreSensor, TimeSpan horaDeteccion)
        {
            NombreSensor = nombreSensor;
            HoraDeteccion = horaDeteccion;
        }
    }

    public class SensorMonitoreo
    {
        public TimeSpan InicioPermitido { get; }
        public TimeSpan FinPermitido { get; }

        public event EventHandler<IntrusoEventArgs>? AlertaIntruso;

        public SensorMonitoreo(TimeSpan inicioPermitido, TimeSpan finPermitido)
        {
            InicioPermitido = inicioPermitido;
            FinPermitido = finPermitido;
        }

        public void DetectarApertura(string nombreSensor, TimeSpan hora)
        {
            Console.WriteLine($"\n[SensorMonitoreo] '{nombreSensor}' abierta a las {hora:hh\\:mm}");
            if (!EstaEnHorarioPermitido(hora))
            {
                OnAlertaIntruso(new IntrusoEventArgs(nombreSensor, hora));
            }
            else
            {
                Console.WriteLine("  Apertura dentro del horario permitido. Sin incidencias.");
            }
        }

        private bool EstaEnHorarioPermitido(TimeSpan hora) =>
            hora >= InicioPermitido && hora <= FinPermitido;

        protected virtual void OnAlertaIntruso(IntrusoEventArgs e)
        {
            AlertaIntruso?.Invoke(this, e);
        }
    }

    public class ServicioAlarma
    {
        public void ActivarAlarma(object? sender, IntrusoEventArgs e)
        {
            Console.WriteLine($"  [ServicioAlarma] ¡ALARMA ACTIVADA! Posible intruso en '{e.NombreSensor}'.");
        }
    }

    public class ServicioRegistroIncidencias
    {
        private readonly List<string> _baseDatos = new();

        public void GuardarIncidencia(object? sender, IntrusoEventArgs e)
        {
            string registro = $"{DateTime.Today:yyyy-MM-dd} {e.HoraDeteccion:hh\\:mm} - {e.NombreSensor}";
            _baseDatos.Add(registro);
            Console.WriteLine($"  [ServicioRegistroIncidencias] Incidencia #{_baseDatos.Count} guardada en BD: {registro}");
        }
    }

    internal class Program
    {
        private static void Main()
        {
            var sensor = new SensorMonitoreo(new TimeSpan(8, 0, 0), new TimeSpan(22, 0, 0));
            var alarma = new ServicioAlarma();
            var registro = new ServicioRegistroIncidencias();

            sensor.AlertaIntruso += alarma.ActivarAlarma;
            sensor.AlertaIntruso += registro.GuardarIncidencia;

            sensor.DetectarApertura("Puerta principal", new TimeSpan(9, 15, 0));
            sensor.DetectarApertura("Ventana cocina", new TimeSpan(23, 40, 0));
            sensor.DetectarApertura("Puerta garaje", new TimeSpan(3, 5, 0));
            sensor.DetectarApertura("Ventana salón", new TimeSpan(18, 30, 0));
        }
    }
}
