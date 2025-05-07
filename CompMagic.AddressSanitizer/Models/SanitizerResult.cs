namespace CompMagic.AddressSanitizer.Models;

public class SanitizerResult
{
    public SanitizerResult(bool success, string? errorMessage)
    {
        Success = success;
        ErrorMessage = errorMessage;
    }
    public bool Success { get; }
    public string? ErrorMessage { get; }
}