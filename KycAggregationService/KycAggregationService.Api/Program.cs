using KycAggregationService.Application;
using KycAggregationService.Infrastructure.ExternalServices;
using KycAggregationService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHttpClient(nameof(CustomerDataClient), client =>
{
    client.BaseAddress = new Uri("https://customerdataapi.azurewebsites.net/api/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddScoped<ICustomerDataClient, CustomerDataClient>();
builder.Services.AddScoped<ICustomerDataRepository, CustomerDataRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/kyc-data/{ssn}", async (string ssn, IGetKycCustomerDataQueryHandler handler, CancellationToken cancellationToken) =>
    {
        var result = await handler.Handle(new GetKycCustomerDataQuery(ssn), cancellationToken);
        
        return result is null
            ? Results.NotFound()
            : Results.Ok(result);
    })
.WithName("GetAggregatedKycData");

app.Run();
