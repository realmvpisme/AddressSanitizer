namespace CompMagic.AddressSanitizer.Exceptions;

public class AddressSanitizerException : Exception
{
    public AddressSanitizerException(string? message) : base(message)
    {
    }

    public AddressSanitizerException(string? message, Exception innerException) : base(message, innerException)
    {
    }
}