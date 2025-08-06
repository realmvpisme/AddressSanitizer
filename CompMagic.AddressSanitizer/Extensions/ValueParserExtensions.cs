using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Extensions.BidirectionalEnumerator;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Resources.StreetSuffixTranslations;
using System.Collections.Immutable;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace CompMagic.AddressSanitizer.Extensions;

public static class ValueParserExtensions
{
    public static bool HasRegexMatch(this ParseableAddressComponent? currentSourceComponent, Regex matchExpression)
    {
        if (currentSourceComponent == null) return false;
        return matchExpression.IsMatch(currentSourceComponent.Value);
    }

    public static bool IsEnum<TEnum>(this ParseableAddressComponent currentSourceComponent)
        where TEnum : struct, Enum =>
        IsEnum<TEnum>(currentSourceComponent, false);
  

    public static bool IsEnum<TEnum>(this ParseableAddressComponent currentSourceComponent, bool ignoreNumbers)
        where TEnum : struct, Enum
    {
        var parseIntSuccess = int.TryParse(currentSourceComponent.Value, out int parsedValue);

        if (parseIntSuccess && ignoreNumbers) return false;

        return EnumExtensions.TryParseValueThenDisplayName(currentSourceComponent.Value, true, out TEnum _);
    }


    public static bool IsFirstSubComponentIndexGreaterThanMedian(
        this ParseableAddressComponent? currentSourceComponent, ImmutableList<ParseableAddressComponent> allSourceComponents)
    {
        if (currentSourceComponent == null) return false;
        var medianSubComponentIndex = allSourceComponents
            .SelectMany(x => x.SubComponents)
            .Select(x => x.CharacterIndex)
            .ToList()
            .Median();

        return currentSourceComponent.SubComponents.OrderBy(x => x.CharacterIndex).First().CharacterIndex >
               medianSubComponentIndex;
    }

    public static bool HasSourcePropertyName<TKey>(this ParseableAddressComponent? currentSourceComponent,
        Expression<Func<ISanitizableAddress, TKey>> sourcePropertyExpression)
    {
        if (currentSourceComponent == null) return false;
        return currentSourceComponent.PropertyName.Equals(sourcePropertyExpression.GetMemberName());
    }

    public static bool HasIntegerMatch(this ParseableAddressComponent? currentSourceComponent, int numberOfDigits)
    {
        if (currentSourceComponent == null) return false;
        return TryParseInteger(currentSourceComponent, numberOfDigits, out var _);
    }

    public static int? ParseNullableInteger(this ParseableAddressComponent currentSourceComponent) =>
        TryParseInteger(currentSourceComponent, null, out int parsedInteger) ? parsedInteger : null;

