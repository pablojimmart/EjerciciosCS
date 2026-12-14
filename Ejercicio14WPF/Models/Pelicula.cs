namespace Cinekistan.Models
{
    // Una fila de la tabla Peliculas
    public class Pelicula
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Director { get; set; }
        public int Anio { get; set; }
        public string Pin { get; set; }
        public string Formato { get; set; }
        public double Precio { get; set; }
        public string Estado { get; set; }
        public int Nota { get; set; }

        // Texto que se muestra en la lista de películas
        public string PrecioTexto => Precio.ToString("0.00") + " €";
    }
}
