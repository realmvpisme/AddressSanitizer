using CompMagic.AddressSanitizer.Enums;

namespace CompMagic.AddressSanitizer.Interfaces;

public interface ISanitizedAddress
{
    string HouseNumber { get; set; }
    StreetDirection? StreetDirectionPrefix { get; set; }
    string StreetName { get; set; }
    StreetDirection? StreetDirectionSuffix { get; set; }
    string? StreetSuffix { get; set; }
    string? Unit { get; set; }
    string? Building { get; set; }
    int? Floor { get; set; }
    string City { get; set; }
    State State { get; set; }
    int ZipCode { get; set; }
    Country Country { get; set; }
}