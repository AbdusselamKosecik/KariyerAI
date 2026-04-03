using System.Net;
using System.Text.Json;
using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Infrastructure.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        HttpStatusCode statusCode;
        string message;
        List<string> errors = new();

        switch (exception)
        {
            case ValidationException appValEx:
                statusCode = HttpStatusCode.UnprocessableEntity;
                message = "errors.validation_failed";
                errors = appValEx.Errors.SelectMany(e => e.Value.Select(v => $"{e.Key}: {v}")).ToList();
                break;

            case FluentValidation.ValidationException fluentValEx:
                statusCode = HttpStatusCode.UnprocessableEntity;
                message = "errors.validation_failed";
                errors = fluentValEx.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToList();
                break;

            case BusinessRuleException bizEx:
                statusCode = HttpStatusCode.BadRequest;
                message = bizEx.Message;
                break;

            case NotFoundException notFoundEx:
                statusCode = HttpStatusCode.NotFound;
                message = notFoundEx.Message;
                break;

            case DomainException domainEx:
                statusCode = HttpStatusCode.BadRequest;
                message = domainEx.Message;
                break;

            case KeyNotFoundException:
                statusCode = HttpStatusCode.NotFound;
                message = "errors.record_not_found";
                break;

            case UnauthorizedAccessException:
                statusCode = HttpStatusCode.Unauthorized;
                message = "errors.unauthorized_access";
                break;

            default:
                statusCode = HttpStatusCode.InternalServerError;
                message = "errors.internal_server_error";
                _logger.LogError(exception, "Unhandled exception");
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            success = false,
            message,
            errors,
            traceId = context.TraceIdentifier
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await context.Response.WriteAsync(json);
    }
}
