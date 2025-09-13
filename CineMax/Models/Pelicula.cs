using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CineMax.Models
{
    public class Pelicula
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; }

        public string? Sinopsis { get; set; }

        public string Director { get; set; }

        public string Genero { get; set; }

        public string Poster { get; set; }

        public ICollection<Calificacion> Calificaciones { get; set; } = new List<Calificacion>();
    }
}