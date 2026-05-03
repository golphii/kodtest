using KycAggregationService.Api.Configuration;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi(o => 
{
    o.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
    o.AddDocumentTransformer((document, _, _) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "KYC Aggregation API Service",
            Version = "1.0.0",
            Description = "API for aggregating KYC (Know Your Customer) data"
        };

        return Task.CompletedTask;
    });
});

builder.Services.RegisterServices(builder.Configuration);
builder.Services.AddProblemDetails();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.RegisterErrorHandling();
app.RegisterEndpoints();

app.Run();
