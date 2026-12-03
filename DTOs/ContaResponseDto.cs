namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.DTOs
{
    public class ContaResponseDto
    {
        public int Id { get; set; }
        public string NumeroConta { get; set; } = string.Empty;
        public string Titular { get; set; } = string.Empty;
        public decimal Saldo { get; set; }
        public string TipoConta { get; set; } = string.Empty;
    }
}