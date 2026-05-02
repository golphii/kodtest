namespace KycAggregationService.Infrastructure.ExternalServices.Dtos;

using System.Text.Json.Serialization;

public class PhoneNumberDto
{
    [JsonPropertyName("preferred")]
    public bool Preferred { get; set; }

    [JsonPropertyName("number")]
    public string? Number { get; set; }
}
