namespace KycAggregationService.Application.Validation;

public class GetKycCustomerDataQueryValidator
{
    public static void ValidateQuery(GetKycCustomerDataQuery query)
    {
        if (string.IsNullOrWhiteSpace(query.Ssn))
        {
            throw new Exceptions.CustomValidationException("Ssn must have a value");
        }

        if (query.Ssn.Length != 12)
        {
            throw new Exceptions.CustomValidationException("Ssn must be 12 digits");
        }
    }
}
