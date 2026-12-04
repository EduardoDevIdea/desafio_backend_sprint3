using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Data;
using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Middleware;
using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Repositories;
using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ---- Registro de serviços ----

builder.Services.AddControllers();

// ---- Swagger ----
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Desafio Backend Sprint 3 — API Bancária",
        Version = "v1",
        Description = "API REST para gerenciamento de contas bancárias (Corrente, Poupança e Empresarial)."
    });

    // Define o esquema de segurança JWT (Bearer)
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",          // minúsculo, conforme RFC 7235
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Cole o token JWT retornado por /api/auth/login."
    });

    // PADRÃO NOVO (Swashbuckle 10.x): AddSecurityRequirement recebe um delegate
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});


// DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Repositórios e serviços
builder.Services.AddScoped<IContaRepository, ContaRepository>();
builder.Services.AddScoped<IContaService, ContaService>();

// ---- JWT ----
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key não configurada.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization(options =>
{
    // Policy "AdminOnly": exige que o usuário tenha a claim "role" = "Admin"
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));
});

var app = builder.Build();

// ---- 2) Pipeline ----

app.UseMiddleware<ExceptionMiddleware>();

// Swagger (apenas em desenvolvimento)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Desafio Sprint 3 v1");
        options.RoutePrefix = "swagger"; // UI em /swagger
    });
}

app.UseHttpsRedirection();

// Habilita o fornecimento de arquivos da pasta wwwroot
// 1. Reescreve a URL da raiz (/) para /index.html
app.UseDefaultFiles();

// 2. Serve o arquivo estático solicitado (o index.html reescrito)
app.UseStaticFiles();

// 3. Mapeia os demais assets (sua configuração atual)
app.MapStaticAssets();

// UseAuthentication ANTES de UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();