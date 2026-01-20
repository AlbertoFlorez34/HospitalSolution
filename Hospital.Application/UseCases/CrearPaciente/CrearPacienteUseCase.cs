using Hospital.Application.Ports;
using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.UseCases.CrearPaciente
{
    public class CrearPacienteUseCase
    {
        private readonly IPacienteRepository _repository;

        public CrearPacienteUseCase(IPacienteRepository repository)
        {
            _repository = repository;
        }

        public void Ejecutar(string nombre, DateTime fechaNacimiento, string documento)
        {
            var existente = _repository.ObtenerPorDocumento(documento);

            if (existente != null)
                throw new Exception("El paciente ya existe");

            var paciente = new Paciente(nombre, fechaNacimiento, documento);
            _repository.Crear(paciente);
        }
    }
}