    public static int ParseInteger(this ParseableAddressComponent currentSourceComponent)
    {
        return TryParseInteger(currentSourceComponent, null, out var parsedInteger)
            ? parsedInteger
            : throw new AddressSanitizerException(
                $"Failed to parse integer value for source component at index {currentSourceComponent.Index}.");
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


    public static bool TryParseEnum<TEnum>(this ParseableAddressComponent currentSourceComponent, out TEnum parsedValue)
        where TEnum : struct, Enum
    {
        var parseSuccess =
            EnumExtensions.TryParseValueThenDisplayName(currentSourceComponent.Value, true, out TEnum parsedEnumValue);
        parsedValue = parsedEnumValue;
        return parseSuccess;
    }

    public static TEnum ParseEnum<TEnum>(this ParseableAddressComponent currentSourceComponent)
        where TEnum : struct, Enum
    {
        return TryParseEnum(currentSourceComponent, out TEnum parsedValue)
            ? parsedValue
            : throw new AddressSanitizerException(
                $"Failed to parse value of type {typeof(TEnum).Name} from source component at index {currentSourceComponent.Index}.");
    }


    public static bool IsStreetSuffix(
        this ParseableAddressComponent? currentSourceComponent)
    {
        if (currentSourceComponent == null) return false;
        return TryParseStreetSuffix(currentSourceComponent, out var _);
    }

    public static string ParseStreetSuffix(this ParseableAddressComponent currentSourceComponent)
    {
        return TryParseStreetSuffix(currentSourceComponent, out var parsedValue)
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
    [Obsolete($"{nameof(IsNextComponentValueMarker)} is obsolete and will be removed in a future release. Use 'component.NextComponent.IsValueMarker()' instead.")]
    public static bool IsNextComponentValueMarker(this ParseableAddressComponent currentSourceComponent, IEnumerable<ParseableAddressComponent> allSourceComponents, List<string> valueMarkers)
    {
        var enumerator = allSourceComponents.GetBidirectionalEnumerator();

        _ = enumerator.FindNext(x => x.Value, currentSourceComponent.Value);
        if (!enumerator.MoveNext())
        {
            return false;
        }

        foreach (var marker in valueMarkers)
        {
            if (enumerator.Current.Value.Equals(marker)) return true;
        }

        return false;
    }

    [Obsolete($"{nameof(IsPreviousComponentValueMarker)} is obsolete and will be removed in a future release. Use 'component.PreviousComponent.IsValueMarker()' instead.")]
    public static bool IsPreviousComponentValueMarker(this ParseableAddressComponent currentSourceComponent,
        IEnumerable<ParseableAddressComponent> allSourceComponents, List<string> valueMarkers)
    {
        var enumerator = allSourceComponents.GetBidirectionalEnumerator();

        _ = enumerator.FindNext(x => x.Value, currentSourceComponent.Value);
        if (!enumerator.MovePrevious())
        {
            return false;
        }

        foreach (var marker in valueMarkers)
        {
            if (enumerator.Current.Value.Equals(marker)) return true;
        }

        return false;
    }

    public static bool IsStreetDirection(this ParseableAddressComponent? currentSourceComponent) => 
        DirectionExtensions.TryParseStreetDirection(currentSourceComponent?.Value, out Direction _);

    public static Direction? ParseDirection(this ParseableAddressComponent? currentSourceComponent) =>
        DirectionExtensions.TryParseStreetDirection(currentSourceComponent?.Value, out Direction parsedDirection)
            ? parsedDirection
            : null;

    public static Direction? ParseDirection(this IEnumerable<ParseableAddressComponent> sourceComponents)
    {
        var combinedComponentValue = string.Join(" ", sourceComponents.Select(x => x.Value));
        return DirectionExtensions.TryParseStreetDirection(combinedComponentValue, out Direction parsedDirection) ? parsedDirection : null;
    }


    public static bool IsMultiPartStreetDirection(this ParseableAddressComponent? currentSourceComponent,
        ImmutableList<ParseableAddressComponent> allSourceComponents)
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

    public static bool IsMultiComponentEnum<TEnum>(this ParseableAddressComponent? currentSourceAddressComponent,
        ImmutableList<ParseableAddressComponent> allSourceComponents)
        where TEnum : struct, Enum
    {
        if (currentSourceAddressComponent == null) return false;

        foreach (var enumValue in Enum.GetValues<TEnum>())
        {
            var splitDisplayName = enumValue.GetDisplayName().ToUpper().Split(" ");
            if (splitDisplayName.Length <= 1)
            {
                continue;
            }

            var hasSequentialValues =
                currentSourceAddressComponent.HasSequentialValues(x => x.Value, allSourceComponents, splitDisplayName);
            if (hasSequentialValues)
            {
                return true;
            }
        }

        return false;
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

    public static TEnum ParseMultiComponentEnum<TEnum>(this ParseableAddressComponent currentSourceComponent, IEnumerable<ParseableAddressComponent> allSourceComponents)
        where TEnum : struct, Enum
    {
        return TryParseMultiComponentEnum(allSourceComponents, out TEnum parsedValue)
            ? parsedValue
            : throw new AddressSanitizerException(
                $"Failed to parse value of type {typeof(TEnum).Name} from source components.");
    }

    public static bool TryParseMultiComponentEnum<TEnum>(this IEnumerable<ParseableAddressComponent> allSourceComponents,
        out TEnum parsedValue)
        where TEnum : struct, Enum
    {
        foreach (var enumValue in Enum.GetValues<TEnum>())
        {
            var splitDisplayName = enumValue.GetDisplayName().ToUpper().Split(" ");
            var valueMatches = allSourceComponents.GetSequentialValueMatches(x => x.Value, splitDisplayName.ToList());
            if (valueMatches.Any())
            {
                parsedValue = enumValue;
                return true;
            }
        }
        parsedValue = default;
        return false;
    }

    public static string ParseSequentialRegexMatch(this IEnumerable<ParseableAddressComponent> sourceComponents,
        List<Regex> regularExpressions) =>
        TryParseSequentialRegexMatch(sourceComponents, regularExpressions, out string parsedValue)
            ? parsedValue
            : throw new AddressSanitizerException($"Failed to parse sequential regex match.");

    public static bool TryParseSequentialRegexMatch(this IEnumerable<ParseableAddressComponent> sourceComponents,
        List<Regex> regularExpressions, out ImmutableList<ParseableAddressComponent> selectedSourceComponents)
    {
        var regexMatches = sourceComponents.GetSequentialRegexMatches(x => x.Value, regularExpressions);

        if (regexMatches.Count == 0)
        {
            selectedSourceComponents = [];
            return false;
        }

        selectedSourceComponents = regexMatches.First().Value.Select(x => x.Item).ToImmutableList();
        return true;
    }

    public static bool TryParseSequentialRegexMatch(this IEnumerable<ParseableAddressComponent> sourceComponents,
        List<Regex> regularExpressions, out string parsedString)
    {
        var regexMatches = sourceComponents.GetSequentialRegexMatches(x => x.Value, regularExpressions);

        if (!regexMatches.Any())
        {
            parsedString = string.Empty;
            return false;
        }

        var foundValues = regexMatches.First().Value.Select(x => x.Item.Value);
        var parsedStringValue = string.Join(" ", foundValues);
        parsedString = parsedStringValue.Trim();
        return true;
    }

}