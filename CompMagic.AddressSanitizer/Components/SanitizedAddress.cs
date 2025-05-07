using System.Text;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Interfaces;

namespace CompMagic.AddressSanitizer.Components;

public class SanitizedAddress : ISanitizedAddress
{
    public required string HouseNumber { get; set; }
    public StreetDirection? StreetDirectionPrefix { get; set; }
    public required string Street { get; set; }
    public StreetDirection? StreetDirectionSuffix { get; set; }
    public string? StreetSuffix { get; set; }
    public string? Unit { get; set; }
    public string? Building { get; set; }
    public int? Floor { get; set; }
    public required string City { get; set; }
    public State StateCode { get; set; }
    public required string State { get; set; }
    public int ZipCode { get; set; }
    public Country CountryCode { get; set; }
    public required string Country { get; set; }
    public required string Formatted { get; set; }
    public string ToApiQueryString()
    {
        var stringArray = ToStringArray();
        var stringBuilder = new StringBuilder();

        foreach (var item in stringArray)
        {
            stringBuilder.Append(item);
            if (item != stringArray.Last())
            {
                stringBuilder.Append("+");
            }
        }
        return stringBuilder.ToString();
    }

    public string[] ToStringArray()
    {
        var commaStrippedString = Formatted.Replace(',', ' ');
        var stringArray = commaStrippedString.Split(' ').Where(x => !string.IsNullOrEmpty(x)).ToArray();
        return stringArray;
    }
    
    public override bool Equals(object? srcObj)
    {
        if (srcObj == null)
        {
            return false;
        }

        var properties = typeof(ISanitizedAddress).GetProperties();

        foreach (var property in properties)
        {
            var sourceValue = property.GetValue(srcObj);
            var targetValue = property.GetValue(this);

            if (sourceValue == null && targetValue != null)
            {
                return false;
            }

            if (sourceValue != null && targetValue == null)
            {
                return false;
            }

            if (sourceValue != null && !sourceValue.Equals(targetValue))
            {
                return false;
            }
        }

        return true;
    }
}