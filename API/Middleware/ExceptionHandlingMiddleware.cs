using Application.Responses;
using Microsoft.EntityFrameworkCore;

namespace API.Middleware;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger
)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
                throw;

            _logger.LogError(ex, $"Error: {context.Request.Method} {context.Request.Path}");

            context.Response.Clear();

            if (ex is DbUpdateException)
            {
                context.Response.StatusCode = 409;
                await context.Response.WriteAsJsonAsync(
                    GenericResponse<object>.Fail("Операция конфликтует со связанными данными.", 409));
                return;
            }

            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(
                GenericResponse<object>.Fail("Внутренняя ошибка сервера.", 500));
        }
    }
}
