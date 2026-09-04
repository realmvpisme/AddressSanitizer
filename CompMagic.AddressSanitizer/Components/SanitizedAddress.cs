using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Locations;
using System.Text;
using Country = CompMagic.AddressSanitizer.Locations.Country;

namespace CompMagic.AddressSanitizer.Components;

public class SanitizedAddress : ISanitizedAddress
{
    public string HouseNumber { get; set; }
    public Direction? StreetDirectionPrefix { get; set; }
    public string Street { get; set; }
    public Direction? StreetDirectionSuffix { get; set; }
    public string? StreetSuffix { get; set; }
    public string? Unit { get; set; }
    public string? Building { get; set; }
    public int? Floor { get; set; }
    public string City { get; set; }
    public StateOrProvince StateOrProvince { get; set; }

    public string PostalCode { get; set; }
    public Country Country { get; set; }

    public string Formatted { get; set; }
    public virtual string ToApiQueryString()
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

    public virtual string[] ToStringArray()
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

        var properties = GetType().GetProperties();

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