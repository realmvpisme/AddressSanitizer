using System.Text;
using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using CompMagic.AddressSanitizer.Resources.StreetSuffixTranslations;

// ReSharper disable ComplexConditionExpression

namespace CompMagic.AddressSanitizer;

internal class AddressComponentParser
{
    private readonly Regex _validCharacterRegex;

    public AddressComponentParser(ISanitizableAddress sanitizableAddress,
        Dictionary<AddressComponentType, List<string>> valueMarkers, Regex validCharacterExpression)
    {
        Evaluator = new AddressComponentEvaluator(valueMarkers);
        _validCharacterRegex = validCharacterExpression;

        setComponentValues(sanitizableAddress.HouseNumber, AddressComponentType.HouseNumber);
        setComponentValues(sanitizableAddress.StreetDirectionPrefix, AddressComponentType.StreetDirectionPrefix);
        if (string.IsNullOrEmpty(sanitizableAddress.Street))
            throw new AddressSanitizerException("StreetName cannot be null or empty");
        setComponentValues(sanitizableAddress.Street, AddressComponentType.StreetName);

        setComponentValues(sanitizableAddress.StreetDirectionSuffix, AddressComponentType.StreetDirectionSuffix);

        setComponentValues(sanitizableAddress.Unit, AddressComponentType.Unit);

        setComponentValues(sanitizableAddress.Building, AddressComponentType.Building);

        setComponentValues(sanitizableAddress.Floor, AddressComponentType.Floor);


        if (string.IsNullOrEmpty(sanitizableAddress.City))
            throw new AddressSanitizerException("City cannot be null or empty");
        setComponentValues(sanitizableAddress.City, AddressComponentType.City);

        if (string.IsNullOrEmpty(sanitizableAddress.State))
            throw new AddressSanitizerException("State cannot be null or empty");
        setComponentValues(sanitizableAddress.State, AddressComponentType.State);
        if (string.IsNullOrEmpty(sanitizableAddress.ZipCode))
            throw new AddressSanitizerException("Zip code cannot be null or empty");
        setComponentValues(sanitizableAddress.ZipCode, AddressComponentType.ZipCode);

        if (string.IsNullOrEmpty(sanitizableAddress.Country))
            throw new AddressSanitizerException("Country cannot be null or empty");
    }

    public AddressComponentEvaluator Evaluator { get; }
    public List<ParseableAddressComponent> Components { get; } = [];

    public ISanitizedAddress Parse()
    {
        foreach (var targetComponentType in Enum.GetValues<AddressComponentType>())
        {
            var sourceComponentEvaluations = Evaluator.EvaluateTargetPotential(targetComponentType, Components);

            foreach (var sourceComponentEvaluation in sourceComponentEvaluations)
            {
                var selectedSourceComponent =
                    Components.First(x => x.Equals(sourceComponentEvaluation.SourceComponent));
                selectedSourceComponent.TargetEvaluationScores.Add(sourceComponentEvaluation.TargetConfidenceScore);
            }
        }

        return buildSanitizedAddress();
    }

