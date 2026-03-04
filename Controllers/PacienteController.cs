using Microsoft.AspNetCore.Mvc;
using WebApiPacientes.Models;
using WebApiPacientes.Services;

namespace WebApiPacientes.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacienteController : ControllerBase
    {
        private readonly PacienteService _service;
        private readonly PacienteDomainService _domainService;

        public PacienteController(PacienteService service, PacienteDomainService domainService)
        {
            _service = service;
            _domainService = domainService;
        }

        // GET: api/paciente
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        // GET: api/paciente/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var paciente = _service.GetById(id);
            if (paciente == null) return NotFound("Paciente no encontrado");
            return Ok(paciente);
        }

        // POST: api/paciente
        [HttpPost]
        public IActionResult Add([FromBody] Paciente paciente)
        {
            try
            {
                _domainService.ValidarPaciente(paciente);
                _service.Add(paciente);
                return Ok(paciente);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/paciente/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Paciente paciente)
        {
            var existente = _service.GetById(id);
            if (existente == null) return NotFound("Paciente no encontrado");

            try
            {
                paciente.Id = id;
                _domainService.ValidarPaciente(paciente);
                _service.Update(paciente);
                return Ok(paciente);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/paciente/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existente = _service.GetById(id);
            if (existente == null) return NotFound("Paciente no encontrado");

            _service.Delete(id);
            return Ok("Paciente eliminado");
        }
    }
}