using Hospital.Application.UseCases.CrearCita;
using Hospital.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Api.Controllers
{
    [ApiController]
    [Route("api/citas")]
    public class CitasController : ControllerBase
    {
        [HttpPost]
        public IActionResult Crear([FromBody] CrearCitaRequest request)
        {
            var repo = new CitaRepository();
            var useCase = new CrearCitaUseCase(repo);

            useCase.Ejecutar(
                request.PacienteId,
                request.DoctorId,
                request.Fecha
            );

            return Ok("Cita creada correctamente");
        }
    }

    public class CrearCitaRequest
    {
        public Guid PacienteId { get; set; }
        public Guid DoctorId { get; set; }
        public DateTime Fecha { get; set; }
    }
}
