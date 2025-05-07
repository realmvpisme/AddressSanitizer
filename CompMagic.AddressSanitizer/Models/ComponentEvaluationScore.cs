using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Enums;

namespace CompMagic.AddressSanitizer.Models;

internal class ComponentEvaluationScore
{
    public ParseableAddressComponent SourceComponent { get; set; }
    
    public TargetEvaluationScore TargetConfidenceScore { get; set; }
}