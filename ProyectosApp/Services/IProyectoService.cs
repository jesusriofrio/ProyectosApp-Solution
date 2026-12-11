using ProyectosApp.Models;

namespace ProyectosApp.Services
{
    // Capa de servicios: aísla la lógica de negocio/consultas de los
    // controladores (que quedan delgados) y la hace testeable de forma
    // aislada (ver ProyectosApp.Tests).
    public interface IProyectoService
    {
        Task<(List<Proyecto> Items, int TotalCount)> GetPagedAsync(
            string? search, EstadoProyecto? estado, string? sortOrder, int pageNumber, int pageSize);

        Task<Proyecto?> GetByIdAsync(int id);
        Task<Proyecto?> GetWithTareasAsync(int id);
        Task CreateAsync(Proyecto proyecto);
        Task UpdateAsync(Proyecto proyecto);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
