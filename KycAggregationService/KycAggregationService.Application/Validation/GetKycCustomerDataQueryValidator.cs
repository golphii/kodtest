using System.ComponentModel.DataAnnotations;

namespace KycAggregationService.Application.Validation;

public class GetKycCustomerDataQueryValidator
{
    public static void ValidateQuery(GetKycCustomerDataQuery query)
    {
        if (string.IsNullOrWhiteSpace(query.Ssn))
        {
            throw new ValidationException("Ssn must have a value");
        }

        if (query.Ssn.Length != 10)
        {
            throw new ValidationException("Ssn must be 10 digits");
        }
    }
}
