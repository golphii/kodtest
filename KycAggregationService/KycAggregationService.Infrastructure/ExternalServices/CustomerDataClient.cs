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
        return GetInternal<PersonalDetailsDto>(new Uri($"personal-details/{ssn}"), cancellationToken);
    }

    public Task<ContactDetailsDto?> GetContactDetailsAsync(string ssn, CancellationToken cancellationToken)
    {
        return GetInternal<ContactDetailsDto>(new Uri($"contact-details/{ssn}"), cancellationToken);
    }

    public Task<KycFormDto?> GetKycFormAsync(string ssn, DateTime asOfDate, CancellationToken cancellationToken)
    {
        var date = asOfDate.ToString("yyyy-MM-dd");

        return GetInternal<KycFormDto>(new Uri($"kyc-form/{ssn}/{date}"), cancellationToken);
    }

    private async Task<T?> GetInternal<T>(Uri requestUri, CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(requestUri, cancellationToken);
        
        response.EnsureSuccessStatusCode();
        
        return System.Text.Json.JsonSerializer.Deserialize<T>(
            await response.Content.ReadAsStringAsync(cancellationToken));
    }
}
