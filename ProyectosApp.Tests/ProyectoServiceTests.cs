using Microsoft.EntityFrameworkCore;
using ProyectosApp.Data;
using ProyectosApp.Models;
using ProyectosApp.Services;
using Xunit;

namespace ProyectosApp.Tests
{
    // Pruebas unitarias de la capa de servicios usando el proveedor InMemory
    // de EF Core, ejecutadas por "dotnet test" en el pipeline de CI/CD.
    public class ProyectoServiceTests
    {
        private static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CreateAsync_AgregaProyectoCorrectamente()
        {
            using var context = CreateContext();
            var service = new ProyectoService(context);

            var proyecto = new Proyecto { Nombre = "Proyecto de prueba", FechaInicio = DateTime.Today };
            await service.CreateAsync(proyecto);

            Assert.Equal(1, await context.Proyectos.CountAsync());
        }

        [Fact]
        public async Task GetPagedAsync_FiltraPorNombre()
        {
            using var context = CreateContext();
            context.Proyectos.AddRange(
                new Proyecto { Nombre = "Alpha", FechaInicio = DateTime.Today },
                new Proyecto { Nombre = "Beta", FechaInicio = DateTime.Today }
            );
            await context.SaveChangesAsync();

            var service = new ProyectoService(context);
            var (items, total) = await service.GetPagedAsync("Alpha", null, null, 1, 10);

            Assert.Equal(1, total);
            Assert.Equal("Alpha", items.Single().Nombre);
        }

        [Fact]
        public async Task DeleteAsync_EliminaProyectoExistente()
        {
            using var context = CreateContext();
            var proyecto = new Proyecto { Nombre = "Para borrar", FechaInicio = DateTime.Today };
            context.Proyectos.Add(proyecto);
            await context.SaveChangesAsync();

            var service = new ProyectoService(context);
            await service.DeleteAsync(proyecto.Id);

            Assert.Equal(0, await context.Proyectos.CountAsync());
        }

        [Fact]
        public async Task ExistsAsync_RetornaFalseParaIdInexistente()
        {
            using var context = CreateContext();
            var service = new ProyectoService(context);

            Assert.False(await service.ExistsAsync(999));
        }
    }
}
