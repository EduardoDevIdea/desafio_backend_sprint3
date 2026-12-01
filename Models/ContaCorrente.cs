namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Models
{
    public class ContaCorrente : ContaBancaria
    {
        public decimal TaxaSaque { get; set; } = 2.50m;

        public override decimal CalcularValorSaque(decimal valor)
        {
            return valor + TaxaSaque;
        }
    }
}
