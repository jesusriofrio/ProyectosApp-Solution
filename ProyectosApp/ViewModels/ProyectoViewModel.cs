using System.ComponentModel.DataAnnotations;
using ProyectosApp.Models;

namespace ProyectosApp.ViewModels
{
    // ViewModel: separa el modelo de datos del formulario, evita over-posting
    // (solo expone los campos que el usuario puede editar) y centraliza
    // las Data Annotations para validación en servidor y cliente.
    public class ProyectoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Máximo 500 caracteres.")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de inicio")]
        public DateTime FechaInicio { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de fin")]
        public DateTime? FechaFin { get; set; }

        [Display(Name = "Estado")]
        public EstadoProyecto Estado { get; set; }

        public int TotalTareas { get; set; }
    }
}
