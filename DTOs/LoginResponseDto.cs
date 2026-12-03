namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiraEm { get; set; }
    }
}