using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Models;

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Data
{
    /// <summary>
    /// Armazenamento simples em memória para fins acadêmicos.
    /// Em produção, usar tabela no banco + hash de senha.
    /// </summary>
    public static class UsuarioStore
    {
        public static readonly List<Usuario> Usuarios = new()
        {
            new Usuario { Username = "admin", Password = "admin123", Role = "Admin" },
            new Usuario { Username = "user",  Password = "user123",  Role = "User"  }
        };

        public static Usuario? Validar(string username, string password)
        {
            return Usuarios.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);
        }
    }
}