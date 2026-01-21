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
    public class EspecialidadRepository : IEspecialidadRepository
    {
        private readonly HospitalDbContext _context;

        public EspecialidadRepository(HospitalDbContext context)
        {
            _context = context;
        }

        public void Crear(Especialidad especialidad)
        {
            _context.Especialidades.Add(especialidad);
            _context.SaveChanges();
        }

        public Especialidad ObtenerPorId(Guid id)
        {
            return _context.Especialidades.FirstOrDefault(e => e.Id == id);
        }

        public List<Especialidad> ObtenerTodas()
        {
            return _context.Especialidades.ToList();
        }
    }
}
