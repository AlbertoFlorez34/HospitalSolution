using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.DTOs
{
    public class CrearPacienteRequest
    {
        public string Nombre { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Documento { get; set; }
    }
}
