using CompMagic.AddressSanitizer.Interfaces;

namespace CompMagic.AddressSanitizer.Components;

public class SanitizableAddress : ISanitizableAddress
{
    public string? HouseNumber { get; set; }
    public string? StreetDirectionPrefix { get; set; }
    public required string Street { get; set; }
    public string? StreetDirectionSuffix { get; set; }
    public string? Unit { get; set; }
    public string? Building { get; set; }
    public string? Floor { get; set; }
    public required string City { get; set; }
    public required string StateOrProvince { get; set; }
    public required string PostalCode { get; set; }
    public required string Country { get; set; }
}