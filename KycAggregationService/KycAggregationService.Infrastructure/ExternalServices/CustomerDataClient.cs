using KycAggregationService.Infrastructure.ExternalServices.Dtos;

namespace KycAggregationService.Infrastructure.ExternalServices;

public class CustomerDataClient : ICustomerDataClient
{
    private readonly HttpClient _httpClient;
    
    public CustomerDataClient(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(CustomerDataClient));
    }
    
    public Task<PersonalDetailsDto?> GetPersonalDetailsAsync(string ssn, CancellationToken cancellationToken)
    {
        return GetInternal<PersonalDetailsDto>($"personal-details/{ssn}", cancellationToken);
    }

    public Task<ContactDetailsDto?> GetContactDetailsAsync(string ssn, CancellationToken cancellationToken)
    {
        return GetInternal<ContactDetailsDto>($"contact-details/{ssn}", cancellationToken);
    }

    public Task<KycFormDto?> GetKycFormAsync(string ssn, DateTime asOfDate, CancellationToken cancellationToken)
    {
        var date = asOfDate.ToString("yyyy-MM-dd");

        return GetInternal<KycFormDto>($"kyc-form/{ssn}/{date}", cancellationToken);
    }

    private async Task<T?> GetInternal<T>(string url, CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(new Uri(url, UriKind.Relative), cancellationToken);
        
        response.EnsureSuccessStatusCode();
        
        return System.Text.Json.JsonSerializer.Deserialize<T>(
            await response.Content.ReadAsStringAsync(cancellationToken));
    }
}
