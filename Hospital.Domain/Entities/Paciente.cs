using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Domain.Entities
{
    public class Paciente
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; }
        public DateTime FechaNacimiento { get; private set; }
        public string Documento { get; private set; }

        public Paciente(string nombre, DateTime fechaNacimiento, string documento)
        {
            Id = Guid.NewGuid();
            Nombre = nombre;
            FechaNacimiento = fechaNacimiento;
            Documento = documento;
        }
    }
}

