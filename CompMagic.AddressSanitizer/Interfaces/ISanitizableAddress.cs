namespace CompMagic.AddressSanitizer.Interfaces;

public interface ISanitizableAddress
{
    string? HouseNumber { get; set; }   
    string? StreetDirectionPrefix { get; set; }
    string Street { get; set; }
    string? StreetDirectionSuffix { get; set; }
    string? Unit { get; set; }
    string? Building { get; set; }
    string? Floor { get; set; }
    string City { get; set; }
    string StateOrProvince { get; set; }
    string PostalCode { get; set; }
    string Country { get; set; }
}