namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Models
{
    public class ContaPoupanca : ContaBancaria
    {
        public decimal TaxaRendimento { get; set; } = 0.5m;

        public override decimal CalcularValorSaque(decimal valor)
        {
            return valor; // sem taxa
        }

        public decimal CalcularRendimento()
        {
            return Saldo * (TaxaRendimento / 100);
        }
    }
}