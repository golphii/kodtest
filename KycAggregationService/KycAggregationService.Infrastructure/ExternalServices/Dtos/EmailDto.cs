namespace KycAggregationService.Infrastructure.ExternalServices.Dtos;

using System.Text.Json.Serialization;

public class EmailDto
{
    [JsonPropertyName("preferred")]
    public bool Preferred { get; set; }

    [JsonPropertyName("email_address")]
    public string? EmailAddress { get; set; }
}
