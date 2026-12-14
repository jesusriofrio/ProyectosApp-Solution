using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectosApp.Models;

namespace ProyectosApp.Data
{
    // Hereda de IdentityDbContext para combinar las tablas de Identity
    // (usuarios, roles) con las tablas del dominio (Proyectos, Tareas)
    // en un único contexto y una única base de datos.
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Proyecto> Proyectos => Set<Proyecto>();
        public DbSet<Tarea> Tareas => Set<Tarea>();
        
        // ⬇️ NUEVO: DbSet para las entregas de los usuarios ⬇️
        public DbSet<Entrega> Entregas => Set<Entrega>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // Necesario: crea las tablas de Identity

            builder.Entity<Proyecto>(entity =>
            {
                entity.ToTable("Proyectos");
                entity.Property(p => p.Nombre).IsRequired();
            });

            builder.Entity<Tarea>(entity =>
            {
                entity.ToTable("Tareas");

                // Relación 1:N explícita con borrado en cascada:
                // al eliminar un Proyecto se eliminan sus Tareas.
                entity.HasOne(t => t.Proyecto)
                      .WithMany(p => p.Tareas)
                      .HasForeignKey(t => t.ProyectoId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ⬇️ NUEVO: Configuración de la entidad Entrega ⬇️
            builder.Entity<Entrega>(entity =>
            {
                entity.ToTable("Entregas");

                // Relación 1:N con Tarea (al eliminar una tarea, se eliminan sus entregas)
                entity.HasOne(e => e.Tarea)
                      .WithMany(t => t.Entregas)
                      .HasForeignKey(e => e.TareaId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Precisión de la nota (evita la advertencia de truncamiento)
                entity.Property(e => e.Nota).HasPrecision(5, 2);
            });
        }
    }
}