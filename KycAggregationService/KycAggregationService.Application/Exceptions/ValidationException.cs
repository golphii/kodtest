namespace KycAggregationService.Application.Exceptions;

public sealed class ValidationException : Exception
{
    public string Title => nameof(ValidationException);
    
    public ValidationException(string message) : base(message)
    {
        
    }
}

