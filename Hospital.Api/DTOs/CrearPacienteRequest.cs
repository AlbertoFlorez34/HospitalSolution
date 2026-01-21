namespace Hospital.Api.DTOs
{
    public class CrearPacienteRequest
    {
        public string Nombre { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Documento { get; set; }
    }
}
