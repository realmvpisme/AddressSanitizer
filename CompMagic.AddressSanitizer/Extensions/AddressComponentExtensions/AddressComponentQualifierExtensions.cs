using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Locations;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Enums;
using AddressComponentParserExtensions = CompMagic.AddressSanitizer.Extensions.AddressComponentExtensions.AddressComponentParserExtensions;

namespace CompMagic.AddressSanitizer.Extensions.AddressComponentExtensions;

/*These methods are extension methods instead of being native the ParseableAddressComponent class because they need to be executable from the "NextComponent" and "PreviousComponent" properties and with the possibility that those properties could be null.
 It's not really necessary. Just convenient as it saves the user of having to do a null check to avoid a NullReferenceException*/
public static class AddressComponentQualifierExtensions
{
    public static bool HasSourceProperty<TKey>(this ParseableAddressComponent? currentSourceComponent,
        Expression<Func<ISanitizableAddress, TKey>> sourcePropertyExpression)
    {
        if (currentSourceComponent == null) return false;
        return currentSourceComponent.PropertyName.Equals(sourcePropertyExpression.GetMemberName());
    }

    public static bool IsCountry(this ParseableAddressComponent? currentSourceComponent) => isLocation<Country>(currentSourceComponent);


    private static bool isLocation<TLocation>(this ParseableAddressComponent? currentSourceComponent)
        where TLocation : ISO31662Location
    {
        if (currentSourceComponent == null)
        {
            return false;
        }

        return ISO31662Location.TryParseFromCode<TLocation>(currentSourceComponent.Value, true, out _) ||
            ISO31662Location.TryParseFromName<TLocation>(currentSourceComponent.Value, true, out _);

    }

    public static bool IsStateOrProvince<T>(this ParseableAddressComponent? currentSourceComponent) where T : StateOrProvince=> isLocation<T>(currentSourceComponent);

    public static bool IsMultiPartCountry(this ParseableAddressComponent? currentSourceComponent) => isSplitComponentLocation<Country>(currentSourceComponent);

    public static bool IsMultiPartStateOrProvince<T>(this ParseableAddressComponent? currentSourceComponent) where T : StateOrProvince => isSplitComponentLocation<T>(currentSourceComponent);

    public static bool ValueEquals(this ParseableAddressComponent? addressComponent, string? matchValue)
    {

        if (addressComponent == null)
        {
            return false;
        }

        return addressComponent?.Value.Equals(matchValue) ?? false;
    }

    public static bool HasRegexMatch(this ParseableAddressComponent? currentSourceComponent, Regex matchExpression)
    {
        if (currentSourceComponent == null) return false;
        return matchExpression.IsMatch(currentSourceComponent.Value);
    }

    private static bool isSplitComponentLocation<TLocation>(this ParseableAddressComponent? currentSourceComponent)
        where TLocation : ISO31662Location
    {
        if (currentSourceComponent == null)
        {
            return false;
        }
        var relatedComponents = currentSourceComponent.GetAllRelatedComponents().ToList();

        foreach (var location in ISO31662Location.GetAll<TLocation>())
        {
            var splitName = location.Name.ToUpper().Split(" ");
            if (splitName.Length <= 1)
            {
                continue;
            }

            var hasSequentialValues = currentSourceComponent.HasSequentialValues(x => x.Value, relatedComponents, splitName);

            if (hasSequentialValues)
            {
                return true;
            }
        }

        return false;
    }

    public static bool HasIntegerMatch(this ParseableAddressComponent? currentSourceComponent, int numberOfDigits)
    {
        if (currentSourceComponent == null) return false;
        return AddressComponentParserExtensions.TryParseInteger(currentSourceComponent, numberOfDigits, out var _);
    }

    public static int? ParseNullableInteger(this ParseableAddressComponent currentSourceComponent) =>
        AddressComponentParserExtensions.TryParseInteger(currentSourceComponent, null, out int parsedInteger) ? parsedInteger : null;

    public static bool IsStreetSuffix(
        this ParseableAddressComponent? currentSourceComponent)
    {
        if (currentSourceComponent == null) return false;
        return AddressComponentParserExtensions.TryParseStreetSuffix(currentSourceComponent, out var _);
    }

    public static bool IsValueMarker(this ParseableAddressComponent? currentSourceComponent,
        List<string> valueMarkers)
    {
        if (currentSourceComponent == null)
            return false;

        foreach (var marker in valueMarkers)
        {
            if (currentSourceComponent.Value.Equals(marker)) return true;
        }

        return false;
    }

    public static bool IsStreetDirection(this ParseableAddressComponent? currentSourceComponent) => 
        DirectionExtensions.TryParseStreetDirection(currentSourceComponent?.Value, out Direction _);

    public static bool IsMultiPartStreetDirection(this ParseableAddressComponent? currentSourceComponent,
        List<ParseableAddressComponent> allSourceComponents)
    {
        if (currentSourceComponent == null) return false;

        return currentSourceComponent.HasSequentialValues(x => x.Value, allSourceComponents,
                   Direction.NE.GetFullName().Split(" ").ToList())
               || currentSourceComponent.HasSequentialValues(x => x.Value, allSourceComponents,
                   Direction.SE.GetFullName().Split(" ").ToList())
               || currentSourceComponent.HasSequentialValues(x => x.Value, allSourceComponents,
                   Direction.SW.GetFullName().Split(" ").ToList())
               || currentSourceComponent.HasSequentialValues(x => x.Value, allSourceComponents,
                   Direction.NW.GetFullName().Split(" ").ToList());
    }

    public static bool IsAtSourcePropertyEnd(
        this ParseableAddressComponent? currentSourceComponent,
        ICollection<ParseableAddressComponent> allSourceComponents,
        Expression<Func<ISanitizableAddress, string>> sourcePropertyExpression)
    {
        if (currentSourceComponent == null) return false;
        var sourcePropertyComponents =
            allSourceComponents.Where(x => x.PropertyName.Equals(sourcePropertyExpression.GetMemberName())).ToList();
        if (sourcePropertyComponents.Count == 0) return false;

        var lastComponent = sourcePropertyComponents.OrderBy(x => x.Index)
            .Last();

        return currentSourceComponent.Equals(lastComponent);
    }

    public static bool HasComponentIndex(this ParseableAddressComponent? currentSourceComponent, int index) =>
        currentSourceComponent?.Index == index;

    public static bool IsValueInSourceProperty<TKey>(this ParseableAddressComponent? currentSourceComponent,
        Expression<Func<ISanitizableAddress, TKey>> sourcePropertyExpression,
        IEnumerable<ParseableAddressComponent> allSourceComponents)
    {
        if (currentSourceComponent == null) return false;

        var selectedSourceComponents = allSourceComponents
            .Where(x => x.PropertyName.Equals(sourcePropertyExpression.GetMemberName())).ToList();

        if (selectedSourceComponents.Count == 0)
        {
            return false;
        }

        foreach (var sourceComponent in selectedSourceComponents)
        {
            if (sourceComponent.Value.Equals(currentSourceComponent.Value))
            {
                return true;
            }
        }

        return false;
    }
}