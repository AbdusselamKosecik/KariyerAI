using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace KariyerAI.Infrastructure.Middleware;

public class ResponseWrapperMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ResponseWrapperMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path.StartsWithSegments("/hangfire"))
        {
            await _next(context);
            return;
        }

        var originalBody = context.Response.Body;
        using var memoryStream = new MemoryStream();
        context.Response.Body = memoryStream;

        await _next(context);

        context.Response.Body = originalBody;
        memoryStream.Seek(0, SeekOrigin.Begin);
        var responseBody = await new StreamReader(memoryStream).ReadToEndAsync();

        var contentType = context.Response.ContentType ?? "";
        if (!contentType.Contains("json") && !string.IsNullOrEmpty(responseBody))
        {
            context.Response.ContentType = contentType;
            await context.Response.WriteAsync(responseBody);
            return;
        }

        if (responseBody.Contains("\"success\"") || responseBody.Contains("\"Success\""))
        {
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(responseBody);
            return;
        }

        object? data = null;
        if (!string.IsNullOrEmpty(responseBody))
        {
            try { data = JsonSerializer.Deserialize<object>(responseBody, JsonOptions); }
            catch { data = responseBody; }
        }

        var isSuccess = context.Response.StatusCode >= 200 && context.Response.StatusCode < 400;
        var wrapped = new
        {
            success = isSuccess,
            message = isSuccess ? (string?)null : "Bir hata oluştu",
            data = isSuccess ? data : null,
            errors = isSuccess ? Array.Empty<string>() : new[] { responseBody },
            traceId = context.TraceIdentifier
        };

        var json = JsonSerializer.Serialize(wrapped, JsonOptions);
        context.Response.ContentType = "application/json";
        if (context.Response.Headers.ContentLength != null)
            context.Response.Headers.ContentLength = null;

        if (context.Response.StatusCode != 204)
            await context.Response.WriteAsync(json);
    }
}
