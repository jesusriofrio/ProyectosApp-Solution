namespace ProyectosApp.ViewModels
{
    // Agrupa los resultados paginados junto con el estado de los
    // filtros (query params) para reconstruir la vista y los enlaces
    // de paginación/orden sin perder los criterios aplicados.
    public class ProyectoIndexViewModel
    {
        public List<ProyectoViewModel> Proyectos { get; set; } = new();
        public string? Search { get; set; }
        public string? EstadoFiltro { get; set; }
        public string? SortOrder { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 5;
        public int TotalPages { get; set; }
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
