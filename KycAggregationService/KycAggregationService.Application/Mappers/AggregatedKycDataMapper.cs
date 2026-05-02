using KycAggregationService.Contracts;
using KycAggregationService.Infrastructure.ExternalServices.Dtos;
using KycAggregationService.Infrastructure.Persistence.Models;

namespace KycAggregationService.Application.Mappers;

public static class AggregatedKycDataMapper
{
    public static AggregatedKycData? Create(string ssn, PersonalDetailsDto? personalDetails, ContactDetailsDto? contactDetails, KycFormDto? kycForm)
    {
        if (personalDetails is null || contactDetails is null || kycForm is null) return null;

        var address = contactDetails.Address?.FirstOrDefault() is null
            ? string.Empty
            : $"{contactDetails.Address[0].Street}, {contactDetails.Address[0].PostalCode} {contactDetails.Address[0].City}";

        var incomeItem = kycForm.Items.FirstOrDefault(i => i.Key == "annual_income")?.Value;
        var income = int.TryParse(incomeItem, out var parsedIncome) ? parsedIncome : (int?)null;
        
        return new() 
        {
            Ssn = ssn,
            FirstName = personalDetails.FirstName!,
            LastName = personalDetails.SurName!,
            Address = address,
            PhoneNumber = contactDetails.PhoneNumbers?.FirstOrDefault(p => p.Preferred)?.Number,
            Email = contactDetails.Emails?.FirstOrDefault(e => e.Preferred)?.EmailAddress,
            TaxCountry = kycForm.Items.FirstOrDefault(i => i.Key == "tax_country")?.Value ?? string.Empty,
            Income = income
        };
    }
    
    public static AggregatedKycData? Create(AggregatedKycDataModel model)
    {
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
