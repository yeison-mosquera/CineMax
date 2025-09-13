using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CineMax.Models
{
    public class Calificacion
    {
        public int Id { get; set; }

        [Required]
        public int Score { get; set; } // ⭐ (1 a 5)

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 🔗 Relación con película
        public int PeliculaId { get; set; }
        public Pelicula Pelicula { get; set; }

        // 🔗 Relación con usuario
        public string UserId { get; set; }
        public IdentityUser User { get; set; }
    }
}