using Microsoft.AspNetCore.Identity;

namespace ProyectosApp.Models
{
    // Extiende el usuario por defecto de ASP.NET Core Identity
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        [System.ComponentModel.DataAnnotations.StringLength(100)]
        public string? NombreCompleto { get; set; }
    }
}
