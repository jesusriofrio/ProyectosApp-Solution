using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectosApp.Models;

namespace ProyectosApp.Data
{
    // Aplica migraciones pendientes y siembra roles, un usuario
    // administrador y datos de ejemplo al iniciar la aplicación.
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "Usuario" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            const string adminEmail = "admin@proyectosapp.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser is null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    NombreCompleto = "Administrador",
                    EmailConfirmed = true
                };

                // La contraseña nunca se hardcodea: se toma de una variable de
                // entorno (ADMIN_PASSWORD) y solo cae a un valor de desarrollo
                // si esa variable no está definida.
                var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD") ?? "Admin#2026!";
                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            if (!await context.Proyectos.AnyAsync())
            {
                var proyecto1 = new Proyecto
                {
                    Nombre = "Migración a la nube",
                    Descripcion = "Migrar la infraestructura on-premise hacia Azure.",
                    FechaInicio = DateTime.Today.AddDays(-30),
                    Estado = EstadoProyecto.EnProgreso
                };

                var proyecto2 = new Proyecto
                {
                    Nombre = "Rediseño del portal web",
                    Descripcion = "Actualizar el portal corporativo con un nuevo diseño.",
                    FechaInicio = DateTime.Today.AddDays(-10),
                    Estado = EstadoProyecto.Planificado
                };

                context.Proyectos.AddRange(proyecto1, proyecto2);
                await context.SaveChangesAsync();

                context.Tareas.AddRange(
                    new Tarea
                    {
                        Titulo = "Inventario de servidores",
                        Prioridad = PrioridadTarea.Alta,
                        Estado = EstadoTarea.Completada,
                        ProyectoId = proyecto1.Id,
                        AsignadoA = "Carlos Pérez",
                        FechaLimite = DateTime.Today.AddDays(-20)
                    },
                    new Tarea
                    {
                        Titulo = "Configurar VPC en Azure",
                        Prioridad = PrioridadTarea.Urgente,
                        Estado = EstadoTarea.EnProgreso,
                        ProyectoId = proyecto1.Id,
                        AsignadoA = "Lucía Gómez",
                        FechaLimite = DateTime.Today.AddDays(5)
                    },
                    new Tarea
                    {
                        Titulo = "Wireframes de la nueva home",
                        Prioridad = PrioridadTarea.Media,
                        Estado = EstadoTarea.Pendiente,
                        ProyectoId = proyecto2.Id,
                        AsignadoA = "Ana Torres",
                        FechaLimite = DateTime.Today.AddDays(15)
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
