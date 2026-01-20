using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Domain.Entities
{
    public class Cita
    {
        public Guid Id { get; private set; }
        public Guid PacienteId { get; private set; }
        public Guid DoctorId { get; private set; }
        public DateTime Fecha { get; private set; }

        public Cita(Guid pacienteId, Guid doctorId, DateTime fecha)
        {
            if (fecha < DateTime.Now)
                throw new Exception("No se puede agendar una cita en el pasado");

            Id = Guid.NewGuid();
            PacienteId = pacienteId;
            DoctorId = doctorId;
            Fecha = fecha;
        }
    }
}
