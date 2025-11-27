using System.Net;
using System.Text.Json;

namespace Indigo.API.Middlewares;

public class GlobalExceptionHandlerMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            context.Response.ContentType = "application/json";
            var code = HttpStatusCode.InternalServerError;
            if (ex is KeyNotFoundException) code = HttpStatusCode.NotFound;
            if (ex is ArgumentException) code = HttpStatusCode.BadRequest;
            if (ex is InvalidOperationException) code = HttpStatusCode.BadRequest;

            context.Response.StatusCode = (int)code;
            var result = JsonSerializer.Serialize(new { error = ex.Message });
            await context.Response.WriteAsync(result);
        }
    }
}
