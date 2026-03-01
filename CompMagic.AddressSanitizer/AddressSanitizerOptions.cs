using CompMagic.AddressSanitizer.Interfaces;
using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Locations;

namespace CompMagic.AddressSanitizer;

public sealed class AddressSanitizerOptions
{

    /// <summary>
    /// A string within an address component that identifies a value within the same or an adjacent component. Example: "Building", "FLR", "APT", etc.
    /// </summary>
    public Dictionary<string, List<string>> TargetValueMarkers { get; } = new();

    /// <summary>
    /// A regular expression that determines which characters within the properties of an <code>ISanitizableAddress</code> are valid and may be parsed as address components.
    /// </summary>
    public Regex? ValidCharacterExpression { get; set; }

    public List<ITargetMatchScenario> TargetMatchScenarios { get; } = [];
}