    private ISanitizedAddress buildSanitizedAddress()
    {
        // ReSharper disable once UseObjectOrCollectionInitializer - Makes Debugging very difficult.
        var result = new SanitizedAddress();
        result.HouseNumber = parseTargetValue<string, ParseableAddressComponent>(AddressComponentType.HouseNumber, x =>
        {
            var combinedString = string.Join(" ", x.Select(y => y.Value));
            if (string.IsNullOrEmpty(combinedString))
            {
                throw new AddressSanitizerException($"Failed to parse HouseNumber.");
            }

            return combinedString;
        });

        result.StreetDirectionPrefix = parseTargetValue<StreetDirection?, ParseableAddressComponent>(
            AddressComponentType.StreetDirectionPrefix, x =>
            {
                var parseResults = StreetDirectionExtensions.ParseStreetDirection(x);
                if (parseResults == null) return null;

                return parseResults.Value.Direction;
            });

        result.Street = parseTargetValue<string, ParseableAddressComponent>(AddressComponentType.StreetName, x =>
        {
            var combinedString = string.Join(" ", x.Select(y => y.Value));
            if (string.IsNullOrEmpty(combinedString))
            {
                throw new AddressSanitizerException("Failed to parse Street.");
            }

            return combinedString;
        });

        result.StreetSuffix = parseTargetValue<string?, ParseableAddressComponent>(AddressComponentType.StreetSuffix,
            x =>
            {
                var combinedString = string.Join(" ", x.Select(y => y.Value));
                if (string.IsNullOrEmpty(combinedString))
                {
                    return null;
                }

                return StreetSuffixTranslationResource.GetStreetTranslation(combinedString) ?? combinedString;
            });

        result.StreetDirectionSuffix = parseTargetValue<StreetDirection?, ParseableAddressComponent>(
            AddressComponentType.StreetDirectionSuffix, x =>
            {
                var parseResults = StreetDirectionExtensions.ParseStreetDirection(x);
                if (parseResults == null) return null;

                return parseResults.Value.Direction;
            });

        result.Unit = parseTargetValue<string?, ParseableAddressComponent>(AddressComponentType.Unit, x =>
        {
            var combinedString = string.Join(" ", x.Select(y => y.Value));

            if (string.IsNullOrEmpty(combinedString))
            {
                return null;
            }

            return combinedString;
        });

        result.Building = parseTargetValue<string?, ParseableAddressComponent>(AddressComponentType.Building, x =>
        {
            var combinedString = string.Join(" ", x.Select(y => y.Value));

            return combinedString;
        });

        result.Floor = parseTargetValue<int?, ParseableAddressComponent>(AddressComponentType.Floor, x =>
        {
            var combinedString = string.Join(" ", x.Select(y => y.Value));

            var regex = new Regex("[0-9]+");
            var regexMatch = regex.Match(combinedString);
            if (!regexMatch.Success) return null;

            var parsedValue = int.Parse(regexMatch.Value);
            return parsedValue;
        });

        result.City = parseTargetValue<string, ParseableAddressComponent>(AddressComponentType.City, x =>
        {
            var combinedString = string.Join(" ", x.Select(y => y.Value));
            return combinedString;
        });

        result.StateCode = parseTargetValue<State, ParseableAddressComponent>(AddressComponentType.State, x =>
        {
            var combinedString = string.Join(" ", x.Select(y => y.Value));
            var parseSuccess = EnumExtensions.TryParseValueThenDisplayName(combinedString, true, out State parsedState);
            if (!parseSuccess) throw new AddressSanitizerException("Failed to parse State.");

            return parsedState;
        });

        result.ZipCode = parseTargetValue<int, ParseableAddressComponent>(AddressComponentType.ZipCode, x =>
        {
            var combinedString = string.Join(" ", x.Select(y => y.Value));

            var regex = new Regex("[0-9]{5}");
            var regexMatch = regex.Match(combinedString);
            if (!regexMatch.Success) throw new AddressSanitizerException("Failed to parse ZipCode.");

            var parsedValue = int.Parse(regexMatch.Value);
            return parsedValue;
        });

        result.CountryCode = parseTargetValue<Country, ParseableAddressComponent>(AddressComponentType.Country, x =>
        {
            var joinedCountryString = string.Join(" ", x.Select(y => y.Value));

            var parseSuccess =
                EnumExtensions.TryParseValueThenDisplayName(joinedCountryString, true, out Country parsedCountry);
            if (!parseSuccess) throw new AddressSanitizerException("Failed to parse Country.");

            return parsedCountry;
        });

        result.Formatted = ToFormattedAddressString(result);

        return result;
    }

    public static string ToFormattedAddressString(ISanitizedAddress sanitizedAddress)
    {
        var formattedStringBuilder = new StringBuilder();
        formattedStringBuilder.Append(sanitizedAddress.HouseNumber);

        if (sanitizedAddress.StreetDirectionPrefix.HasValue)
            formattedStringBuilder.Append(" ")
                .Append(sanitizedAddress.StreetDirectionPrefix.Value.GetDisplayName().ToUpper());

        formattedStringBuilder.Append(" ")
            .Append(sanitizedAddress.Street);

        if (!string.IsNullOrEmpty(sanitizedAddress.StreetSuffix))
            formattedStringBuilder.Append(" ")
                .Append(sanitizedAddress.StreetSuffix);

        if (sanitizedAddress.StreetDirectionSuffix.HasValue)
            formattedStringBuilder
                .Append(" ")
                .Append(sanitizedAddress.StreetDirectionSuffix.GetDisplayName().ToUpper());


        if (!string.IsNullOrEmpty(sanitizedAddress.Building))
            formattedStringBuilder
                .Append(", ")
                .Append("Building")
                .Append(" ")
                .Append(sanitizedAddress.Building);

        if (sanitizedAddress.Floor.HasValue)
            formattedStringBuilder
                .Append(", ")
                .Append("Floor")
                .Append(" ")
                .Append(sanitizedAddress.Floor);

        if (!string.IsNullOrEmpty(sanitizedAddress.Unit))
            formattedStringBuilder.Append(", ")
                .Append(sanitizedAddress.Unit);


        formattedStringBuilder
            .Append(", ")
            .Append(sanitizedAddress.City)
            .Append(", ")
            .Append(sanitizedAddress.State)
            .Append(" ")
            .Append(sanitizedAddress.ZipCode);

        return formattedStringBuilder.ToString();
    }


