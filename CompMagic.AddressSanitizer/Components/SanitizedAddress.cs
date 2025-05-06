using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Interfaces;

namespace CompMagic.AddressSanitizer.Components;

public class SanitizedAddress : ISanitizedAddress
{
    public required string HouseNumber { get; set; }
    public StreetDirection? StreetDirectionPrefix { get; set; }
    public required string StreetName { get; set; }
    public StreetDirection? StreetDirectionSuffix { get; set; }
    public string? StreetSuffix { get; set; }
    public string? Unit { get; set; }
    public string? Building { get; set; }
    public int? Floor { get; set; }
    public required string City { get; set; }
    public State State { get; set; }
    public int ZipCode { get; set; }
    public Country Country { get; set; }
}