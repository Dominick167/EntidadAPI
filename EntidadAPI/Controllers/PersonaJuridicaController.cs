using Microsoft.AspNetCore.Mvc;
using EntidadAPI.Repositories;
using EntidadAPI.Models;
using EntidadAPI.DTOs;

namespace EntidadAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaJuridicaController : ControllerBase
    {
        private readonly PersonaJuridicaRepository _personaJuridicaRepository;
        private readonly PersonaRepository _personaRepository;

        public PersonaJuridicaController(PersonaJuridicaRepository personaJuridicaRepository, PersonaRepository personaRepository)
        {
            _personaJuridicaRepository = personaJuridicaRepository;
            _personaRepository = personaRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create(PersonaJuridicaCreateDto dto)
        {
            var idPersona = await _personaRepository.InsertPersona("JURIDICA");

            var juridica = new PersonaJuridica
            {
                IdPersona = idPersona,
                RazonSocial = dto.RazonSocial,
                Email = dto.Email
            };

            var result = await _personaJuridicaRepository.InsertPersonaJuridica(juridica);
            return Ok(new { IdJuridica = result });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _personaJuridicaRepository.GetAll();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var juridica = await _personaJuridicaRepository.GetById(id);
            if (juridica == null)
                return NotFound();

            return Ok(juridica);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PersonaJuridicaUpdateDto dto)
        {
            var juridica = new PersonaJuridica
            {
                IdJuridica = id,
                RazonSocial = dto.RazonSocial,
                Email = dto.Email
            };

            await _personaJuridicaRepository.Update(juridica);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _personaJuridicaRepository.Delete(id);
            return NoContent();
        }
    }
}
