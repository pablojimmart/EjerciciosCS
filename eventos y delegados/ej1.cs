using System;
using System.Collections.Generic;

namespace Ej1
{
    public class VentaEventArgs : EventArgs
    {
        public string Producto { get; }
        public decimal Precio { get; }
        public DateTime Fecha { get; }

        public VentaEventArgs(string producto, decimal precio)
        {
            Producto = producto;
            Precio = precio;
            Fecha = DateTime.Now;
        }
    }

    public class RegistroVentas
    {
        public event EventHandler<VentaEventArgs>? VentaRealizada;

        public void ProcesarVenta(string producto, decimal precio)
        {
            Console.WriteLine($"\n[RegistroVentas] Procesando venta de '{producto}' por {precio:F2} €...");
            OnVentaRealizada(new VentaEventArgs(producto, precio));
        }

        protected virtual void OnVentaRealizada(VentaEventArgs e)
        {
            VentaRealizada?.Invoke(this, e);
        }
    }

    public class ServicioRegistro
    {
        private readonly List<VentaEventArgs> _ventas = new();

        public void RegistrarVenta(object? sender, VentaEventArgs e)
        {
            _ventas.Add(e);
            Console.WriteLine($"  [ServicioRegistro] Venta guardada: {e.Producto} - {e.Precio:F2} € ({e.Fecha:dd/MM/yyyy HH:mm:ss}). Total registradas: {_ventas.Count}");
        }
    }

    public class ServicioNotificacion
    {
        public void EnviarNotificacionVenta(object? sender, VentaEventArgs e)
        {
            Console.WriteLine($"  [ServicioNotificacion] ¡Gracias por su compra! Ha adquirido '{e.Producto}' por {e.Precio:F2} €.");
        }
    }

    internal class Program
    {
        private static void Main()
        {
            var registroVentas = new RegistroVentas();
            var servicioRegistro = new ServicioRegistro();
            var servicioNotificacion = new ServicioNotificacion();

            registroVentas.VentaRealizada += servicioRegistro.RegistrarVenta;
            registroVentas.VentaRealizada += servicioNotificacion.EnviarNotificacionVenta;

            registroVentas.ProcesarVenta("Portátil", 899.99m);
            registroVentas.ProcesarVenta("Ratón inalámbrico", 24.50m);
            registroVentas.ProcesarVenta("Monitor 27\"", 229.00m);

            registroVentas.VentaRealizada -= servicioNotificacion.EnviarNotificacionVenta;
            Console.WriteLine("\n(Notificaciones desactivadas)");
            registroVentas.ProcesarVenta("Teclado", 49.90m);
        }
    }
}
