using Microsoft.AspNetCore.Diagnostics;
using Recam.Api.Responses;
using Recam.Common.Exceptions;

namespace Recam.Api.Middlewares;

public class GlobalExceptionHandler: IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;



    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is UnauthorizedException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
            var unauthorizedResponse = ApiResponse<object>.Fail(exception.Message);
            await httpContext.Response.WriteAsJsonAsync(unauthorizedResponse, cancellationToken);
            return true;
        }


        _logger.LogError(exception, "Unhandled exception occurred");
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var response = ApiResponse<object>.Fail("An unexpected error occurred");
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
        
        return true;
    }
}
