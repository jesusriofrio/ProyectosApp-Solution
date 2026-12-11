using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectosApp.Models;

namespace ProyectosApp.ViewModels
{
    public class TareaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150)]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Display(Name = "Prioridad")]
        public PrioridadTarea Prioridad { get; set; } = PrioridadTarea.Media;

        [Display(Name = "Estado")]
        public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;

        [DataType(DataType.Date)]
        [Display(Name = "Fecha límite")]
        public DateTime? FechaLimite { get; set; }

        [StringLength(100)]
        [Display(Name = "Asignado a")]
        public string? AsignadoA { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un proyecto.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un proyecto válido.")]
        [Display(Name = "Proyecto")]
        public int ProyectoId { get; set; }

        public string? ProyectoNombre { get; set; }

        // Alimenta el <select> de la vista (relación N:1 desde Tarea hacia Proyecto)
        public IEnumerable<SelectListItem>? Proyectos { get; set; }
    }
}
