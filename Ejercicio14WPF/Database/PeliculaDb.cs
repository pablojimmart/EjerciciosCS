using Cinekistan.Models;
using Microsoft.Data.Sqlite;

namespace Cinekistan.Database
{
    // Operaciones CRUD sobre la tabla Peliculas (siempre con parámetros)
    public static class PeliculaDb
    {
        public static List<Pelicula> ObtenerTodas()
        {
            using var conexion = Db.AbrirConexion();
            using var cmd = conexion.CreateCommand();
            cmd.CommandText = "SELECT * FROM Peliculas ORDER BY Titulo";
            return Leer(cmd);
        }

        // Películas de un formato concreto (segundo listado)
        public static List<Pelicula> ObtenerPorFormato(string formato)
        {
            using var conexion = Db.AbrirConexion();
            using var cmd = conexion.CreateCommand();
            cmd.CommandText = "SELECT * FROM Peliculas WHERE Formato = @formato ORDER BY Titulo";
            cmd.Parameters.AddWithValue("@formato", formato);
            return Leer(cmd);
        }

        // Formatos que tienen al menos una película
        public static List<string> ObtenerFormatos()
        {
            var formatos = new List<string>();
            using var conexion = Db.AbrirConexion();
            using var cmd = conexion.CreateCommand();
            cmd.CommandText = "SELECT DISTINCT Formato FROM Peliculas ORDER BY Formato";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                formatos.Add(reader.GetString(0));
            return formatos;
        }

        public static void Insertar(Pelicula p)
        {
            using var conexion = Db.AbrirConexion();
            using var cmd = conexion.CreateCommand();
            cmd.CommandText = @"INSERT INTO Peliculas (Titulo, Director, Anio, Pin, Formato, Precio, Estado, Nota)
                                VALUES (@titulo, @director, @anio, @pin, @formato, @precio, @estado, @nota)";
            cmd.Parameters.AddWithValue("@titulo", p.Titulo);
            cmd.Parameters.AddWithValue("@director", p.Director);
            cmd.Parameters.AddWithValue("@anio", p.Anio);
            cmd.Parameters.AddWithValue("@pin", p.Pin);
            cmd.Parameters.AddWithValue("@formato", p.Formato);
            cmd.Parameters.AddWithValue("@precio", p.Precio);
            cmd.Parameters.AddWithValue("@estado", p.Estado);
            cmd.Parameters.AddWithValue("@nota", p.Nota);
            cmd.ExecuteNonQuery();
        }

        public static void Eliminar(int id)
        {
            using var conexion = Db.AbrirConexion();
            using var cmd = conexion.CreateCommand();
            cmd.CommandText = "DELETE FROM Peliculas WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static List<Pelicula> Leer(SqliteCommand cmd)
        {
            var lista = new List<Pelicula>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Pelicula
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Titulo = reader.GetString(reader.GetOrdinal("Titulo")),
                    Director = reader.GetString(reader.GetOrdinal("Director")),
                    Anio = reader.GetInt32(reader.GetOrdinal("Anio")),
                    Pin = reader.GetString(reader.GetOrdinal("Pin")),
                    Formato = reader.GetString(reader.GetOrdinal("Formato")),
                    Precio = reader.GetDouble(reader.GetOrdinal("Precio")),
                    Estado = reader.GetString(reader.GetOrdinal("Estado")),
                    Nota = reader.GetInt32(reader.GetOrdinal("Nota"))
                });
            }
            return lista;
        }
    }
}
