using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.Ports
{
    public interface IEspecialidadRepository
    {
        void Crear(Especialidad especialidad);
        Especialidad ObtenerPorId(Guid id);
        List<Especialidad> ObtenerTodas();
    }
}
