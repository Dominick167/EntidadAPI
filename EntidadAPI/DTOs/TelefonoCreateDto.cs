namespace EntidadAPI.DTOs
{
    public class TelefonoCreateDto
    {
        public int IdPersona { get; set; }
        public string Numero { get; set; } = null!;
        public string? Tipo { get; set; }
    }
}
