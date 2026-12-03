using System.ComponentModel.DataAnnotations;

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.DTOs
{
    public class SaqueDto
    {
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor do saque deve ser maior que zero.")]
        public decimal Valor { get; set; }
    }
}