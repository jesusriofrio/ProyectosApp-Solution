using System.ComponentModel.DataAnnotations;

namespace ProyectosApp.Models
{
    // Entidad "padre" de la relación 1:N (Proyecto -> Tareas)
    public class Proyecto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }

        public EstadoProyecto Estado { get; set; } = EstadoProyecto.Planificado;

        // Navegación: un proyecto tiene muchas tareas
        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
    }
}
