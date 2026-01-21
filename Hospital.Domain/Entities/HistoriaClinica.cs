using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Domain.Entities
{
    public class HistoriaClinica
    {
        public Guid Id { get; private set; }
        public Guid PacienteId { get; private set; }
        public Guid DoctorId { get; private set; }
        public DateTime Fecha { get; private set; }
        public string Diagnostico { get; private set; }
        public string Observaciones { get; private set; }

        protected HistoriaClinica() { }

        public HistoriaClinica(
            Guid pacienteId,
            Guid doctorId,
            DateTime fecha,
            string diagnostico,
            string observaciones)
        {
            Id = Guid.NewGuid();
            PacienteId = pacienteId;
            DoctorId = doctorId;
            Fecha = fecha;
            Diagnostico = diagnostico;
            Observaciones = observaciones;
        }
    }
}
