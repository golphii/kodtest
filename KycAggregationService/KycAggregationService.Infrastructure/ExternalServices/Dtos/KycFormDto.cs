namespace KycAggregationService.Infrastructure.ExternalServices.Dtos;

using System.Text.Json.Serialization;

public class KycFormDto
{
    [JsonPropertyName("items")]
    public List<KycItemDto> Items { get; set; } = [];
}
