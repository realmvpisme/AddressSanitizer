using CompMagic.AddressSanitizer.Enums;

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
    State StateCode { get; set; }
    string State { get; set; }

    string PostalCode { get; set; }
    Country CountryCode { get; set; }
    string Country { get; set; }
    string Formatted { get; set; }
   

    string ToApiQueryString();

    string[] ToStringArray();
}