using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Domain.Entities
{
    public class Doctor
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; }
        public Guid EspecialidadId { get; private set; }

        public Doctor(string nombre, Guid especialidadId)
        {
            Id = Guid.NewGuid();
            Nombre = nombre;
            EspecialidadId = especialidadId;
        }
    }
}
