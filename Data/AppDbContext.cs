using BancoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ContaBancaria> Contas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Models;
            using Microsoft.EntityFrameworkCore;

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Data
    {
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }

            public DbSet<ContaBancaria> Contas { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // A configuração do discriminador TPH será adicionada no Passo 4,
                // quando as entidades filhas existirem. Deixamos vazio por enquanto
                // para o projeto compilar.
            }
        }
    }
    // Configuração TPH: a classe base vira uma tabela única
    modelBuilder.Entity<ContaBancaria>()
                .HasDiscriminator<string>("TipoConta")
                .HasValue<ContaCorrente>("Corrente")
                .HasValue<ContaPoupanca>("Poupanca")
                .HasValue<ContaEmpresarial>("Empresarial");

            // Configurações adicionais podem ser feitas aqui
        }
    }
}


