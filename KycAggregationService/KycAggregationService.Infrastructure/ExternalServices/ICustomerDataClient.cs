using KycAggregationService.Infrastructure.ExternalServices.Dtos;

namespace KycAggregationService.Infrastructure.ExternalServices;

public interface ICustomerDataClient
{
    Task<PersonalDetailsDto?> GetPersonalDetailsAsync(string ssn, CancellationToken cancellationToken);

    Task<ContactDetailsDto?> GetContactDetailsAsync(string ssn, CancellationToken cancellationToken);

    Task<KycFormDto?> GetKycFormAsync(string ssn, DateTime asOfDate, CancellationToken cancellationToken);
}
