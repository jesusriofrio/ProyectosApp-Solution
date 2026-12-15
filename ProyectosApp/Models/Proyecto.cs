using System.ComponentModel.DataAnnotations;

namespace ProyectosApp.Models
{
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

        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
        public bool IsDeleted { get; set; } = false;
    }
}
