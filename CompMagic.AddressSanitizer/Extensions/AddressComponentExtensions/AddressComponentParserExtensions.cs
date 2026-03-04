using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Locations;
using CompMagic.AddressSanitizer.Resources.StreetSuffixTranslations;

namespace CompMagic.AddressSanitizer.Extensions.AddressComponentExtensions;

/*These methods are extension methods instead of being native the ParseableAddressComponent class because they need to be executable from the "NextComponent" and "PreviousComponent" properties and with the possibility that those properties could be null.
 It's not really necessary. Just convenient as it saves the user of having to do a null check to avoid a NullReferenceException*/
public static class AddressComponentParserExtensions
{
    public static TLocation ParseLocation<TLocation>(this ParseableAddressComponent currentComponent)
        where TLocation : ISO31662Location
    {
        var parseSuccess = ISO31662Location.TryParseFromCode(currentComponent.Value, true, out TLocation? parsedCodeValue);

        if (parseSuccess) return parsedCodeValue!;

        parseSuccess = ISO31662Location.TryParseFromName(currentComponent.Value, true, out TLocation? parsedNameValue);
        if (parseSuccess) return parsedNameValue!;

        throw new AddressSanitizerException($"Failed to parse value of type {typeof(TLocation).Name} from source component at index {currentComponent.Index}.");
    }

    public static TLocation ParseMultiPartLocation<TLocation>(this ParseableAddressComponent currentComponent)
        where TLocation : ISO31662Location => TryParseMultiPartLocation(currentComponent, out TLocation parsedValue) ? parsedValue : throw new AddressSanitizerException(
        $"Failed to parse value of type {typeof(TLocation).Name} from source components.");

    public static bool TryParseMultiPartLocation<TLocation>(this ParseableAddressComponent currentComponent, out TLocation parsedValue)
    where TLocation : ISO31662Location
    {
        var relatedSourceComponents = currentComponent.GetAllRelatedComponents().ToList();

        foreach (var location in ISO31662Location.GetAll<TLocation>())
        {
            var splitName = location.Name.ToUpper().Split(" ");

            var valueMatches = relatedSourceComponents.GetSequentialValueMatches(x => x.Value, splitName.ToList());

            if (valueMatches.Any())
            {
                parsedValue = location;
                return true;
            }
        }

        parsedValue = default;
        return false;
    }

    public static bool TryParseInteger(this ParseableAddressComponent currentSourceComponent, int? numberOfDigits,
        out int parsedInteger)
    {
        var regex = numberOfDigits != null && numberOfDigits > 0
            ? new Regex($"[0-9]{{{numberOfDigits}}}")
            : new Regex("[0-9]+");

        var regexMatch = regex.Match(currentSourceComponent.Value);

        if (!regexMatch.Success)
        {
            parsedInteger = 0;
            return false;
        }

        var parseIntegerSuccess = int.TryParse(regexMatch.Value, out var parsedValue);
        parsedInteger = parsedValue;
        return parseIntegerSuccess;
    }

    public static string ParseStreetSuffix(this ParseableAddressComponent currentSourceComponent)
    {
        return currentSourceComponent.TryParseStreetSuffix(out var parsedValue)
            ? parsedValue!
            : throw new AddressSanitizerException(
                $"Failed to parse street suffix from component at index {currentSourceComponent.Index}.");
    }

    public static bool TryParseStreetSuffix(this ParseableAddressComponent currentSourceComponent,
        out string? parsedValue)
    {
        var streetTranslation = StreetSuffixTranslationResource.GetStreetTranslation(currentSourceComponent.Value);
        parsedValue = streetTranslation;
        return !string.IsNullOrEmpty(streetTranslation);
    }

    public static Direction? ParseDirection(this ParseableAddressComponent? currentSourceComponent) =>
        DirectionExtensions.TryParseStreetDirection(currentSourceComponent?.Value, out Direction parsedDirection)
            ? parsedDirection
            : null;

    public static Direction? ParseDirection(this IEnumerable<ParseableAddressComponent> sourceComponents)
    {
        var combinedComponentValue = string.Join(" ", sourceComponents.Select(x => x.Value));
        return DirectionExtensions.TryParseStreetDirection(combinedComponentValue, out Direction parsedDirection) ? parsedDirection : null;
    }
}