namespace OfferTrackService.Api.Application.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

public class ApplicationValidationException : Exception
{
    public ApplicationValidationException(string message) : base(message)
    {
    }
} 