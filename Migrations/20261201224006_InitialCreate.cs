using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Contas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NumeroConta = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Titular = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Saldo = table.Column<decimal>(type: "decimal(65,30)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contas", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ContasCorrentes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    TaxaSaque = table.Column<decimal>(type: "decimal(65,30)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContasCorrentes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContasCorrentes_Contas_Id",
                        column: x => x.Id,
                        principalTable: "Contas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ContasEmpresariais",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    LimiteEmprestimo = table.Column<decimal>(type: "decimal(65,30)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContasEmpresariais", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContasEmpresariais_Contas_Id",
                        column: x => x.Id,
                        principalTable: "Contas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ContasPoupancas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    TaxaRendimento = table.Column<decimal>(type: "decimal(65,30)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContasPoupancas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContasPoupancas_Contas_Id",
                        column: x => x.Id,
                        principalTable: "Contas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Contas",
                columns: new[] { "Id", "NumeroConta", "Saldo", "Titular" },
                values: new object[,]
                {
                    { 1, "CC-001", 1500.00m, "João Silva" },
                    { 2, "CP-001", 3000.00m, "Maria Souza" },
                    { 3, "CP-002", 5000.00m, "Pedro Santos" },
                    { 4, "CE-001", 20000.00m, "Empresa Alpha Ltda" },
                    { 5, "CE-002", 35000.00m, "Beta Comércio S.A." }
                });

            migrationBuilder.InsertData(
                table: "ContasCorrentes",
                columns: new[] { "Id", "TaxaSaque" },
                values: new object[] { 1, 2.50m });

            migrationBuilder.InsertData(
                table: "ContasEmpresariais",
                columns: new[] { "Id", "LimiteEmprestimo" },
                values: new object[,]
                {
                    { 4, 50000.00m },
                    { 5, 100000.00m }
                });

            migrationBuilder.InsertData(
                table: "ContasPoupancas",
                columns: new[] { "Id", "TaxaRendimento" },
                values: new object[,]
                {
                    { 2, 0.5m },
                    { 3, 0.6m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContasCorrentes");

            migrationBuilder.DropTable(
                name: "ContasEmpresariais");

            migrationBuilder.DropTable(
                name: "ContasPoupancas");

            migrationBuilder.DropTable(
                name: "Contas");
        }
    }
}
