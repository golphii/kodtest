using KycAggregationService.Contracts;
using KycAggregationService.Infrastructure.ExternalServices;
using KycAggregationService.Infrastructure.Persistence;

namespace KycAggregationService.Application;

public class GetKycCustomerDataQueryHandler(ICustomerDataClient client, ICustomerDataRepository repository) : IGetKycCustomerDataQueryHandler
{
    private readonly ICustomerDataRepository _repository = repository;

    public async Task<AggregatedKycData?> Handle(GetKycCustomerDataQuery query, CancellationToken cancellationToken)
    {
        var ssn = query.Ssn;

        var personalTask = client.GetPersonalDetailsAsync(ssn, cancellationToken);
        var contactTask = client.GetContactDetailsAsync(ssn, cancellationToken);
        var kycTask = client.GetKycFormAsync(ssn, DateTime.UtcNow, cancellationToken);

        await Task.WhenAll(personalTask, contactTask, kycTask);

        var personal =  personalTask.Result;
        var contact = contactTask.Result;
        var kyc = kycTask.Result;

        if (personal is null || contact is null || kyc is null) return null;

        return new AggregatedKycData
        {
            Ssn = ssn,
            FirstName = personal.FirstName!,
            LastName = personal.SurName!,
            Address = contact.Address?.FirstOrDefault() is null
                ? ""
                : $"{contact.Address[0].Street}, {contact.Address[0].PostalCode} {contact.Address[0].City}",
            PhoneNumber = contact.PhoneNumbers?.FirstOrDefault(p => p.Preferred)?.Number,
            Email = contact.Emails?.FirstOrDefault(e => e.Preferred)?.EmailAddress,
            TaxCountry = kyc.Items.FirstOrDefault(i => i.Key == "tax_country")?.Value ?? "",
            Income = int.TryParse(
                kyc.Items.FirstOrDefault(i => i.Key == "income")?.Value,
                out var income)
                ? income
                : null
        };
    }
}
