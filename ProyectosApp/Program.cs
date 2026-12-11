using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectosApp.Data;
using ProyectosApp.Models;
using ProyectosApp.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------
// Cadena de conexión: NUNCA hardcodeada. Se toma de appsettings.json /
// appsettings.{Environment}.json, de "dotnet user-secrets" en desarrollo,
// o de la variable de entorno ConnectionStrings__DefaultConnection
// (la forma estándar en que ASP.NET Core lee configuración desde el entorno,
// usada en docker-compose.yml).
// ---------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No se encontró una cadena de conexión configurada. " +
        "Defínela en appsettings.Development.json, con 'dotnet user-secrets', " +
        "o mediante la variable de entorno ConnectionStrings__DefaultConnection.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ASP.NET Core Identity + roles, respaldado por el mismo DbContext.
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;                         // No accesible desde JavaScript
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Solo se envía sobre HTTPS/TLS
});

// Capa de servicios (lógica de negocio desacoplada de los controladores)
builder.Services.AddScoped<IProyectoService, ProyectoService>();
builder.Services.AddScoped<ITareaService, TareaService>();

builder.Services.AddControllersWithViews();

// Health checks para orquestadores (Kubernetes liveness/readiness probes, etc.)
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // ¿Quién eres? (middleware de autenticación)
app.UseAuthorization();  // ¿Qué puedes hacer? (middleware de autorización)

app.MapHealthChecks("/health");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Aplica migraciones pendientes y siembra roles/usuario admin/datos de ejemplo.
using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

app.Run();

// Expone la clase Program para que el proyecto de pruebas pueda referenciarla si hiciera falta.
public partial class Program { }
