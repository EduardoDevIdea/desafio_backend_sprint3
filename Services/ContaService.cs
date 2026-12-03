using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.DTOs;
using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Models;
using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Repositories;

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Services
{
    public class ContaService : IContaService
    {
        private readonly IContaRepository _repository;

        public ContaService(IContaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ContaResponseDto>> GetAllAsync()
        {
            var contas = await _repository.GetAllAsync();
            return contas.Select(MapToResponse);
        }

        public async Task<ContaResponseDto?> GetByIdAsync(int id)
        {
            var conta = await _repository.GetByIdAsync(id);
            return conta == null ? null : MapToResponse(conta);
        }

        public async Task<ContaResponseDto> CreateAsync(ContaCreateDto dto)
        {
            // Regra: NumeroConta não pode se repetir
            if (await _repository.NumeroContaJaExisteAsync(dto.NumeroConta))
                throw new InvalidOperationException("Já existe uma conta com este número.");

            // Instancia a filha correta conforme o tipo informado
            ContaBancaria conta = dto.TipoConta.ToLower() switch
            {
                "corrente" => new ContaCorrente
                {
                    NumeroConta = dto.NumeroConta,
                    Titular = dto.Titular,
                    Saldo = dto.SaldoInicial,
                    TaxaSaque = dto.TaxaSaque ?? 2.50m
                },
                "poupanca" => new ContaPoupanca
                {
                    NumeroConta = dto.NumeroConta,
                    Titular = dto.Titular,
                    Saldo = dto.SaldoInicial,
                    TaxaRendimento = dto.TaxaRendimento ?? 0.5m
                },
                "empresarial" => new ContaEmpresarial
                {
                    NumeroConta = dto.NumeroConta,
                    Titular = dto.Titular,
                    Saldo = dto.SaldoInicial,
                    LimiteEmprestimo = dto.LimiteEmprestimo ?? 0m
                },
                _ => throw new ArgumentException("Tipo de conta inválido.")
            };

            var criada = await _repository.CreateAsync(conta);
            return MapToResponse(criada);
        }

        public async Task<ContaResponseDto?> UpdateAsync(int id, ContaUpdateDto dto)
        {
            var conta = await _repository.GetByIdAsync(id);
            if (conta == null) return null;

            conta.Titular = dto.Titular;
            await _repository.UpdateAsync(conta);
            return MapToResponse(conta);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<decimal> RealizarSaqueAsync(int id, decimal valor)
        {
            var conta = await _repository.GetByIdAsync(id);
            if (conta == null)
                throw new KeyNotFoundException("Conta não encontrada.");

            // Polimorfismo: cada filha aplica sua própria regra de saque
            var valorTotal = conta.CalcularValorSaque(valor);

            if (conta.Saldo < valorTotal)
                throw new InvalidOperationException("Saldo insuficiente.");

            conta.Saldo -= valorTotal;
            await _repository.UpdateAsync(conta);
            return conta.Saldo;
        }

        // Mapeia entidade -> DTO de resposta
        private static ContaResponseDto MapToResponse(ContaBancaria conta)
        {
            return new ContaResponseDto
            {
                Id = conta.Id,
                NumeroConta = conta.NumeroConta,
                Titular = conta.Titular,
                Saldo = conta.Saldo,
                // "ContaCorrente" -> "Corrente", "ContaPoupanca" -> "Poupanca", etc.
                TipoConta = conta.GetType().Name.Replace("Conta", "")
            };
        }
    }
}