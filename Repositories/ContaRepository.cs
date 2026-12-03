using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Data;
using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Models;
using Microsoft.EntityFrameworkCore;

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Repositories
{
    public class ContaRepository : IContaRepository
    {
        private readonly AppDbContext _context;

        public ContaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ContaBancaria>> GetAllAsync()
        {
            // O EF Core gera automaticamente o LEFT JOIN entre Contas e as 3 filhas (TPT)
            // e materializa o tipo concreto de cada linha.
            return await _context.Contas.ToListAsync();
        }

        public async Task<ContaBancaria?> GetByIdAsync(int id)
        {
            return await _context.Contas.FindAsync(id);
        }

        public async Task<ContaBancaria> CreateAsync(ContaBancaria conta)
        {
            _context.Contas.Add(conta);
            await _context.SaveChangesAsync();
            return conta;
        }

        public async Task<ContaBancaria> UpdateAsync(ContaBancaria conta)
        {
            _context.Contas.Update(conta);
            await _context.SaveChangesAsync();
            return conta;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var conta = await _context.Contas.FindAsync(id);
            if (conta == null) return false;

            _context.Contas.Remove(conta);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Contas.AnyAsync(c => c.Id == id);
        }

        public async Task<bool> NumeroContaJaExisteAsync(string numeroConta)
        {
            return await _context.Contas.AnyAsync(c => c.NumeroConta == numeroConta);
        }
    }
}