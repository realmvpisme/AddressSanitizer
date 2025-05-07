using CompMagic.AddressSanitizer.Enums;

namespace CompMagic.AddressSanitizer.Interfaces;

public interface ISanitizedAddress
{
    string HouseNumber { get; }
    StreetDirection? StreetDirectionPrefix { get; }
    string Street { get; } 
    StreetDirection? StreetDirectionSuffix { get; }
    string? StreetSuffix { get; }
    string? Unit { get; }
    string? Building { get; }
    int? Floor { get; }
    string City { get; }
    State StateCode { get; }
    string State { get; }
    int ZipCode { get; }
    Country CountryCode { get; }
    string Country { get; }
    string Formatted { get; }

    string ToApiQueryString();

    string[] ToStringArray();
}