using KycAggregationService.Application;
using KycAggregationService.Infrastructure.ExternalServices;
using KycAggregationService.Infrastructure.Persistence;

namespace KycAggregationService.Api.Configuration;

public static class RegisterServicesExtensions
{
    public static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient(nameof(CustomerDataClient), client =>
        {
            client.BaseAddress = new Uri("https://customerdataapi.azurewebsites.net/api/");
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddScoped<ICustomerDataClient, CustomerDataClient>();
        services.AddScoped<ICustomerDataRepository, CustomerDataRepository>();
        services.AddScoped<IGetKycCustomerDataQueryHandler, GetKycCustomerDataQueryHandler>();

        return services;
    }
}
