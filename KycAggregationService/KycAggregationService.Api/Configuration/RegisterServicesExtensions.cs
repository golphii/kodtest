using KycAggregationService.Application;
using KycAggregationService.Infrastructure.ExternalServices;
using KycAggregationService.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;

namespace KycAggregationService.Api.Configuration;

public static class RegisterServicesExtensions
{
    public static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient(nameof(CustomerDataClient), client =>
        {
            client.BaseAddress = new Uri(configuration["CustomerDataApiUri"] ?? throw new NullReferenceException("CustomerDataApiUri"));
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddScoped<Func<SqlConnection>>(_ =>
        {
            return () => new SqlConnection(configuration.GetConnectionString("Default"));
        });
        
        services.AddScoped<ICustomerDataClient, CustomerDataClient>();
        services.AddScoped<ICustomerDataRepository, CustomerDataRepository>();
        services.AddScoped<IGetKycCustomerDataQueryHandler, GetKycCustomerDataQueryHandler>();

        return services;
    }
}
