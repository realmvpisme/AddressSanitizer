using System.Collections.Immutable;
using CompMagic.AddressSanitizer.Components;

namespace CompMagic.AddressSanitizer.Models;

public class TargetMatchResult 
{
    public TargetMatchResult(ImmutableList<ParseableAddressComponent> matchingSourceComponents, int? matchingScenarioNumber)
    {
        MatchingSourceComponents = matchingSourceComponents;
        MatchingScenarioNumber = matchingScenarioNumber;
    }
    public int? MatchingScenarioNumber { get; set; }
    public ImmutableList<ParseableAddressComponent> MatchingSourceComponents { get; init; }

}