    //private TValue parseTargetValue<TValue>(AddressComponentType targetType,
    //    StringValueConversionDelegate<TValue> valueConversionDelegate)
    //{
    //    var relevantSourceComponents = Components.Where(x =>
    //        x.TargetEvaluationScores.Any(t => t.TargetType.Equals(targetType) && t.Score > 0)).ToList();

    //    if (relevantSourceComponents == null || relevantSourceComponents.Count == 0)
    //    {
    //        return default;
    //    }

    //    var selectedSourceComponent = relevantSourceComponents.MaxBy(x => x.TargetEvaluationScores.Select(t => t.Score));

    //    return valueConversionDelegate.Invoke(selectedSourceComponent!.Value);
    //}

    private TTargetValue parseTargetValue<TTargetValue, TComponent>(AddressComponentType targetType,
        AddressComponentConversionDelegate<TTargetValue, TComponent> valueConversionDelegate)
        where TComponent : AddressComponent<string>
    {
        var relevantSourceComponents = Components.Where(x =>
            x.TargetEvaluationScores.Any(t => t.TargetType.Equals(targetType) && t.Score > 0)).ToList();

        if (relevantSourceComponents.Count == 0)
        {
            return default;
        }

        var maxTargetEvaluationScore =
            relevantSourceComponents.SelectMany(x => x.TargetEvaluationScores).Max(x => x.Score);
        var selectedSourceComponents =
            relevantSourceComponents.Where(x =>
                    x.TargetEvaluationScores.Any(t =>
                        t.Score == maxTargetEvaluationScore)).Cast<TComponent>()
                .ToList();
        if (selectedSourceComponents.Count == 0) return default;

        return valueConversionDelegate.Invoke(selectedSourceComponents);
    }

    private string? trimInvalidCharacters(string? str)
    {
        if (string.IsNullOrEmpty(str) || string.IsNullOrWhiteSpace(str)) return null;

        var stringBuilder = new StringBuilder();
        foreach (var character in str)
            if (_validCharacterRegex.IsMatch([character]))
                stringBuilder.Append(character);

        var trimmedString = stringBuilder.ToString().Trim();
        return trimmedString.ToUpper();
    }

    private void setComponentValues(string? value, AddressComponentType sourceType)
    {
        if (string.IsNullOrEmpty(value)) return;
        var components = createSplitComponents(value);
        foreach (var component in components) Components.Add(new ParseableAddressComponent(component, sourceType));
    }

    private List<AddressComponent<string>> createSplitComponents(string inputValue)
    {
        var results = new List<AddressComponent<string>>();

        var trimmedValue = trimInvalidCharacters(inputValue.ToUpper());
        if (string.IsNullOrEmpty(trimmedValue))
            throw new AddressSanitizerException("No valid characters found in address component.");
        var splitStringValue = trimmedValue.Split(" ");
        var maxSubComponentIndex = getMaxSubComponentIndex();
        var maxComponentIndex = getMaxComponentIndex();
        var currentSubComponentIndex = maxSubComponentIndex.HasValue ? maxSubComponentIndex.Value + 1 : 0;
        var currentComponentIndex = maxComponentIndex.HasValue ? maxComponentIndex.Value + 1 : 0;
        foreach (var splitValue in splitStringValue)
        {
            var subComponents = new List<AddressSubComponent>();
            var characters = splitValue.ToCharArray();
            foreach (var character in characters)
            {
                subComponents.Add(new AddressSubComponent(character, currentSubComponentIndex));
                currentSubComponentIndex++;
            }

            results.Add(new AddressComponent<string>(splitValue, currentComponentIndex, subComponents));
            currentComponentIndex++;
        }

        return results;
    }

    private int? getMaxSubComponentIndex()
    {
        var subComponents = Components.SelectMany(x => x.SubComponents).ToList();
        if (subComponents.Count == 0) return null;

        var maxIndex = subComponents.Max(x => x.CharacterIndex);
        return maxIndex;
    }

    private int? getMaxComponentIndex()
    {
        if (Components.Count == 0) return null;

        var maxIndex = Components.Max(x => x.Index);
        return maxIndex;
    }
}