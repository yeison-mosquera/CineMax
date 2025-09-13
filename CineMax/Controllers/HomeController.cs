using CineMax.Data;
using CineMax.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineMax.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            // Traemos todas las películas con sus calificaciones
            var peliculas = await _context.Peliculas
                .Include(p => p.Calificaciones)
                .ToListAsync();

            return View(peliculas);
        }

        [HttpPost]
        public async Task<IActionResult> Votar(int peliculaId, int puntaje)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Json(new { success = false, message = "Debes iniciar sesión para votar" });

            var existente = await _context.Calificaciones
                .FirstOrDefaultAsync(c => c.PeliculaId == peliculaId && c.UserId == userId);

            if (existente != null)
            {
                existente.Score = puntaje;
                existente.CreatedAt = DateTime.Now;
            }
            else
            {
                var calificacion = new Calificacion
                {
                    PeliculaId = peliculaId,
                    Score = puntaje,
                    UserId = userId
                };
                _context.Calificaciones.Add(calificacion);
            }

            await _context.SaveChangesAsync();

            // Devolver nuevo promedio y ranking
            var ranking = await _context.Peliculas
                .Include(p => p.Calificaciones)
                .Select(p => new
                {
                    p.Id,
                    p.Titulo,
                    Promedio = p.Calificaciones.Any() ? p.Calificaciones.Average(c => c.Score) : 0,
                    Votos = p.Calificaciones.Count
                })
                .OrderByDescending(p => p.Promedio)
                .ThenByDescending(p => p.Votos)
                .ToListAsync();

            return Json(new { success = true, ranking });
        }
    }
}