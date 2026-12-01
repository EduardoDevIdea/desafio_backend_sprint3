using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Models;
using Microsoft.EntityFrameworkCore;

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSet da classe base: cobre a hierarquia toda
        public DbSet<ContaBancaria> Contas { get; set; }

        // DbSets específicos (opcionais, mas úteis para consultas por tipo)
        public DbSet<ContaCorrente> ContasCorrentes { get; set; }
        public DbSet<ContaPoupanca> ContasPoupancas { get; set; }
        public DbSet<ContaEmpresarial> ContasEmpresariais { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Configuração TPT (Table Per Type) ----
            // A classe base vira a tabela "Contas".
            // Cada filha vira sua própria tabela, cuja PK também é FK para "Contas".
            modelBuilder.Entity<ContaBancaria>().ToTable("Contas");
            modelBuilder.Entity<ContaCorrente>().ToTable("ContasCorrentes");
            modelBuilder.Entity<ContaPoupanca>().ToTable("ContasPoupancas");
            modelBuilder.Entity<ContaEmpresarial>().ToTable("ContasEmpresariais");

            
            // ---- Seed: 5 registros de exemplo ----

            // HasData insere os registros via migration. Ids precisam ser explícitos
            // e ÚNICOS entre as filhas (pois compartilham a mesma PK herdada).

            modelBuilder.Entity<ContaCorrente>().HasData(
                new ContaCorrente
                {
                    Id = 1,
                    NumeroConta = "CC-001",
                    Titular = "João Silva",
                    Saldo = 1500.00m,
                    TaxaSaque = 2.50m
                }
            );

            modelBuilder.Entity<ContaPoupanca>().HasData(
                new ContaPoupanca
                {
                    Id = 2,
                    NumeroConta = "CP-001",
                    Titular = "Maria Souza",
                    Saldo = 3000.00m,
                    TaxaRendimento = 0.5m
                },
                new ContaPoupanca
                {
                    Id = 3,
                    NumeroConta = "CP-002",
                    Titular = "Pedro Santos",
                    Saldo = 5000.00m,
                    TaxaRendimento = 0.6m
                }
            );

            modelBuilder.Entity<ContaEmpresarial>().HasData(
                new ContaEmpresarial
                {
                    Id = 4,
                    NumeroConta = "CE-001",
                    Titular = "Empresa Alpha Ltda",
                    Saldo = 20000.00m,
                    LimiteEmprestimo = 50000.00m
                },
                new ContaEmpresarial
                {
                    Id = 5,
                    NumeroConta = "CE-002",
                    Titular = "Beta Comércio S.A.",
                    Saldo = 35000.00m,
                    LimiteEmprestimo = 100000.00m
                }
            );
        }
    }
}