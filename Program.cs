using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Data;
using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Middleware;
using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Repositories;
using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---- 1) Registro de serviços no container de DI ----

builder.Services.AddControllers();

// DbContext (já estava do Passo 3)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Repositórios e serviços (Passo 5)
builder.Services.AddScoped<IContaRepository, ContaRepository>();
builder.Services.AddScoped<IContaService, ContaService>();

var app = builder.Build();

// ---- 2) Pipeline de requisições (middlewares) ----

// middleware de exceção deve ser o PRIMEIRO do pipeline,
// para capturar exceções de todos os middlewares seguintes.
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();