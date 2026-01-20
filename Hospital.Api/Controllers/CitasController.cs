using Hospital.Application.DTOs;
using Hospital.Application.UseCases.CrearCita;
using Hospital.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Api.Controllers
{
    [ApiController]
    [Route("api/citas")]
    public class CitasController : ControllerBase
    {
        private readonly CrearCitaUseCase _useCase;

        public CitasController(CrearCitaUseCase useCase)
        {
            _useCase = useCase;
        }

        [HttpPost]
        public IActionResult Crear([FromBody] CrearCitaRequest request)
        {
            _useCase.Ejecutar(
                request.PacienteId,
                request.DoctorId,
                request.Fecha);

            return Ok("Cita creada correctamente");
        }
    }
}
