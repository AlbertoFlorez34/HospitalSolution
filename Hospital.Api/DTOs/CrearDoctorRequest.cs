namespace Hospital.Api.DTOs
{
    public class CrearDoctorRequest
    {
        public string Nombre { get; set; }
        public Guid EspecialidadId { get; set; }
    }
}
