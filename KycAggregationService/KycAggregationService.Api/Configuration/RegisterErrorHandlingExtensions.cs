using KycAggregationService.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace KycAggregationService.Api.Configuration;

public static class RegisterErrorHandlingExtensions
{
    public static WebApplication RegisterErrorHandling(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.UseExceptionHandler(appError =>
        {
            appError.Run(async context =>
            {
                var exception = context.Features
                    .Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()
                    ?.Error;

                if (exception == null) return;

                var logger = context.RequestServices
                    .GetRequiredService<ILogger<Program>>();

                LogException(exception, logger);
                
                var problem = exception switch
                {
                    DomainException de => ToProblemDetails(de.Title, de.Message, StatusCodes.Status400BadRequest),
                    CustomValidationException ve => ToProblemDetails(ve.Title, ve.Message, StatusCodes.Status400BadRequest),
                    _ => new ProblemDetails
                    {
                        Title = "Unexpected error",
                        Detail = exception?.Message,
                        Status = StatusCodes.Status500InternalServerError
                    }
                };

                context.Response.StatusCode = problem.Status.Value;
                context.Response.ContentType = "application/problem+json";

                await context.Response.WriteAsJsonAsync(problem);
            });
        });
        
        return app;
    }

    private static ProblemDetails ToProblemDetails(string title, string detail, int status)
    {
        return new()
        {
            Detail = detail,
            Title = title,
            Status = status
        };
    }
    
    private static void LogException(Exception ex, ILogger logger)
    {
        switch (ex)
        {
            case CustomValidationException:
                return;
    
            case DomainException de:
                logger.LogWarning(ex, "Domain error: {Title}", de.Title);
                return;
    
            default:
                logger.LogError(ex, "Unhandled exception");
                return;
        }
    }
}
