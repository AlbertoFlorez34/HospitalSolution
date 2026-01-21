using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.Ports
{
    public interface IDoctorRepository
    {
        void Crear(Doctor doctor);
        Doctor ObtenerPorId(Guid id);
        List<Doctor> ObtenerTodos();
    }
}
