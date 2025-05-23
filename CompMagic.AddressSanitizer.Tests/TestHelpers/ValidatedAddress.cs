using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Interfaces;

namespace CompMagic.AddressSanitizer.Tests.TestHelpers;

public class ValidatedAddress : SanitizedAddress, ISanitizedAddress
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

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