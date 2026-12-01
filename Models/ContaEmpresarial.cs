namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Models
{
    public class ContaEmpresarial : ContaBancaria
    {
        public decimal LimiteEmprestimo { get; set; }

        public override decimal CalcularValorSaque(decimal valor)
        {
            return valor; // sem taxa específica
        }
    }
}