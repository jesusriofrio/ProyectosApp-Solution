using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectosApp.Data;
using ProyectosApp.Models;

namespace ProyectosApp.Controllers
{
    // [Authorize(Roles = "Admin")] // Descomenta esta línea si usas roles estrictos
    [Authorize(Roles = "Admin")]
    public class CalificacionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CalificacionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Calificaciones (Lista de todas las entregas)
        public async Task<IActionResult> Index()
        {
            var entregas = await _context.Entregas
                .Include(e => e.Tarea)
                .ThenInclude(t => t!.Proyecto)
                .OrderByDescending(e => e.FechaEnvio)
                .ToListAsync();

            return View(entregas);
        }

        // POST: Calificaciones/Calificar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Calificar(int id, decimal nota, string? comentarios)
        {
            var entrega = await _context.Entregas.FindAsync(id);
            if (entrega == null)
                return NotFound();

            entrega.Nota = nota;
            entrega.ComentariosAdmin = comentarios;
            entrega.FechaCalificacion = DateTime.Now;

            _context.Update(entrega);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Calificación guardada correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}