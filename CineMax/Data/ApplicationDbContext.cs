using CineMax.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CineMax.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Pelicula> Peliculas { get; set; }
        public DbSet<Calificacion> Calificaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 Evitar conflicto con Name en AspNetUserTokens
            modelBuilder.Entity<IdentityUserToken<string>>(b =>
            {
                b.Property(t => t.Name).HasColumnType("nvarchar(max)");
            });

            // 🔹 Una sola calificación por usuario por película
            modelBuilder.Entity<Calificacion>()
                .HasIndex(c => new { c.PeliculaId, c.UserId })
                .IsUnique();

            modelBuilder.Entity<Calificacion>()
                .HasOne(c => c.Pelicula)
                .WithMany(p => p.Calificaciones)
                .HasForeignKey(c => c.PeliculaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Calificacion>()
                .HasOne<IdentityUser>(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
        public DbSet<CineMax.Models.Ranking> Ranking { get; set; } = default!;
    }
}