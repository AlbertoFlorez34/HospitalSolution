using Hospital.Api.DTOs;
using Hospital.Application.UseCases.CrearEspecialidad;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Api.Controllers
{
    [ApiController]
    [Route("api/especialidades")]
    public class EspecialidadesController : ControllerBase
    {
        private readonly CrearEspecialidadUseCase _useCase;

        public EspecialidadesController(CrearEspecialidadUseCase useCase)
        {
            _useCase = useCase;
        }

        [HttpPost]
        public IActionResult Crear(CrearEspecialidadRequest request)
        {
            _useCase.Ejecutar(request.Nombre);
            return Ok();
        }
    }
}
