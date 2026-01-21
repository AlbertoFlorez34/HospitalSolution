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
    public class HistoriaClinicaRepository : IHistoriaClinicaRepository
    {
        private readonly HospitalDbContext _context;

        public HistoriaClinicaRepository(HospitalDbContext context)
        {
            _context = context;
        }

        public void Crear(HistoriaClinica historia)
        {
            _context.HistoriasClinicas.Add(historia);
            _context.SaveChanges();
        }

        public List<HistoriaClinica> ObtenerPorPaciente(Guid pacienteId)
        {
            return _context.HistoriasClinicas
                .Where(h => h.PacienteId == pacienteId)
                .OrderByDescending(h => h.Fecha)
                .ToList();
        }
    }
}
