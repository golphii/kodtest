using System.Text.Json.Serialization;

namespace KycAggregationService.Contracts
{
    public class AggregatedKycData
    {
        [JsonPropertyName("ssn")]
        public string Ssn { get; set; } = null!;

        [JsonPropertyName("first_name")]
        public string FirstName { get; set; } = null!;

        [JsonPropertyName("last_name")]
        public string LastName { get; set; } = null!;

        [JsonPropertyName("address")]
        public string Address { get; set; } = null!;

        [JsonPropertyName("phone_number")]
        public string? PhoneNumber { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("tax_country")]
        public string TaxCountry { get; set; } = null!;

        [JsonPropertyName("income")]
        public int? Income { get; set; }
    }
}
