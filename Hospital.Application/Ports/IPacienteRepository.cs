using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.Ports
{
    public interface IPacienteRepository
    {
        void Crear(Paciente paciente);
        Paciente ObtenerPorDocumento(string documento);
        List<Paciente> ObtenerTodos();
    }
}
