using Hospital.Application.Ports;
using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.UseCases.CrearDoctor
{
    public class CrearDoctorUseCase
    {
        private readonly IDoctorRepository _doctorRepo;
        private readonly IEspecialidadRepository _especialidadRepo;

        public CrearDoctorUseCase(
            IDoctorRepository doctorRepo,
            IEspecialidadRepository especialidadRepo)
        {
            _doctorRepo = doctorRepo;
            _especialidadRepo = especialidadRepo;
        }

        public void Ejecutar(string nombre, Guid especialidadId)
        {
            var especialidad = _especialidadRepo.ObtenerPorId(especialidadId);

            if (especialidad == null)
                throw new Exception("La especialidad no existe");

            var doctor = new Doctor(nombre, especialidadId);
            _doctorRepo.Crear(doctor);
        }
    }
}
