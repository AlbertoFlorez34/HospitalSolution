using Hospital.Api.DTOs;
using Hospital.Application.UseCases.ConsultarHistoriaClinica;
using Hospital.Application.UseCases.CrearHistoriaClinica;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Api.Controllers
{
    [ApiController]
    [Route("api/historias-clinicas")]
    public class HistoriasClinicasController : ControllerBase
    {
        private readonly CrearHistoriaClinicaUseCase _useCase;
        private readonly ConsultarHistoriaClinicaPorPacienteUseCase _consultaUseCase;

        public HistoriasClinicasController(
            CrearHistoriaClinicaUseCase useCase,
            ConsultarHistoriaClinicaPorPacienteUseCase consultaUseCase)
        {
            _useCase = useCase;
            _consultaUseCase = consultaUseCase;
        }

        [HttpPost]
        public IActionResult Crear([FromBody] CrearHistoriaClinicaRequest request)
        {
            _useCase.Ejecutar(
                request.PacienteId,
                request.DoctorId,
                request.Fecha,
                request.Diagnostico,
                request.Observaciones);

            return Ok("Historia clínica creada correctamente");
        }

        [HttpGet("paciente/{pacienteId}")]
        public IActionResult ObtenerPorPaciente(Guid pacienteId)
        {
            var historias = _consultaUseCase.Ejecutar(pacienteId);
            return Ok(historias);
        }
    }
}
