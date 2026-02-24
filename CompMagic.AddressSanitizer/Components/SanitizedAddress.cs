using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Interfaces;
using System.Text;
using CompMagic.AddressSanitizer.Extensions;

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
    public State StateCode { get; set; }

    private string _state;
    public virtual string State
    {
        get => !string.IsNullOrEmpty(_state) ? _state : StateCode.GetDisplayName().ToUpper();
        set => _state = value;
    }

    public string PostalCode { get; set; }
    public Country CountryCode { get; set; }

    private string _country;
    public virtual string Country
    {
        get => !string.IsNullOrEmpty(_country) ? _country : CountryCode.GetDisplayName().ToUpper();
        set => _country = value;
    }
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