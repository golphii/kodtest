using KycAggregationService.Application;
using Microsoft.AspNetCore.Mvc;

namespace KycAggregationService.Api.Configuration;

public static class RegisterEndpointsExtensions
{
    public static WebApplication RegisterEndpoints(this WebApplication app)
    {
        app.MapGet("/kyc-data/{ssn}", async (string ssn, [FromServices] IGetKycCustomerDataQueryHandler handler, CancellationToken cancellationToken) =>
            {
                var result = await handler.Handle(new GetKycCustomerDataQuery(ssn), cancellationToken);
        
                return result is null
                    ? Results.NotFound()
                    : Results.Ok(result);
            })
            .WithName("GetAggregatedKycData");

        return app;
    }
}
