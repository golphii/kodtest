using KycAggregationService.Application.Mappers;
using KycAggregationService.Contracts;
using KycAggregationService.Infrastructure.ExternalServices;
using KycAggregationService.Infrastructure.Persistence;

namespace KycAggregationService.Application;

public class GetKycCustomerDataQueryHandler(ICustomerDataClient client, ICustomerDataRepository repository) : IGetKycCustomerDataQueryHandler
{
    public async Task<AggregatedKycData?> Handle(GetKycCustomerDataQuery query, CancellationToken cancellationToken)
    {
        var ssn = query.Ssn;

        var dbResult = await repository.GetAggregatedKycData(ssn, cancellationToken);
        if (dbResult != null) return AggregatedKycDataMapper.Create(dbResult);

        var personalDetailsTask = client.GetPersonalDetailsAsync(ssn, cancellationToken);
        var contactDetailsTask = client.GetContactDetailsAsync(ssn, cancellationToken);
        var kycFormTask = client.GetKycFormAsync(ssn, DateTime.UtcNow, cancellationToken);

        await Task.WhenAll(personalDetailsTask, contactDetailsTask, kycFormTask);

        var personalDetails =  personalDetailsTask.Result;
        var contactDetails = contactDetailsTask.Result;
        var kycForm = kycFormTask.Result;

        var result = AggregatedKycDataMapper.Create(ssn, personalDetails, contactDetails, kycForm);

        await repository.CreateAggregatedKycData(AggregatedKycDataMapper.CreateModel(result), cancellationToken);
        
        return result;
    }
}
