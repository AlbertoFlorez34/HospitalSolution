using Hospital.Application.Ports;
using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.UseCases.CrearEspecialidad
{
    public class CrearEspecialidadUseCase
    {
        private readonly IEspecialidadRepository _repository;

        public CrearEspecialidadUseCase(IEspecialidadRepository repository)
        {
            _repository = repository;
        }

        public void Ejecutar(string nombre)
        {
            var especialidad = new Especialidad(nombre);
            _repository.Crear(especialidad);
        }
    }
}
