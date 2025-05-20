using CompMagic.AddressSanitizer.Enums;

namespace CompMagic.AddressSanitizer.Attributes;

public class CompassDirectionAttribute : Attribute
{
    public required DirectionType Type { get; set; }
    public required string Name { get; set; }
}