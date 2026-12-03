using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Models;

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Repositories
{
    public interface IContaRepository
    {
        Task<IEnumerable<ContaBancaria>> GetAllAsync();
        Task<ContaBancaria?> GetByIdAsync(int id);
        Task<ContaBancaria> CreateAsync(ContaBancaria conta);
        Task<ContaBancaria> UpdateAsync(ContaBancaria conta);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> NumeroContaJaExisteAsync(string numeroConta);
    }
}