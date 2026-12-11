using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectosApp.Models;

namespace ProyectosApp.Services
{
    public interface ITareaService
    {
        Task<(List<Tarea> Items, int TotalCount)> GetPagedAsync(
            string? search, int? proyectoId, EstadoTarea? estado, PrioridadTarea? prioridad,
            string? sortOrder, int pageNumber, int pageSize);

        Task<Tarea?> GetByIdAsync(int id);
        Task<Tarea?> GetWithProyectoAsync(int id);
        Task CreateAsync(Tarea tarea);
        Task UpdateAsync(Tarea tarea);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<List<SelectListItem>> GetProyectosSelectListAsync();
    }
}
