using Hospital.Application.UseCases.CrearPaciente;
using Hospital.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Api.Controllers
{
    [ApiController]
    [Route("api/pacientes")]
    public class PacientesController : ControllerBase
    {
        [HttpPost]
        public IActionResult CrearPaciente([FromBody] CrearPacienteRequest request)
        {
            var repo = new PacienteRepository();
            var useCase = new CrearPacienteUseCase(repo);

            useCase.Ejecutar(
                request.Nombre,
                request.FechaNacimiento,
                request.Documento
            );

            return Ok("Paciente creado correctamente");
        }
    }

    public class CrearPacienteRequest
    {
        public string Nombre { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Documento { get; set; }
    }
}
