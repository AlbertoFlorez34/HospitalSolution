using Hospital.Application.Ports;
using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Infrastructure.Repositories
{
    public class PacienteRepository : IPacienteRepository
    {
        private static List<Paciente> _pacientes = new();

        public void Crear(Paciente paciente)
        {
            _pacientes.Add(paciente);
        }

        public Paciente ObtenerPorDocumento(string documento)
        {
            return _pacientes.FirstOrDefault(p => p.Documento == documento);
        }

        public List<Paciente> ObtenerTodos()
        {
            return _pacientes;
        }
    }
}
