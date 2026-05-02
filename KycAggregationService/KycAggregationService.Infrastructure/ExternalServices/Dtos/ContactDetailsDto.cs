namespace KycAggregationService.Infrastructure.ExternalServices.Dtos;

using System.Text.Json.Serialization;

public class ContactDetailsDto
{
    [JsonPropertyName("address")]
    public List<AddressDto> Address { get; set; } = [];

    [JsonPropertyName("emails")]
    public List<EmailDto> Emails { get; set; } = [];

    [JsonPropertyName("phone_numbers")]
    public List<PhoneNumberDto> PhoneNumbers { get; set; } = [];
}
