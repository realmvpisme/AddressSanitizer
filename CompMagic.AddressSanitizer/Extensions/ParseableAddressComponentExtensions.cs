using CompMagic.AddressSanitizer.Components;

namespace CompMagic.AddressSanitizer.Extensions;

internal static class ParseableAddressComponentExtensions
{
    public static int GetMedianSubcomponentIndex(this List<ParseableAddressComponent> components)
    {
        if (components.Count == 0)
        {
            return 0;
        }

        var subComponentIndexes = components.SelectMany(x => x.SubComponents).Select(y => y.CharacterIndex).ToList();

        return subComponentIndexes.Median();
    }
}