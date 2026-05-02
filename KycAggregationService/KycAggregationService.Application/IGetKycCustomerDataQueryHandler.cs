using KycAggregationService.Contracts;

namespace KycAggregationService.Application;

public interface IGetKycCustomerDataQueryHandler
{
    Task<AggregatedKycData?> Handle(GetKycCustomerDataQuery query, CancellationToken cancellationToken);
}
