using System.Collections.Immutable;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Extensions.BidirectionalEnumerator;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Resources.StreetSuffixTranslations;

namespace CompMagic.AddressSanitizer.Extensions;

public static class ValueParserExtensions
{
    public static bool HasRegexMatch(this ParseableAddressComponent currentSourceComponent, Regex matchExpression)
    {
        return matchExpression.IsMatch(currentSourceComponent.Value);
    }

    public static bool IsEnum<TEnum>(this ParseableAddressComponent currentSourceComponent)
        where TEnum : struct, Enum
    {
        return EnumExtensions.TryParseValueThenDisplayName(currentSourceComponent.Value, true, out TEnum _);
    }


    public static bool IsFirstSubComponentIndexGreaterThanMedian(
        this ParseableAddressComponent currentSourceComponent, ImmutableList<ParseableAddressComponent> allSourceComponents)
    {
        var medianSubComponentIndex = allSourceComponents
            .SelectMany(x => x.SubComponents)
            .Select(x => x.CharacterIndex)
            .ToList()
            .Median();

        return currentSourceComponent.SubComponents.OrderBy(x => x.CharacterIndex).First().CharacterIndex >
               medianSubComponentIndex;
    }

    public static ImmutableList<ParseableAddressComponent> HasSequentialRegexMatch(
        this IEnumerable<ParseableAddressComponent> sourceComponents,
        List<Regex> regularExpressions)
    {
        return TryParseSequentialRegexMatch(sourceComponents, regularExpressions,
            out ImmutableList<ParseableAddressComponent> selectedSourceComponents)
            ? selectedSourceComponents
            : [];
    }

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

