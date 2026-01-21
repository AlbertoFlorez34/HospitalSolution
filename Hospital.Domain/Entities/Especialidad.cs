using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Domain.Entities
{
    public class Especialidad
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; }

        public Especialidad(string nombre)
        {
            Id = Guid.NewGuid();
            Nombre = nombre;
        }
    }
}
