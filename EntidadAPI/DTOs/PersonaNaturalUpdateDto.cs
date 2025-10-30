namespace EntidadAPI.DTOs
{
    public class PersonaNaturalUpdateDto
    {
        public string Nombres { get; set; } = null!;
        public string ApellidoPaterno { get; set; } = null!;
        public string ApellidoMaterno { get; set; } = null!;
        public int Edad { get; set; }
        public string Sexo { get; set; } = null!;
        public string TipoDocumento { get; set; } = null!;
        public string NumeroDocumento { get; set; } = null!;
        public string? Email { get; set; }
    }
}

