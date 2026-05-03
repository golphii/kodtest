namespace KycAggregationService.Application.Exceptions;

public sealed class CustomValidationException : Exception
{
    public string Title => nameof(CustomValidationException);
    
    public CustomValidationException(string message) : base(message)
    {
        
    }
}

