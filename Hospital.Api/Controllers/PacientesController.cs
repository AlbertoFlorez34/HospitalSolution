using Hospital.Application.DTOs;
using Hospital.Application.UseCases.CrearPaciente;
using Hospital.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Api.Controllers
{
    [ApiController]
    [Route("api/pacientes")]
    public class PacientesController : ControllerBase
    {
        private readonly CrearPacienteUseCase _useCase;

        public PacientesController(CrearPacienteUseCase useCase)
        {
            _useCase = useCase;
        }

        [HttpPost]
        public IActionResult Crear([FromBody] CrearPacienteRequest request)
        {
            _useCase.Ejecutar(
                request.Nombre,
                request.FechaNacimiento,
                request.Documento);

            return Ok("Paciente creado correctamente");
        }
    }

}
