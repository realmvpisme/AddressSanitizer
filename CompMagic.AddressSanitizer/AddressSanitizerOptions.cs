using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Enums;

namespace CompMagic.AddressSanitizer;

public class AddressSanitizerOptions
{
    public Dictionary<AddressComponentType, List<string>> ValueMarkers { get; init; } = new();
    public Regex ValidCharacterExpression { get; set; } =  new("[0-9a-zA-Z\\s]|-|\\s+&|/");
}