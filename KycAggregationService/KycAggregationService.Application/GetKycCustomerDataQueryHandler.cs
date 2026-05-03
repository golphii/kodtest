using KycAggregationService.Application.Mappers;
using KycAggregationService.Application.Validation;
using KycAggregationService.Contracts;
using KycAggregationService.Infrastructure.ExternalServices;
using KycAggregationService.Infrastructure.Persistence;

namespace KycAggregationService.Application;

public class GetKycCustomerDataQueryHandler(ICustomerDataClient client, ICustomerDataRepository repository) : IGetKycCustomerDataQueryHandler
{
    public async Task<AggregatedKycData?> Handle(GetKycCustomerDataQuery query, CancellationToken cancellationToken)
    {
        GetKycCustomerDataQueryValidator.ValidateQuery(query);
        
        var ssn = query.Ssn;

        var model = await repository.GetAggregatedKycData(ssn, cancellationToken);
        if (model != null) return AggregatedKycDataMapper.ToContract(model);

        var personalDetailsTask = client.GetPersonalDetailsAsync(ssn, cancellationToken);
        var contactDetailsTask = client.GetContactDetailsAsync(ssn, cancellationToken);
        var kycFormTask = client.GetKycFormAsync(ssn, DateTime.UtcNow, cancellationToken);

        await Task.WhenAll(personalDetailsTask, contactDetailsTask, kycFormTask);

        var personalDetails =  personalDetailsTask.Result;
        var contactDetails = contactDetailsTask.Result;
        var kycForm = kycFormTask.Result;

        var contract = AggregatedKycDataMapper.ToContract(ssn, personalDetails, contactDetails, kycForm);

        await repository.CreateAggregatedKycData(AggregatedKycDataMapper.ToModel(contract), cancellationToken);
        
        return contract;
    }
}
