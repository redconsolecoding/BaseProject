using Application.Exceptions;
using Domain.Common;

namespace WebApi.Middleware;

public class ErrorHandlingMiddleware(
    RequestDelegate next,
    ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            if (exception is AppException rentMeException)
            {
                context.Response.StatusCode = rentMeException.ErrorDetails.Code;
                await context.Response.WriteAsJsonAsync(rentMeException.ErrorDetails);
            }
            else
            {
                logger.LogError("An unhandled exception occured @{exception}", exception);

                var errorDetails = new Error(
                    StatusCodes.Status500InternalServerError,
                    "Server Error",
                    ""
                );
                context.Response.StatusCode = errorDetails.Code;
                await context.Response.WriteAsJsonAsync(errorDetails);
            }
        }
    }
}