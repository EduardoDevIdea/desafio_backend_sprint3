using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro não tratado na requisição {Method} {Path}",
                    context.Request.Method, context.Request.Path);

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            // Se a resposta já começou a ser enviada, não é possível alterar
            if (context.Response.HasStarted)
                return;

            context.Response.ContentType = "application/json";

            // Mapeia o tipo de exceção para o status HTTP apropriado
            var (statusCode, mensagem) = ex switch
            {
                KeyNotFoundException => ((int)HttpStatusCode.NotFound, ex.Message),
                ArgumentException => ((int)HttpStatusCode.BadRequest, ex.Message),
                InvalidOperationException => ((int)HttpStatusCode.BadRequest, ex.Message),
                UnauthorizedAccessException => ((int)HttpStatusCode.Unauthorized, ex.Message),
                _ => ((int)HttpStatusCode.InternalServerError, "Ocorreu um erro interno no servidor.")
            };

            context.Response.StatusCode = statusCode;

            // Padroniza o corpo do erro no formato ProblemDetails (RFC 7807)
            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = mensagem,
                Detail = ex.Message,
                Instance = context.Request.Path
            };

            var json = JsonSerializer.Serialize(problem, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }
    }
}