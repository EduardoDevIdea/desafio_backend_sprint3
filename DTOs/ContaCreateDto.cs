using System.ComponentModel.DataAnnotations;

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.DTOs
{
    public class ContaCreateDto
    {
        [Required(ErrorMessage = "O número da conta é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "O número da conta deve ter entre 3 e 20 caracteres.")]
        public string NumeroConta { get; set; } = string.Empty;

        [Required(ErrorMessage = "O titular é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O titular deve ter entre 3 e 100 caracteres.")]
        public string Titular { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "O saldo inicial não pode ser negativo.")]
        public decimal SaldoInicial { get; set; }

        [Required(ErrorMessage = "O tipo de conta é obrigatório.")]
        [RegularExpression("(?i)^(corrente|poupanca|empresarial)$",
            ErrorMessage = "Tipo deve ser: corrente, poupanca ou empresarial.")]
        public string TipoConta { get; set; } = string.Empty;

        // Campos específicos (opcionais conforme o tipo escolhido)
        public decimal? TaxaSaque { get; set; }
        public decimal? TaxaRendimento { get; set; }
        public decimal? LimiteEmprestimo { get; set; }
    }
}