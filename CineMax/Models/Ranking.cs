using System.ComponentModel.DataAnnotations;

namespace CineMax.Models
{
    public class Ranking
    {
        [Key]
        public int PeliculaId { get; set; }
        public string Titulo { get; set; }
        public string Director { get; set; }
        public string Genero { get; set; }
        public string Poster { get; set; }

        // Promedio de calificaciones
        public double AverageRating { get; set; }

        // Número de votos
        public int RatingCount { get; set; }
    }
}
