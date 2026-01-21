using Hospital.Application.Ports;
using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.UseCases.ConsultarHistoriaClinica
{
    public class ConsultarHistoriaClinicaPorPacienteUseCase
    {
        private readonly IHistoriaClinicaRepository _repository;

        public ConsultarHistoriaClinicaPorPacienteUseCase(IHistoriaClinicaRepository repository)
        {
            _repository = repository;
        }

        public List<HistoriaClinica> Ejecutar(Guid pacienteId)
        {
            return _repository.ObtenerPorPaciente(pacienteId);
        }
    }
}
