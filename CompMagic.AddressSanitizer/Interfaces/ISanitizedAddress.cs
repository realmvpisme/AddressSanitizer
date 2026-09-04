using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Locations;
using Country = CompMagic.AddressSanitizer.Locations.Country;

namespace CompMagic.AddressSanitizer.Interfaces;

public interface ISanitizedAddress
{
    string HouseNumber { get; set; }
    Direction? StreetDirectionPrefix { get; set; }
    string Street { get; set; } 
    Direction? StreetDirectionSuffix { get; set; }
    string? StreetSuffix { get; set; }
    string? Unit { get; set; }
    string? Building { get; set; }
    int? Floor { get; set; }
    string City { get; set; }
    StateOrProvince StateOrProvince { get; set; }
    string PostalCode { get; set; }
    Country Country { get; set; }
    string Formatted { get; set; }
   

    string ToApiQueryString();

    string[] ToStringArray();
}