using Hospital.Application.Ports;
using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.UseCases.CrearHistoriaClinica
{
    public class CrearHistoriaClinicaUseCase
    {
        private readonly IHistoriaClinicaRepository _repository;

        public CrearHistoriaClinicaUseCase(IHistoriaClinicaRepository repository)
        {
            _repository = repository;
        }

        public void Ejecutar(
            Guid pacienteId,
            Guid doctorId,
            DateTime fecha,
            string diagnostico,
            string observaciones)
        {
            var historia = new HistoriaClinica(
                pacienteId,
                doctorId,
                fecha,
                diagnostico,
                observaciones);

            _repository.Crear(historia);
        }
    }
}
