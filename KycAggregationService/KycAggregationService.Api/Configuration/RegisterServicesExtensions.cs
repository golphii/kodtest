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
            const string configKey = "ExternalServices:CustomerDataApiUri";
            client.BaseAddress = new Uri(configuration[configKey] ?? throw new NullReferenceException(configKey));
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddScoped<Func<SqlConnection>>(_ =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            return () => new SqlConnection(connectionString);
        });
        
        services.AddScoped<ICustomerDataClient, CustomerDataClient>();
        services.AddScoped<ICustomerDataRepository, CustomerDataRepository>();
        services.AddScoped<IGetKycCustomerDataQueryHandler, GetKycCustomerDataQueryHandler>();

        return services;
    }
}
