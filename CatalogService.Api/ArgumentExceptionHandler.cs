using Microsoft.AspNetCore.Diagnostics;

namespace CatalogService.Api;

// The services reject invalid input with ArgumentException. This turns it into 400 Bad Request (problem details).
internal sealed class ArgumentExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ArgumentException) return false;

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = { Status = StatusCodes.Status400BadRequest, Title = "Invalid request", Detail = exception.Message },
        });
    }
}
