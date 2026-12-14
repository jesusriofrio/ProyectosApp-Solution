using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectosApp.Data;
using ProyectosApp.Models;

namespace ProyectosApp.Controllers
{
    [Authorize] // Requiere que el usuario haya iniciado sesión
    public class EntregasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        // Extensiones permitidas y tamaño máximo (50 MB)
        private static readonly string[] ExtensionesPermitidas = { ".pdf", ".docx", ".pptx", ".zip" };
        private const long TamanioMaximo = 50 * 1024 * 1024; 

        public EntregasController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Entregas/MisTareas
        // Vista donde el usuario ve sus tareas asignadas
        [HttpGet]
        public async Task<IActionResult> MisTareas()
        {
            var usuarioActual = User.Identity?.Name;

            var tareas = await _context.Tareas
                .Include(t => t.Proyecto)
                .Include(t => t.Entregas)
                .Where(t => t.AsignadoA == usuarioActual)
                .OrderBy(t => t.FechaLimite)
                .ToListAsync();

            return View(tareas);
        }

        // POST: Entregas/Subir
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(52428800)] // 50 MB
        public async Task<IActionResult> Subir(int tareaId, IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
            {
                TempData["Error"] = "Debes seleccionar un archivo.";
                return RedirectToAction(nameof(MisTareas));
            }

            // Validar extensión
            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            if (!ExtensionesPermitidas.Contains(extension))
            {
                TempData["Error"] = "Formato no permitido. Solo .pdf, .docx, .pptx o .zip";
                return RedirectToAction(nameof(MisTareas));
            }

            // Validar tamaño
            if (archivo.Length > TamanioMaximo)
            {
                TempData["Error"] = "El archivo no puede superar los 50 MB.";
                return RedirectToAction(nameof(MisTareas));
            }

            // Verificar que la tarea exista
            var tarea = await _context.Tareas.FindAsync(tareaId);
            if (tarea == null)
            {
                return NotFound();
            }

            // Crear carpeta si no existe (por si acaso)
            var carpeta = Path.Combine(_env.ContentRootPath, "ArchivosSubidos");
            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            // Nombre único para evitar colisiones de archivos con el mismo nombre
            var nombreUnico = $"{Guid.NewGuid()}{extension}";
            var rutaFisica = Path.Combine(carpeta, nombreUnico);

            // Guardar el archivo en el disco
            using (var stream = new FileStream(rutaFisica, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            // Registrar la entrega en la Base de Datos
            var entrega = new Entrega
            {
                TareaId = tareaId,
                UsuarioId = User.Identity?.Name ?? "desconocido", 
                NombreArchivoOriginal = archivo.FileName,
                RutaArchivoServidor = nombreUnico, // Guardamos solo el nombre del archivo
                Extension = extension,
                FechaEnvio = DateTime.Now
            };

            _context.Entregas.Add(entrega);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "¡Archivo subido correctamente!";
            return RedirectToAction(nameof(MisTareas));
        }

        // GET: Entregas/Descargar/5
        public async Task<IActionResult> Descargar(int id)
        {
            var entrega = await _context.Entregas
                .Include(e => e.Tarea)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entrega == null)
                return NotFound();

            // Seguridad: solo el dueño de la entrega o un admin pueden descargar
            var esAdmin = User.IsInRole("Admin");
            var esDuenio = entrega.UsuarioId == User.Identity?.Name;

            if (!esAdmin && !esDuenio)
                return Forbid(); // Error 403 Prohibido

            var ruta = Path.Combine(_env.ContentRootPath, "ArchivosSubidos", entrega.RutaArchivoServidor);
            
            if (!System.IO.File.Exists(ruta))
                return NotFound("El archivo ya no existe en el servidor.");

            // Asignar el tipo de archivo correcto para que el navegador sepa cómo abrirlo
            var contentType = entrega.Extension switch
            {
                ".pdf" => "application/pdf",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".zip" => "application/zip",
                _ => "application/octet-stream"
            };

            return PhysicalFile(ruta, contentType, entrega.NombreArchivoOriginal);
        }
    }
}