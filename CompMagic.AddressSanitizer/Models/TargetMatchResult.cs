using CompMagic.AddressSanitizer.Components;

namespace CompMagic.AddressSanitizer.Models;

public class TargetMatchResult 
{
    public TargetMatchResult(List<ParseableAddressComponent> matchingSourceComponents)
    {
        MatchingSourceComponents = matchingSourceComponents;
    }
    public List<ParseableAddressComponent> MatchingSourceComponents { get; init; }

}