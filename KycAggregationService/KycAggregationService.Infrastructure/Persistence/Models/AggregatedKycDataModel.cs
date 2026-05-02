namespace KycAggregationService.Infrastructure.Persistence.Models;

public class AggregatedKycDataModel
{
    public string Ssn { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string TaxCountry { get; set; } = null!;

    public int? Income { get; set; }
}
