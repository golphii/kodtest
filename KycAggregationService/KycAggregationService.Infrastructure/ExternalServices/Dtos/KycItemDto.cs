namespace KycAggregationService.Infrastructure.ExternalServices.Dtos;

using System.Text.Json.Serialization;

public class KycItemDto
{
    [JsonPropertyName("key")]
    public string? Key { get; set; }

    [JsonPropertyName("value")]
    public string? Value { get; set; }
}
