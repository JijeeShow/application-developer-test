using AppDevTest.Api.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AppDevTest.Api.Middlewares;

// Catches every exception thrown by controllers/services and writes one standard error response.
public class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var status = exception switch
        {
            BadRequestException => StatusCodes.Status400BadRequest,
            NotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        };

        ProblemDetails problem;
        if (exception is BadRequestException { Field: not null } badRequest)
        {
            problem = new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                [badRequest.Field] = [badRequest.Message],
            });
        }
        else if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception");
            problem = new ProblemDetails { Title = "Something went wrong" };
        }
        else
        {
            problem = new ProblemDetails { Title = exception.Message };
        }

        problem.Status = status;
        httpContext.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }
}
