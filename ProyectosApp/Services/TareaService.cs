using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectosApp.Data;
using ProyectosApp.Models;

namespace ProyectosApp.Services
{
    public class TareaService : ITareaService
    {
        private readonly ApplicationDbContext _context;

        public TareaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(List<Tarea> Items, int TotalCount)> GetPagedAsync(
            string? search,
            int? proyectoId,
            EstadoTarea? estado,
            PrioridadTarea? prioridad,
            string? sortOrder,
            int pageNumber,
            int pageSize,
            string? asignadoA = null)
        {
            var query = _context.Tareas.Include(t => t.Proyecto).AsQueryable();

            if (!string.IsNullOrEmpty(asignadoA))
            {
                query = query.Where(t => t.AsignadoA == asignadoA);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(t => t.Titulo.Contains(search)
                    || (t.AsignadoA != null && t.AsignadoA.Contains(search)));
            }

            if (proyectoId.HasValue)
            {
                query = query.Where(t => t.ProyectoId == proyectoId.Value);
            }

            if (estado.HasValue)
            {
                query = query.Where(t => t.Estado == estado.Value);
            }

            if (prioridad.HasValue)
            {
                query = query.Where(t => t.Prioridad == prioridad.Value);
            }

            query = sortOrder switch
            {
                "titulo_desc" => query.OrderByDescending(t => t.Titulo),
                "fecha" => query.OrderBy(t => t.FechaLimite),
                "fecha_desc" => query.OrderByDescending(t => t.FechaLimite),
                "prioridad" => query.OrderByDescending(t => t.Prioridad),
                _ => query.OrderBy(t => t.Titulo)
            };

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public Task<Tarea?> GetByIdAsync(int id) =>
            _context.Tareas.FirstOrDefaultAsync(t => t.Id == id);

        public async Task<Tarea?> GetWithProyectoAsync(int id)
        {
            return await _context.Tareas
                .Include(t => t.Proyecto)
                .Include(t => t.Entregas)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task CreateAsync(Tarea tarea)
        {
            _context.Tareas.Add(tarea);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Tarea tarea)
        {
            _context.Tareas.Update(tarea);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea != null)
            {
              
                tarea.IsDeleted = true;
                _context.Tareas.Update(tarea);
                await _context.SaveChangesAsync();
            }
        }

        public Task<bool> ExistsAsync(int id) =>
            _context.Tareas.AnyAsync(t => t.Id == id);

        public async Task<List<SelectListItem>> GetProyectosSelectListAsync()
        {
            return await _context.Proyectos
                .OrderBy(p => p.Nombre)
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Nombre })
                .ToListAsync();
        }
    }
}