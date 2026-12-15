using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectosApp.Models;

namespace ProyectosApp.Data
{

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Proyecto> Proyectos => Set<Proyecto>();
        public DbSet<Tarea> Tareas => Set<Tarea>();
        
       
        public DbSet<Entrega> Entregas => Set<Entrega>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); 

            builder.Entity<Proyecto>(entity =>
            {
                entity.ToTable("Proyectos");
                entity.Property(p => p.Nombre).IsRequired();
            });

            builder.Entity<Tarea>(entity =>
            {
                entity.ToTable("Tareas");

              
                entity.HasOne(t => t.Proyecto)
                      .WithMany(p => p.Tareas)
                      .HasForeignKey(t => t.ProyectoId)
                      .OnDelete(DeleteBehavior.Cascade);

                
                entity.HasQueryFilter(t => !t.IsDeleted);
            });

            builder.Entity<Entrega>(entity =>
            {
                entity.ToTable("Entregas");

                
                entity.HasOne(e => e.Tarea)
                      .WithMany(t => t.Entregas)
                      .HasForeignKey(e => e.TareaId)
                      .OnDelete(DeleteBehavior.Cascade);

                
                entity.Property(e => e.Nota).HasPrecision(5, 2);
            });
        }
    }
}