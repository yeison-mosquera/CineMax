using CineMax.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CineMax.Controllers
{
    public class RankingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public RankingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<JsonResult> ObtenerRanking()
        {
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

            return Json(ranking);
        }

        // Opcional: vista completa de ranking
        public async Task<IActionResult> Index()
        {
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

            return View(ranking);
        }
    }
}