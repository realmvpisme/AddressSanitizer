namespace CompMagic.AddressSanitizer.Models;

public class SanitizerResult
{
    public SanitizerResult(bool success, string? errorMessage, Dictionary<string, TargetMatchResult>? targetValueMatchResults)
    {
        Success = success;
        ErrorMessage = errorMessage;
        TargetValueMatchResults = targetValueMatchResults ?? new Dictionary<string, TargetMatchResult>();
    }
    public bool Success { get; }
    public string? ErrorMessage { get; }
    public Dictionary<string, TargetMatchResult> TargetValueMatchResults { get; }
}