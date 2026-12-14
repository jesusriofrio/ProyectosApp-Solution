using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectosApp.Models
{
    public class Entrega
    {
        public int Id { get; set; }

        [Required]
        public int TareaId { get; set; }

        [ForeignKey(nameof(TareaId))]
        public Tarea? Tarea { get; set; }

        // El ID del usuario que sube el archivo (viene de ASP.NET Identity)
        [Required]
        public string UsuarioId { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string NombreArchivoOriginal { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string RutaArchivoServidor { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Extension { get; set; } = string.Empty;

        public DateTime FechaEnvio { get; set; } = DateTime.Now;

        // Calificación (nullable porque aún no se ha calificado)
        [Range(0, 10, ErrorMessage = "La nota debe estar entre 0 y 10")]
        public decimal? Nota { get; set; }

        [StringLength(1000)]
        public string? ComentariosAdmin { get; set; }

        public DateTime? FechaCalificacion { get; set; }
    }
}