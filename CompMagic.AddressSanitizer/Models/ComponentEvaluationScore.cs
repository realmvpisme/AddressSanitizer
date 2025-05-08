using CompMagic.AddressSanitizer.Components;

namespace CompMagic.AddressSanitizer.Models;

internal class ComponentEvaluationScore
{
    public ParseableAddressComponent SourceComponent { get; set; }
    public TargetEvaluationScore TargetConfidenceScore { get; set; }
}