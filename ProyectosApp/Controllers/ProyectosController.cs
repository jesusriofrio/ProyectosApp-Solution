using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectosApp.Models;
using ProyectosApp.Services;
using ProyectosApp.ViewModels;

namespace ProyectosApp.Controllers
{
    // Todo el controlador exige usuario autenticado; Delete exige además rol Admin.
    [Authorize]
    public class ProyectosController : Controller
    {
        private readonly IProyectoService _proyectoService;
        private const int PageSize = 5;

        public ProyectosController(IProyectoService proyectoService)
        {
            _proyectoService = proyectoService;
        }

        // GET /Proyectos?search=&estado=&sortOrder=&page=
        // Ruta semántica con query params para búsqueda, filtro, orden y paginación.
        [HttpGet]
        public async Task<IActionResult> Index(
            [FromQuery] string? search,
            [FromQuery] EstadoProyecto? estado,
            [FromQuery] string? sortOrder,
            [FromQuery] int page = 1)
        {
            var (items, totalCount) = await _proyectoService.GetPagedAsync(search, estado, sortOrder, page, PageSize);

            var vm = new ProyectoIndexViewModel
            {
                Proyectos = items.Select(ToViewModel).ToList(),
                Search = search,
                EstadoFiltro = estado?.ToString(),
                SortOrder = sortOrder,
                PageNumber = page,
                PageSize = PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize)
            };

            return View(vm); // 200 OK
        }

        // GET /Proyectos/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var proyecto = await _proyectoService.GetWithTareasAsync(id);
            if (proyecto is null)
            {
                return NotFound(); // 404
            }

            return View(ToViewModel(proyecto));
        }

        // GET /Proyectos/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ProyectoViewModel { FechaInicio = DateTime.Today });
        }

        // POST /Proyectos/Create
        // [Bind] restringe explícitamente los campos aceptados -> evita over-posting.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nombre,Descripcion,FechaInicio,FechaFin,Estado")] ProyectoViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                // Se vuelve a mostrar el formulario con los errores (equivalente conceptual a 400)
                return View(vm);
            }

            var proyecto = new Proyecto
            {
                Nombre = vm.Nombre,
                Descripcion = vm.Descripcion,
                FechaInicio = vm.FechaInicio,
                FechaFin = vm.FechaFin,
                Estado = vm.Estado
            };

            await _proyectoService.CreateAsync(proyecto);
            TempData["Success"] = $"Proyecto '{proyecto.Nombre}' creado correctamente.";

            // Patrón Post-Redirect-Get (PRG): 302 redirect hacia un GET tras el POST exitoso.
            return RedirectToAction(nameof(Index));
        }

        // GET /Proyectos/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var proyecto = await _proyectoService.GetByIdAsync(id);
            if (proyecto is null) return NotFound();

            return View(ToViewModel(proyecto));
        }

        // POST /Proyectos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Nombre,Descripcion,FechaInicio,FechaFin,Estado")] ProyectoViewModel vm)
        {
            if (id != vm.Id) return BadRequest(); // 400: inconsistencia entre ruta y cuerpo

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            if (!await _proyectoService.ExistsAsync(id)) return NotFound();

            await _proyectoService.UpdateAsync(new Proyecto
            {
                Id = vm.Id,
                Nombre = vm.Nombre,
                Descripcion = vm.Descripcion,
                FechaInicio = vm.FechaInicio,
                FechaFin = vm.FechaFin,
                Estado = vm.Estado
            });

            TempData["Success"] = "Proyecto actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Proyectos/Delete/5 -> solo Admin
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var proyecto = await _proyectoService.GetWithTareasAsync(id);
            if (proyecto is null) return NotFound();

            return View(ToViewModel(proyecto));
        }

        // POST /Proyectos/Delete/5 -> solo Admin (si no tiene el rol: 403 Forbidden vía AccessDenied)
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await _proyectoService.ExistsAsync(id)) return NotFound();

            await _proyectoService.DeleteAsync(id);
            TempData["Success"] = "Proyecto eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private static ProyectoViewModel ToViewModel(Proyecto p) => new()
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Descripcion = p.Descripcion,
            FechaInicio = p.FechaInicio,
            FechaFin = p.FechaFin,
            Estado = p.Estado,
            TotalTareas = p.Tareas?.Count ?? 0
        };
    }
}
