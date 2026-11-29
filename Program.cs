using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---- 1) Registro de serviços no container de DI ----

builder.Services.AddControllers();

// Registra o AppDbContext com o provider MySQL (Pomelo)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// (Swagger será configurado no Passo 10)

var app = builder.Build();

// ---- 2) Pipeline de requisições (middlewares) ----

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();