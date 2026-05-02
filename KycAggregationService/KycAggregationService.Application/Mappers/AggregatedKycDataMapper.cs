using KycAggregationService.Contracts;
using KycAggregationService.Infrastructure.ExternalServices.Dtos;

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
}
