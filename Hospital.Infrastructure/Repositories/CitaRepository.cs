using Hospital.Application.Ports;
using Hospital.Domain.Entities;
using Hospital.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Infrastructure.Repositories
{
    public class CitaRepository : ICitaRepository
    {
        private readonly HospitalDbContext _context;

        public CitaRepository(HospitalDbContext context)
        {
            _context = context;
        }

        public void Crear(Cita cita)
        {
            _context.Citas.Add(cita);
            _context.SaveChanges();
        }

        public bool DoctorTieneCita(Guid doctorId, DateTime fecha)
        {
            return _context.Citas.Any(c =>
                c.DoctorId == doctorId &&
                c.Fecha == fecha);
        }
    }
}
