using CineMax.Data;
using CineMax.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CineMax.Controllers
{
    [Authorize] // solo usuarios logueados pueden votar
    public class CalificacionesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CalificacionesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> Crear(int PeliculaId, int Score)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var existente = _context.Calificaciones
                .FirstOrDefault(c => c.PeliculaId == PeliculaId && c.UserId == userId);

            if (existente != null)
            {
                existente.Score = Score;
                existente.CreatedAt = DateTime.Now;
            }
            else
            {
                var calificacion = new Calificacion
                {
                    PeliculaId = PeliculaId,
                    Score = Score,
                    UserId = userId
                };
                _context.Calificaciones.Add(calificacion);
            }

            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "¡Gracias por tu voto!";
            return RedirectToAction("Index", "Peliculas");
        }
    }
}