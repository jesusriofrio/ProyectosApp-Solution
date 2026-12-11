using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProyectosApp.ViewModels
{
    public class TareaIndexViewModel
    {
        public List<TareaViewModel> Tareas { get; set; } = new();
        public string? Search { get; set; }
        public int? ProyectoId { get; set; }
        public string? Estado { get; set; }
        public string? Prioridad { get; set; }
        public string? SortOrder { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 5;
        public int TotalPages { get; set; }
        public IEnumerable<SelectListItem>? Proyectos { get; set; }
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