    public static string ParseSequentialRegexMatch(this IEnumerable<ParseableAddressComponent> sourceComponents,
        List<Regex> regularExpressions)
    {
        return TryParseSequentialRegexMatch(sourceComponents, regularExpressions, out string parsedValue)
            ? parsedValue
            : throw new AddressSanitizerException("Failed to parse sequential regex match.");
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

    public static ImmutableList<ParseableAddressComponent> HasSourcePropertyName<TKey>(
        this IEnumerable<ParseableAddressComponent> sourceComponents,
        Expression<Func<ISanitizableAddress, TKey>> sourcePropertyExpression) =>
        sourceComponents.Where(c => c.HasSourcePropertyName(sourcePropertyExpression))
            .ToImmutableList();

    public static bool HasSourcePropertyName<TKey>(this ParseableAddressComponent currentSourceComponent,
        Expression<Func<ISanitizableAddress, TKey>> sourcePropertyExpression)
    {
        return currentSourceComponent.PropertyName.Equals(sourcePropertyExpression.GetMemberName());
    }

    public static bool HasIntegerMatch(this ParseableAddressComponent currentSourceComponent, int numberOfDigits)
    {
        return TryParseInteger(currentSourceComponent, numberOfDigits, out var _);
    }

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

    public static ImmutableList<ParseableAddressComponent> HasMultipartEnum<TEnum>(
        this IEnumerable<ParseableAddressComponent> allSourceComponents)
        where TEnum : struct, Enum
    {
        return TryParseMultipartEnum(allSourceComponents, out TEnum _,
            out ImmutableList<ParseableAddressComponent> selectedSourceComponents)
            ? selectedSourceComponents
            : [];
    }

    public static bool TryParseMultipartEnum<TEnum>(this IEnumerable<ParseableAddressComponent> sourceComponents,
        out TEnum parsedEnum,
        out ImmutableList<ParseableAddressComponent> selectedSourceComponents)
        where TEnum : struct, Enum
    {
        foreach (var enumValue in Enum.GetValues<TEnum>())
        {
            var splitDisplayName = enumValue.GetDisplayName().Split(" ");
            var valueMatches = sourceComponents.GetSequentialValueMatches(x => x.Value, splitDisplayName.ToList());
            if (valueMatches.Any())
            {
                selectedSourceComponents = valueMatches.First().Value.Select(x => x.Item).ToImmutableList();
                parsedEnum = enumValue;
                return true;
            }
        }

        selectedSourceComponents = [];
        parsedEnum = default;
        return false;
    }

    public static TEnum ParseMultiPartEnum<TEnum>(this IEnumerable<ParseableAddressComponent> sourceComponents)
        where TEnum : struct, Enum
    {
        return TryParseMultipartEnum(sourceComponents, out TEnum parsedValue, out List<ParseableAddressComponent> _)
            ? parsedValue
            : throw new AddressSanitizerException(
                $"Failed to parse value of type {typeof(TEnum).Name} from all source components.");
    }

    public static bool TryParseMultipartEnum<TEnum>(this IEnumerable<ParseableAddressComponent> allSourceComponents,
        out TEnum parsedValue, out List<ParseableAddressComponent> relevantSourceComponents)
        where TEnum : struct, Enum
    {
        foreach (var enumValue in Enum.GetValues<TEnum>())
        {
            var splitDisplayName = enumValue.GetDisplayName().Split(" ");
            var valueMatches = allSourceComponents.GetSequentialValueMatches(x => x.Value, splitDisplayName.ToList());
            if (valueMatches.Any())
            {
                relevantSourceComponents = valueMatches.First().Value.Select(x => x.Item).ToList();
                parsedValue = enumValue;
                return true;
            }
        }

        relevantSourceComponents = [];
        parsedValue = default;
        return false;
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
        this ParseableAddressComponent currentSourceComponent)
    {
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

    public static StreetDirection ParseMultiPartStreetDirection(
        this ICollection<ParseableAddressComponent> sourceComponents)
    {
        return TryParseMultiPartStreetDirection(sourceComponents, out var parsedStreetDirection,
            out var selectedSourceComponents)
            ? parsedStreetDirection
            : throw new AddressSanitizerException("Failed to parse multi-part street direction.");
    }

    public static ImmutableList<ParseableAddressComponent> IsMultiPartStreetDirection(
        this ICollection<ParseableAddressComponent> sourceComponents)
    {
        return TryParseMultiPartStreetDirection(sourceComponents, out var _,
            out var selectedSourceComponents)
            ? selectedSourceComponents
            : [];
    }

    public static string ToCombinedValueString(this IEnumerable<ParseableAddressComponent> sourceComponents)
    {
        var combinedString = string.Join(" ", sourceComponents.Select(x => x.Value));
        return combinedString;
    }

    public static bool NextSourceComponentIsAnyValueMarker(this ParseableAddressComponent currentSourceComponent, IEnumerable<ParseableAddressComponent> allSourceComponents, List<string> valueMarkers)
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

    public static bool PreviousSourceComponentIsAnyValueMarker(this ParseableAddressComponent currentSourceComponent,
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

    public static bool TryParseMultiPartStreetDirection(this ICollection<ParseableAddressComponent> sourceComponents,
        out StreetDirection parsedStreetDirection,
        out ImmutableList<ParseableAddressComponent> selectedSourceComponents)
    {
        //Extracting directions from a street address string is tricky business. :(

        /*Order of operations is important here. We're looking for the split string directions first because if we search for "SOUTH" in an address string that contains "SOUTH WEST", it will match "SOUTH"
         even though that is not the full street direction.*/

        var potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
            ["NORTH", "EAST"], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                ["NORTH", "WEST"], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                ["SOUTH", "EAST"], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                ["SOUTH", "WEST"], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.N.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.N.GetDisplayName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.NE.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.NE.GetDisplayName()], x => x.Index);


        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.E.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.E.GetDisplayName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.SE.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.SE.GetDisplayName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.S.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.S.GetDisplayName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.SW.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.SW.GetDisplayName()], x => x.Index);


        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.W.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.W.GetDisplayName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.NW.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = sourceComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.NW.GetDisplayName()], x => x.Index);


        if (potentialStreetDirection.Count == 0)
        {
            parsedStreetDirection = default;
            selectedSourceComponents = [];
            return false;
        }

        var streetDirection = potentialStreetDirection.FirstOrDefault();

        var directionString = string.Join(" ", streetDirection.Value.Select(x => x.Item.Value));

        var streetDirectionParseSuccess =
            StreetDirectionExtensions.TryParseStreetDirection(directionString, out var parsedDirection);

        if (!streetDirectionParseSuccess)
        {
            parsedStreetDirection = default;
            selectedSourceComponents = [];
            return false;
        }

        parsedStreetDirection = parsedDirection;
        selectedSourceComponents = streetDirection.Value.Select(x => x.Item).ToImmutableList();
        return true;
    }

    public static bool IsAtSourcePropertyEnd(
        this ParseableAddressComponent currentSourceComponent,
        ICollection<ParseableAddressComponent> allSourceComponents,
        Expression<Func<ISanitizableAddress, string>> sourcePropertyExpression)
    {
        var sourcePropertyComponents =
            allSourceComponents.Where(x => x.PropertyName.Equals(sourcePropertyExpression.GetMemberName())).ToList();
        if (sourcePropertyComponents.Count == 0) return false;

        var lastComponent = sourcePropertyComponents.OrderBy(x => x.Index)
            .Last();

        return currentSourceComponent.Equals(lastComponent);
    }
}