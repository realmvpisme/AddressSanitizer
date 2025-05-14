using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using CompMagic.AddressSanitizer.Resources.StreetSuffixTranslations;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Enums;

namespace CompMagic.AddressSanitizer.Extensions;

public static class ValueParserExtensions
{
    public static bool HasRegexMatch(this ParseableAddressComponent currentSourceComponent, Regex matchExpression) =>
        matchExpression.IsMatch(currentSourceComponent.Value);

    public static bool IsEnum<TEnum>(this ParseableAddressComponent currentSourceComponent)
        where TEnum : struct, Enum => EnumExtensions.TryParseValueThenDisplayName(currentSourceComponent.Value, true, out TEnum _);
    

    public static bool IsFirstSubComponentIndexGreaterThanMedian(
        this ParseableAddressComponent currentSourceComponent, List<ParseableAddressComponent> allSourceComponents)
    {
        var medianSubComponentIndex = allSourceComponents
            .SelectMany(x => x.SubComponents)
            .Select(x => x.CharacterIndex)
            .ToList()
            .Median();

        return currentSourceComponent.SubComponents.OrderBy(x => x.CharacterIndex).First().CharacterIndex >
               medianSubComponentIndex;

    }

    public static bool 

    public static bool HasSourcePropertyName(this ParseableAddressComponent currentSourceComponent,
        Expression<Func<ISanitizableAddress, string?>> sourcePropertyExpression)
    {
        return currentSourceComponent.PropertyName.Equals(sourcePropertyExpression.GetMemberName());
    }

    public static bool HasIntegerMatch(this ParseableAddressComponent currentSourceComponent, int numberOfDigits) =>
        TryParseInteger(currentSourceComponent, numberOfDigits, out int _);

    public static int ParseInteger(this ParseableAddressComponent currentSourceComponent) =>
        TryParseInteger(currentSourceComponent, null, out int parsedInteger)
            ? parsedInteger
            : throw new AddressSanitizerException(
                $"Failed to parse integer value for source component at index {currentSourceComponent.Index}.");

    public static bool TryParseInteger(this ParseableAddressComponent currentSourceComponent, int? numberOfDigits,  out int parsedInteger)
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

        var parseIntegerSuccess = int.TryParse(regexMatch.Value, out int parsedValue);
        parsedInteger = parsedValue;
        return parseIntegerSuccess;
    }

    public static bool HasMultipartEnum<TEnum>(this List<ParseableAddressComponent> allSourceComponents)
        where TEnum : struct, Enum =>
        TryParseMultipartEnum(allSourceComponents, out TEnum _, out List<ParseableAddressComponent> _);

    public static TEnum ParseMultiPartEnum<TEnum>(this List<ParseableAddressComponent> sourceComponents) =>
        TryParseMultipartEnum(sourceComponents, out TEnum parsedValue, out List<ParseableAddressComponent> _)
            ? parsedValue
            : throw new AddressSanitizerException(
                $"Failed to parse value of type {typeof(TEnum).Name} from all source components.");

    public static bool TryParseMultipartEnum<TEnum>(this List<ParseableAddressComponent> allSourceComponents,
        out TEnum parsedValue, out List<ParseableAddressComponent> relevantSourceComponents)
    {
        throw new NotImplementedException();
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
        where TEnum : struct, Enum => TryParseEnum(currentSourceComponent, out TEnum parsedValue)
        ? parsedValue
        : throw new AddressSanitizerException(
            $"Failed to parse value of type {typeof(TEnum).Name} from source component at index {currentSourceComponent.Index}.");

    public static bool IsBeforeSourceProperty(
        this ParseableAddressComponent currentSourceComponent, List<ParseableAddressComponent> allSourceComponents,
        Expression<Func<ISanitizableAddress, string>> sourcePropertyExpression)
    {
        var results = new List<TargetMatchResult>();
        var minSourcePropertyIndex =
            allSourceComponents.OrderBy(x => x.Index).FirstOrDefault(x => x.PropertyName.Equals(sourcePropertyExpression.GetMemberName()))?.Index;

        return currentSourceComponent.Index > minSourcePropertyIndex;
    }

    public static bool IsAfterSourceProperty(
        this ParseableAddressComponent currentSourceComponent, List<ParseableAddressComponent> allSourceComponents,
        Expression<Func<ISanitizableAddress, string>> sourcePropertyExpression)
    {
        var results = new List<TargetMatchResult>();
        var maxSourcePropertyIndex = allSourceComponents.OrderBy(x => x.Index)
            .LastOrDefault(x => x.PropertyName.Equals(sourcePropertyExpression.GetMemberName()))?.Index;


        return currentSourceComponent.Index < maxSourcePropertyIndex;
    }


    public static bool IsStreetSuffix(
        this ParseableAddressComponent currentSourceComponent) =>
        TryParseStreetSuffix(currentSourceComponent, out string? _);

    public static string ParseStreetSuffix(this ParseableAddressComponent currentSourceComponent) =>
        TryParseStreetSuffix(currentSourceComponent, out string? parsedValue)
            ? parsedValue!
            : throw new AddressSanitizerException(
                $"Failed to parse street suffix from component at index {currentSourceComponent.Index}.");

    public static bool TryParseStreetSuffix(this ParseableAddressComponent currentSourceComponent,
        out string? parsedValue)
    {
        var streetTranslation = StreetSuffixTranslationResource.GetStreetTranslation(currentSourceComponent.Value);
        parsedValue = streetTranslation;
        return !string.IsNullOrEmpty(streetTranslation);
    }

    public static StreetDirection
        ParseMultiPartStreetDirection(this List<ParseableAddressComponent> sourceComponents) =>
        TryParseMultiPartStreetDirection(sourceComponents, out StreetDirection parsedStreetDirection)
            ? parsedStreetDirection
            : throw new AddressSanitizerException($"Failed to parse multi-part street direction.");

    public static bool IsMultiPartStreetDirection(this List<ParseableAddressComponent> sourceComponents) =>
        TryParseMultiPartStreetDirection(sourceComponents, out _);

    public static bool TryParseMultiPartStreetDirection(List<ParseableAddressComponent> sourceComponents, out StreetDirection parsedStreetDirection)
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
            return false;
        }

        var streetDirection = potentialStreetDirection.FirstOrDefault();

        var directionString = string.Join(" ", streetDirection.Value.Select(x => x.Item.Value));

        var streetDirectionParseSuccess =
            StreetDirectionExtensions.TryParseStreetDirection(directionString, out var parsedDirection);

        if (!streetDirectionParseSuccess)
        {
            parsedStreetDirection = default;
            return false;
        }

        parsedStreetDirection = parsedDirection;

        return true;
    }

    public static bool IsAtSourcePropertyEnd(
        this ParseableAddressComponent currentSourceComponent, List<ParseableAddressComponent> allSourceComponents, Expression<Func<ISanitizableAddress, string>> sourcePropertyExpression)
    {
        var sourcePropertyComponents =
            allSourceComponents.Where(x => x.PropertyName.Equals(sourcePropertyExpression.GetMemberName())).ToList();
        if (sourcePropertyComponents.Count == 0)
        {
            return false;
        }

        var lastComponent = sourcePropertyComponents.OrderBy(x => x.SubComponents.Select(x => x.CharacterIndex))
            .First();

        return currentSourceComponent.Equals(lastComponent);
    }

}