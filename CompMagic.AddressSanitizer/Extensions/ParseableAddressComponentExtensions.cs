using CompMagic.AddressSanitizer.Components;

namespace CompMagic.AddressSanitizer.Extensions;

internal static class ParseableAddressComponentExtensions
{
    public static bool ValueEquals(this ParseableAddressComponent? addressComponent, string? matchValue)
    {

        if (addressComponent == null)
        {
            return false;
        }

        return addressComponent?.Value.Equals(matchValue) ?? false;
    }
}