using KycAggregationService.Infrastructure.Persistence.Models;

namespace KycAggregationService.Infrastructure.Persistence;

public interface ICustomerDataRepository
{
    Task<AggregatedKycDataModel?> GetAggregatedKycData(string ssn, CancellationToken cancellationToken = default);
    
    Task CreateAggregatedKycData(AggregatedKycDataModel model, CancellationToken cancellationToken = default);
}
