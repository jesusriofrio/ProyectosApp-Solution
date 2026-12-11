using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectosApp.Models;
using ProyectosApp.Services;

namespace ProyectosApp.Controllers.Api
{
    // API complementaria tipo REST que devuelve JSON (application/json),
    // a diferencia de las vistas MVC que devuelven HTML. Demuestra el uso
    // completo de verbos HTTP (GET/POST/PUT/PATCH/DELETE) y códigos de estado.
    [ApiController]
    [Route("api/tareas")]
    [Authorize]
    public class TareasApiController : ControllerBase
    {
        private readonly ITareaService _tareaService;

        public TareasApiController(ITareaService tareaService)
        {
            _tareaService = tareaService;
        }

        // GET api/tareas?proyectoId=1&estado=Pendiente
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int? proyectoId, [FromQuery] EstadoTarea? estado)
        {
            var (items, _) = await _tareaService.GetPagedAsync(null, proyectoId, estado, null, null, 1, 100);
            return Ok(items); // 200 OK
        }

        // GET api/tareas/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tarea = await _tareaService.GetByIdAsync(id);
            return tarea is null ? NotFound() : Ok(tarea); // 404 / 200
        }

        // POST api/tareas  (body: application/json)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Tarea tarea)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState); // 400

            await _tareaService.CreateAsync(tarea);
            // 201 Created + cabecera Location apuntando al nuevo recurso
            return CreatedAtAction(nameof(GetById), new { id = tarea.Id }, tarea);
        }

        // PUT api/tareas/5  (reemplazo completo del recurso)
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Tarea tarea)
        {
            if (id != tarea.Id) return BadRequest();
            if (!await _tareaService.ExistsAsync(id)) return NotFound();

            await _tareaService.UpdateAsync(tarea);
            return NoContent(); // 204
        }

        // PATCH api/tareas/5/estado  (actualización parcial: solo el estado)
        [HttpPatch("{id:int}/estado")]
        public async Task<IActionResult> CambiarEstado(int id, [FromBody] EstadoTarea nuevoEstado)
        {
            var tarea = await _tareaService.GetByIdAsync(id);
            if (tarea is null) return NotFound();

            tarea.Estado = nuevoEstado;
            await _tareaService.UpdateAsync(tarea);
            return Ok(tarea); // 200
        }

        // DELETE api/tareas/5 -> solo Admin
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _tareaService.ExistsAsync(id)) return NotFound();

            await _tareaService.DeleteAsync(id);
            return NoContent(); // 204
        }
    }
}
