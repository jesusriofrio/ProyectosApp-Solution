using Microsoft.AspNetCore.Mvc;
using ProyectosApp.Models;
using ProyectosApp.Services;

namespace ProyectosApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProyectoService _proyectoService;
        private readonly ITareaService _tareaService;

        public HomeController(IProyectoService proyectoService, ITareaService tareaService)
        {
            _proyectoService = proyectoService;
            _tareaService = tareaService;
        }

        // GET /  -> 200 OK con un pequeño dashboard
        public async Task<IActionResult> Index()
        {
            var (_, totalProyectos) = await _proyectoService.GetPagedAsync(null, null, null, 1, 1);
            var (tareas, totalTareas) = await _tareaService.GetPagedAsync(null, null, null, null, null, 1, int.MaxValue);

            ViewBag.TotalProyectos = totalProyectos;
            ViewBag.TotalTareas = totalTareas;
            ViewBag.TareasPendientes = tareas.Count(t => t.Estado == EstadoTarea.Pendiente);

            return View();
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}
