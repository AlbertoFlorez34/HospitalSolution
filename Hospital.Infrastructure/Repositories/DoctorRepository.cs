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
    public class DoctorRepository : IDoctorRepository
    {
        private readonly HospitalDbContext _context;

        public DoctorRepository(HospitalDbContext context)
        {
            _context = context;
        }

        public void Crear(Doctor doctor)
        {
            _context.Doctores.Add(doctor);
            _context.SaveChanges();
        }

        public Doctor ObtenerPorId(Guid id)
        {
            return _context.Doctores.FirstOrDefault(d => d.Id == id);
        }

        public List<Doctor> ObtenerTodos()
        {
            return _context.Doctores.ToList();
        }
    }
}
