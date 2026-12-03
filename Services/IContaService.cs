using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.DTOs;

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Services
{
    public interface IContaService
    {
        Task<IEnumerable<ContaResponseDto>> GetAllAsync();
        Task<ContaResponseDto?> GetByIdAsync(int id);
        Task<ContaResponseDto> CreateAsync(ContaCreateDto dto);
        Task<ContaResponseDto?> UpdateAsync(int id, ContaUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<decimal> RealizarSaqueAsync(int id, decimal valor);
    }
}