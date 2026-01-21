using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.Ports
{
    public interface IHistoriaClinicaRepository
    {
        void Crear(HistoriaClinica historia);
        List<HistoriaClinica> ObtenerPorPaciente(Guid pacienteId);
    }
}
