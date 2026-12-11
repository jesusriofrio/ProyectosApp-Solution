using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectosApp.Models;
using ProyectosApp.Services;
using ProyectosApp.ViewModels;

namespace ProyectosApp.Controllers
{
    [Authorize]
    public class TareasController : Controller
    {
        private readonly ITareaService _tareaService;
        private const int PageSize = 5;

        public TareasController(ITareaService tareaService)
        {
            _tareaService = tareaService;
        }

        // GET /Tareas?search=&proyectoId=&estado=&prioridad=&sortOrder=&page=
        [HttpGet]
        public async Task<IActionResult> Index(
            [FromQuery] string? search,
            [FromQuery] int? proyectoId,
            [FromQuery] EstadoTarea? estado,
            [FromQuery] PrioridadTarea? prioridad,
            [FromQuery] string? sortOrder,
            [FromQuery] int page = 1)
        {
            var (items, totalCount) = await _tareaService.GetPagedAsync(
                search, proyectoId, estado, prioridad, sortOrder, page, PageSize);

            var vm = new TareaIndexViewModel
            {
                Tareas = items.Select(ToViewModel).ToList(),
                Search = search,
                ProyectoId = proyectoId,
                Estado = estado?.ToString(),
                Prioridad = prioridad?.ToString(),
                SortOrder = sortOrder,
                PageNumber = page,
                PageSize = PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize),
                Proyectos = await _tareaService.GetProyectosSelectListAsync()
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var tarea = await _tareaService.GetWithProyectoAsync(id);
            if (tarea is null) return NotFound();

            return View(ToViewModel(tarea));
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new TareaViewModel
            {
                Proyectos = await _tareaService.GetProyectosSelectListAsync()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Titulo,Descripcion,Prioridad,Estado,FechaLimite,AsignadoA,ProyectoId")] TareaViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Proyectos = await _tareaService.GetProyectosSelectListAsync();
                return View(vm);
            }

            var tarea = new Tarea
            {
                Titulo = vm.Titulo,
                Descripcion = vm.Descripcion,
                Prioridad = vm.Prioridad,
                Estado = vm.Estado,
                FechaLimite = vm.FechaLimite,
                AsignadoA = vm.AsignadoA,
                ProyectoId = vm.ProyectoId
            };

            await _tareaService.CreateAsync(tarea);
            TempData["Success"] = $"Tarea '{tarea.Titulo}' creada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var tarea = await _tareaService.GetByIdAsync(id);
            if (tarea is null) return NotFound();

            var vm = ToViewModel(tarea);
            vm.Proyectos = await _tareaService.GetProyectosSelectListAsync();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Titulo,Descripcion,Prioridad,Estado,FechaLimite,AsignadoA,ProyectoId")] TareaViewModel vm)
        {
            if (id != vm.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                vm.Proyectos = await _tareaService.GetProyectosSelectListAsync();
                return View(vm);
            }

            if (!await _tareaService.ExistsAsync(id)) return NotFound();

            await _tareaService.UpdateAsync(new Tarea
            {
                Id = vm.Id,
                Titulo = vm.Titulo,
                Descripcion = vm.Descripcion,
                Prioridad = vm.Prioridad,
                Estado = vm.Estado,
                FechaLimite = vm.FechaLimite,
                AsignadoA = vm.AsignadoA,
                ProyectoId = vm.ProyectoId
            });

            TempData["Success"] = "Tarea actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var tarea = await _tareaService.GetWithProyectoAsync(id);
            if (tarea is null) return NotFound();

            return View(ToViewModel(tarea));
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await _tareaService.ExistsAsync(id)) return NotFound();

            await _tareaService.DeleteAsync(id);
            TempData["Success"] = "Tarea eliminada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private static TareaViewModel ToViewModel(Tarea t) => new()
        {
            Id = t.Id,
            Titulo = t.Titulo,
            Descripcion = t.Descripcion,
            Prioridad = t.Prioridad,
            Estado = t.Estado,
            FechaLimite = t.FechaLimite,
            AsignadoA = t.AsignadoA,
            ProyectoId = t.ProyectoId,
            ProyectoNombre = t.Proyecto?.Nombre
        };
    }
}
