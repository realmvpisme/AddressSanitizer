using System.Collections.Immutable;
using CompMagic.AddressSanitizer.Components;

namespace CompMagic.AddressSanitizer.Models;

public class TargetMatchResult 
{
    public TargetMatchResult(List<ParseableAddressComponent> matchingSourceComponents, int? matchingScenarioNumber, string? matchingScenarioExpression)
    {
        MatchingSourceComponents = matchingSourceComponents;
        MatchingScenarioNumber = matchingScenarioNumber;
        MatchingScenarioExpression = matchingScenarioExpression;
    }
    public int? MatchingScenarioNumber { get; set; }
    public List<ParseableAddressComponent> MatchingSourceComponents { get; init; }

    public string? MatchingScenarioExpression { get; init; }

}