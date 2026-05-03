using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using KycAggregationService.Application;
using KycAggregationService.Application.Exceptions;
using KycAggregationService.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

namespace KycAggregationService.Api.Configuration;

public static class RegisterEndpointsExtensions
{
    public static WebApplication RegisterEndpoints(this WebApplication app)
    {
        app.MapGet("/kyc-data/{ssn}", async (string ssn, [FromServices] IGetKycCustomerDataQueryHandler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.Handle(new GetKycCustomerDataQuery(ssn), cancellationToken);

                return result is null
                    ? Results.NotFound()
                    : Results.Ok(result);
            })
            .Produces<AggregatedKycData>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError)
            .WithName("GetAggregatedKycData")
            .WithTags("KYC Aggregation")
            .WithSummary("Get aggregated KYC data")
            .WithDescription("Returns aggregated KYC data for a given SSN")
            .AddOpenApiOperationTransformer((op, _, _) =>
            {
                op.OperationId = "GetAggregatedKycData";

                var ssnParam = op.Parameters.First();
                ssnParam.Description = "Social Security Number of the customer";

                op.Responses = new OpenApiResponses();
                op.Responses[$"{StatusCodes.Status200OK}"] = new OpenApiResponse
                {
                    Description = "Successful response",
                    Content = new Dictionary<string, OpenApiMediaType>
                    {
                        {
                            "application/json",
                            new OpenApiMediaType
                            {
                                Example = System.Text.Json.JsonSerializer.SerializeToNode(new AggregatedKycData
                                {
                                    Ssn = "19801115-1234",
                                    FirstName = "Lars",
                                    LastName = "Larsson",
                                    Address = "Smågatan 1",
                                    TaxCountry = "SE",
                                    Income = 550000
                                })
                            }
                        }
                    }
                };

                op.Responses[$"{StatusCodes.Status400BadRequest}"] = new OpenApiResponse
                {
                    Description = "Customer data not found",
                    Content = new Dictionary<string, OpenApiMediaType>
                    {
                        {
                            "application/json",
                            new OpenApiMediaType
                            {
                                Example = System.Text.Json.JsonSerializer.SerializeToNode(new ProblemDetails
                                {
                                    Title = nameof(CustomValidationException),
                                    Detail = "Invalid input value.",
                                    Status = StatusCodes.Status400BadRequest
                                })
                            }
                        }
                    }
                };

                op.Responses[$"{StatusCodes.Status404NotFound}"] = new OpenApiResponse
                {
                    Description = "Bad input",
                    Content = new Dictionary<string, OpenApiMediaType>
                    {
                        {
                            "application/json",
                            new OpenApiMediaType
                            {
                                Example = System.Text.Json.JsonSerializer.SerializeToNode(new
                                {
                                    Error = "Customer data not found for the provided SSN."
                                })
                            }
                        }
                    }
                };

                op.Responses[$"{StatusCodes.Status500InternalServerError}"] = new OpenApiResponse
                {
                    Description = "Internal server error",
                    Content = new Dictionary<string, OpenApiMediaType>
                    {
                        {
                            "application/json",
                            new OpenApiMediaType
                            {
                                Example = System.Text.Json.JsonSerializer.SerializeToNode(new
                                {
                                    Error = "An unexpected error occurred while processing the request."
                                })
                            }
                        }
                    }
                };

                return Task.CompletedTask;
            });

        return app;
    }
}    
