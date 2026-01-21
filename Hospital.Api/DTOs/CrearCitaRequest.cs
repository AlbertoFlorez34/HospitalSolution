namespace Hospital.Api.DTOs
{
    public class CrearCitaRequest
    {
        public Guid PacienteId { get; set; }
        public Guid DoctorId { get; set; }
        public DateTime Fecha { get; set; }
    }
}
