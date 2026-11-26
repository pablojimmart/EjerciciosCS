using System;

namespace Ej3
{
    public class BackupEventArgs : EventArgs
    {
        public string NombreArchivo { get; }
        public DateTime Fecha { get; }

        public BackupEventArgs(string nombreArchivo, DateTime fecha)
        {
            NombreArchivo = nombreArchivo;
            Fecha = fecha;
        }
    }

    public class GestorBackups
    {
        public event EventHandler<BackupEventArgs>? BackupCompletado;

        public void RealizarBackup(string nombreArchivo)
        {
            Console.WriteLine($"\n[GestorBackups] Respaldando '{nombreArchivo}'...");
            Console.WriteLine($"[GestorBackups] Copia de '{nombreArchivo}' terminada.");
            OnBackupCompletado(new BackupEventArgs(nombreArchivo, DateTime.Now));
        }

        protected virtual void OnBackupCompletado(BackupEventArgs e)
        {
            BackupCompletado?.Invoke(this, e);
        }
    }

    public class ServicioNotificacion
    {
        public void NotificarBackup(object? sender, BackupEventArgs e)
        {
            Console.WriteLine($"  [ServicioNotificacion] Su archivo '{e.NombreArchivo}' se ha respaldado correctamente.");
        }
    }

    public class ServicioLog
    {
        public void RegistrarBackup(object? sender, BackupEventArgs e)
        {
            Console.WriteLine($"  [ServicioLog] {e.Fecha:yyyy-MM-dd HH:mm:ss} | BACKUP OK | {e.NombreArchivo}");
        }
    }

    internal class Program
    {
        private static void Main()
        {
            var gestor = new GestorBackups();
            var notificacion = new ServicioNotificacion();
            var log = new ServicioLog();

            gestor.BackupCompletado += notificacion.NotificarBackup;
            gestor.BackupCompletado += log.RegistrarBackup;

            gestor.RealizarBackup("documentos.zip");
            gestor.RealizarBackup("fotos_2026.tar");
            gestor.RealizarBackup("base_datos.bak");
        }
    }
}
