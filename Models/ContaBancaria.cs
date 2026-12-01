namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Models
{
    public abstract class ContaBancaria
    {
        public int Id { get; set; }
        public string NumeroConta { get; set; } = string.Empty;
        public string Titular { get; set; } = string.Empty;
        public decimal Saldo { get; set; }

        // Método abstrato: cada filha implementa com sua própria regra de saque
        public abstract decimal CalcularValorSaque(decimal valor);
    }
}