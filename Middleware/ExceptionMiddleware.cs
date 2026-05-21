using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace TestLogging.Middleware
{
    public class ExceptionMiddleware(ILogger<ExceptionMiddleware> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError(exception,
                "Unhandled Exception Occured");



            var problemDetails = new ProblemDetails
            {
                Status = 500,
                Title = "Server Error",
                Detail = "An unexpected error occured",
            };

            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

             httpContext.Response.StatusCode = 500;

            await httpContext.Response.WriteAsJsonAsync(
                    problemDetails,
                    cancellationToken
                );

            return true;
        }
    }
}
