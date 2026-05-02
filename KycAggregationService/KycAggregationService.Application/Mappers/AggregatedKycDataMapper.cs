using KycAggregationService.Contracts;
using KycAggregationService.Infrastructure.ExternalServices.Dtos;
using KycAggregationService.Infrastructure.Persistence.Models;

namespace KycAggregationService.Application.Mappers;

public static class AggregatedKycDataMapper
{
    public static AggregatedKycDataModel ToModel(AggregatedKycData? data)
    {
        ArgumentNullException.ThrowIfNull(data);

        return new()
        {
            Ssn = data.Ssn,
            FirstName = data.FirstName,
            LastName = data.LastName,
            Address = data.Address,
            PhoneNumber = data.PhoneNumber,
            Email = data.Email,
            TaxCountry = data.TaxCountry,
            Income = data.Income
        };
    }
    
    public static AggregatedKycData? ToContract(string ssn, PersonalDetailsDto? personalDetails, ContactDetailsDto? contactDetails, KycFormDto? kycForm)
    {
        ArgumentNullException.ThrowIfNull(personalDetails);
        ArgumentNullException.ThrowIfNull(contactDetails);

        var address = contactDetails.Address?.FirstOrDefault() is null
            ? string.Empty
            : $"{contactDetails.Address[0].Street}, {contactDetails.Address[0].PostalCode} {contactDetails.Address[0].City}";

        var taxCountry = kycForm?.Items.FirstOrDefault(i => i.Key == "tax_country")?.Value ?? string.Empty;
        var incomeItem = kycForm?.Items.FirstOrDefault(i => i.Key == "annual_income")?.Value;
        var income = int.TryParse(incomeItem, out var parsedIncome) ? parsedIncome : (int?)null;
        
        return new() 
        {
            Ssn = ssn,
            FirstName = personalDetails.FirstName!,
            LastName = personalDetails.SurName!,
            Address = address,
            PhoneNumber = contactDetails.PhoneNumbers?.FirstOrDefault(p => p.Preferred)?.Number,
            Email = contactDetails.Emails?.FirstOrDefault(e => e.Preferred)?.EmailAddress,
            TaxCountry = taxCountry,
            Income = income
        };
    }
    
    public static AggregatedKycData? ToContract(AggregatedKycDataModel? model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new() 
        {
            Ssn = model.Ssn,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Address = model.Address,
            PhoneNumber = model.PhoneNumber,
            Email = model.Email,
            TaxCountry = model.TaxCountry,
            Income = model.Income
        };
    }
}
