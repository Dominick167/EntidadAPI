using EntidadAPI.DTOs;
using EntidadAPI.Models;
using EntidadAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EntidadAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonaNaturalController : ControllerBase
    {
        private readonly PersonaRepository _personaRepo;
        private readonly PersonaNaturalRepository _personaNaturalRepo;

        public PersonaNaturalController(PersonaRepository personaRepo, PersonaNaturalRepository personaNaturalRepo)
        {
            _personaRepo = personaRepo;
            _personaNaturalRepo = personaNaturalRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _personaNaturalRepo.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var persona = await _personaNaturalRepo.GetById(id);
            return persona == null ? NotFound() : Ok(persona);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PersonaNaturalCreateDto dto)
        {
            var idPersona = await _personaRepo.InsertPersona(new Persona { TipoPersona = "Natural" });

            var personaNatural = new PersonaNatural
            {
                IdPersona = idPersona,
                Nombres = dto.Nombres,
                ApellidoPaterno = dto.ApellidoPaterno,
                ApellidoMaterno = dto.ApellidoMaterno,
                Edad = dto.Edad,
                Sexo = dto.Sexo,
                TipoDocumento = dto.TipoDocumento,
                NumeroDocumento = dto.NumeroDocumento,
                Email = dto.Email
            };

            var idNatural = await _personaNaturalRepo.InsertPersonaNatural(personaNatural);
            return CreatedAtAction(nameof(GetById), new { id = idNatural }, personaNatural);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PersonaNaturalUpdateDto dto)
        {
            var persona = new PersonaNatural
            {
                IdNatural = id,
                Nombres = dto.Nombres,
                ApellidoPaterno = dto.ApellidoPaterno,
                ApellidoMaterno = dto.ApellidoMaterno,
                Edad = dto.Edad,
                Sexo = dto.Sexo,
                TipoDocumento = dto.TipoDocumento,
                NumeroDocumento = dto.NumeroDocumento,
                Email = dto.Email
            };

            await _personaNaturalRepo.Update(persona);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _personaNaturalRepo.Delete(id);
            return NoContent();
        }
    }
}
