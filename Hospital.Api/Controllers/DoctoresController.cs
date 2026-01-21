using Hospital.Api.DTOs;
using Hospital.Application.UseCases.CrearDoctor;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Api.Controllers
{
    [ApiController]
    [Route("api/doctores")]
    public class DoctoresController : ControllerBase
    {
        private readonly CrearDoctorUseCase _useCase;

        public DoctoresController(CrearDoctorUseCase useCase)
        {
            _useCase = useCase;
        }

        [HttpPost]
        public IActionResult Crear(CrearDoctorRequest request)
        {
            _useCase.Ejecutar(request.Nombre, request.EspecialidadId);
            return Ok();
        }
    }
}
