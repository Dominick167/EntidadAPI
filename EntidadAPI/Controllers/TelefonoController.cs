using EntidadAPI.DTOs;
using EntidadAPI.Models;
using EntidadAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EntidadAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TelefonoController : ControllerBase
    {
        private readonly TelefonoRepository _telefonoRepo;

        public TelefonoController(TelefonoRepository telefonoRepo)
        {
            _telefonoRepo = telefonoRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _telefonoRepo.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var telefono = await _telefonoRepo.GetById(id);
            return telefono == null ? NotFound() : Ok(telefono);
        }

        [HttpGet("persona/{idPersona}")]
        public async Task<IActionResult> GetByPersonaId(int idPersona)
        {
            var telefonos = await _telefonoRepo.GetByPersonaId(idPersona);
            return Ok(telefonos);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TelefonoCreateDto dto)
        {
            var telefono = new Telefono
            {
                IdPersona = dto.IdPersona,
                Numero = dto.Numero,
                Tipo = dto.Tipo
            };

            var id = await _telefonoRepo.InsertTelefono(telefono);
            return CreatedAtAction(nameof(GetById), new { id = id }, telefono);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Telefono dto)
        {
            dto.IdTelefono = id;
            await _telefonoRepo.Update(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _telefonoRepo.Delete(id);
            return NoContent();
        }
    }
}
