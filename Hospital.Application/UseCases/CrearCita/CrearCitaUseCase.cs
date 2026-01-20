using Hospital.Application.Ports;
using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.UseCases.CrearCita
{
    public class CrearCitaUseCase
    {
        private readonly ICitaRepository _repository;

        public CrearCitaUseCase(ICitaRepository repository)
        {
            _repository = repository;
        }

        public void Ejecutar(Guid pacienteId, Guid doctorId, DateTime fecha)
        {
            var ocupada = _repository.DoctorTieneCita(doctorId, fecha);

            if (ocupada)
                throw new Exception("El doctor ya tiene una cita en esa fecha");

            var cita = new Cita(pacienteId, doctorId, fecha);
            _repository.Crear(cita);
        }
    }
}
