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
    public class PacienteRepository : IPacienteRepository
    {
        private readonly HospitalDbContext _context;

        public PacienteRepository(HospitalDbContext context)
        {
            _context = context;
        }

        public void Crear(Paciente paciente)
        {
            _context.Pacientes.Add(paciente);
            _context.SaveChanges();
        }

        public Paciente ObtenerPorDocumento(string documento)
        {
            return _context.Pacientes
                .FirstOrDefault(p => p.Documento == documento);
        }

        public List<Paciente> ObtenerTodos()
        {
            return _context.Pacientes.ToList();
        }
    }
}
