namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Models
{
    public class Usuario
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
    }
}