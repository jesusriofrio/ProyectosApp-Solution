using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectosApp.Models
{
    // Entidad "hija" de la relación 1:N, contiene la clave foránea ProyectoId
    public class Tarea
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;
        public string Tema { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Descripcion { get; set; }

        public PrioridadTarea Prioridad { get; set; } = PrioridadTarea.Media;

        public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;

        [DataType(DataType.Date)]
        public DateTime? FechaLimite { get; set; }

        [StringLength(100)]
        public string? AsignadoA { get; set; }

        // Clave foránea hacia Proyecto
        [Required]
        public int ProyectoId { get; set; }

        [ForeignKey(nameof(ProyectoId))]
        public Proyecto? Proyecto { get; set; }
        public ICollection<Entrega> Entregas { get; set; } = new List<Entrega>();
    }
}
