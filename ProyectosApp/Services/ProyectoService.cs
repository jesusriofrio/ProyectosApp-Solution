using Microsoft.EntityFrameworkCore;
using ProyectosApp.Data;
using ProyectosApp.Models;

namespace ProyectosApp.Services
{
    public class ProyectoService : IProyectoService
    {
        private readonly ApplicationDbContext _context;

        public ProyectoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(List<Proyecto> Items, int TotalCount)> GetPagedAsync(
            string? search, EstadoProyecto? estado, string? sortOrder, int pageNumber, int pageSize)
        {
            var query = _context.Proyectos.Include(p => p.Tareas).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Nombre.Contains(search)
                    || (p.Descripcion != null && p.Descripcion.Contains(search)));
            }

            if (estado.HasValue)
            {
                query = query.Where(p => p.Estado == estado.Value);
            }

            query = sortOrder switch
            {
                "nombre_desc" => query.OrderByDescending(p => p.Nombre),
                "fecha" => query.OrderBy(p => p.FechaInicio),
                "fecha_desc" => query.OrderByDescending(p => p.FechaInicio),
                _ => query.OrderBy(p => p.Nombre)
            };

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public Task<Proyecto?> GetByIdAsync(int id) =>
            _context.Proyectos.FirstOrDefaultAsync(p => p.Id == id);

        public Task<Proyecto?> GetWithTareasAsync(int id) =>
            _context.Proyectos.Include(p => p.Tareas).FirstOrDefaultAsync(p => p.Id == id);

        public async Task CreateAsync(Proyecto proyecto)
        {
            _context.Proyectos.Add(proyecto);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Proyecto proyecto)
        {
            _context.Proyectos.Update(proyecto);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var proyecto = await _context.Proyectos.FindAsync(id);
            if (proyecto != null)
            {
                _context.Proyectos.Remove(proyecto);
                await _context.SaveChangesAsync();
            }
        }

        public Task<bool> ExistsAsync(int id) =>
            _context.Proyectos.AnyAsync(p => p.Id == id);
    }
}
