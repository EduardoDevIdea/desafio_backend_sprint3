using System.ComponentModel.DataAnnotations;

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.DTOs
{
    public class ContaUpdateDto
    {
        [Required(ErrorMessage = "O titular é obrigatório.")]
        [StringLength(100, MinimumLength = 3)]
        public string Titular { get; set; } = string.Empty;
    }
}