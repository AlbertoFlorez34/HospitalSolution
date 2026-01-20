using Hospital.Application.Ports;
using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Infrastructure.Repositories
{
    public class CitaRepository : ICitaRepository
    {
        private static List<Cita> _citas = new();

        public void Crear(Cita cita)
        {
            _citas.Add(cita);
        }

        public bool DoctorTieneCita(Guid doctorId, DateTime fecha)
        {
            return _citas.Any(c =>
                c.DoctorId == doctorId &&
                c.Fecha == fecha
            );
        }
    }
}
