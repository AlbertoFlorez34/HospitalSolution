namespace Hospital.Api.DTOs
{
    public class CrearHistoriaClinicaRequest
    {
        public Guid PacienteId { get; set; }
        public Guid DoctorId { get; set; }
        public DateTime Fecha { get; set; }
        public string Diagnostico { get; set; }
        public string Observaciones { get; set; }
    }
}
