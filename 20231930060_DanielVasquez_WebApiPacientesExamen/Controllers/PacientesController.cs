using Microsoft.AspNetCore.Mvc;
using WebApiPacientesExamen.Entities;
using WebApiPacientesExamen.Services;

namespace WebApiPacientesExamen.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly IPacienteService _service;

        public PacientesController(IPacienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var pacientes = await _service.ObtenerTodosAsync();
            return Ok(pacientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var paciente = await _service.ObtenerPorIdAsync(id);

            if (paciente == null)
                return NotFound("Paciente no encontrado.");

            return Ok(paciente);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] Paciente paciente)
        {
            var resultado = await _service.AgregarAsync(paciente);

            if (resultado != "Paciente agregado correctamente.")
                return BadRequest(resultado);

            return Ok(resultado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] Paciente paciente)
        {
            var resultado = await _service.ActualizarAsync(id, paciente);

            if (resultado == "Paciente no encontrado.")
                return NotFound(resultado);

            if (resultado != "Paciente actualizado correctamente.")
                return BadRequest(resultado);

            return Ok(resultado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await _service.EliminarAsync(id);

            if (resultado == "Paciente no encontrado.")
                return NotFound(resultado);

            return Ok(resultado);
        }
    }
}