using System.IO;
using Microsoft.Data.Sqlite;

namespace Cinekistan.Database
{
    // Conexión con la base de datos SQLite y creación de la tabla
    public static class Db
    {
        private static readonly string RutaDb =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cinekistan.db");

        public static SqliteConnection AbrirConexion()
        {
            var conexion = new SqliteConnection("Data Source=" + RutaDb);
            conexion.Open();
            return conexion;
        }

        // Crea la tabla si todavía no existe
        public static void Inicializar()
        {
            using var conexion = AbrirConexion();
            using var cmd = conexion.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Peliculas (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    Titulo    TEXT    NOT NULL,
                    Director  TEXT    NOT NULL,
                    Anio      INTEGER NOT NULL,
                    Pin       TEXT    NOT NULL,
                    Formato   TEXT    NOT NULL,
                    Precio    REAL    NOT NULL,
                    Estado    TEXT    NOT NULL,
                    Nota      INTEGER NOT NULL DEFAULT 0
                );";
            cmd.ExecuteNonQuery();
        }
    }
}
