using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;

// ReSharper disable ComplexConditionExpression

namespace CompMagic.AddressSanitizer;

internal class AddressComponentParser
{
    private readonly Regex _validCharacterRegex;
    private readonly AddressComponentEvaluator _componentEvaluator;
    private readonly List<ParseableAddressComponent> _sourceComponents = [];



    public AddressComponentParser(ISanitizableAddress sanitizableAddress, Regex validCharacterExpression, List<ITargetMatchScenario> targetMatchScenarios)
    {
        _validCharacterRegex = validCharacterExpression;
        TargetMatchScenarios = targetMatchScenarios;
        _componentEvaluator = new AddressComponentEvaluator();

        setComponentValues(sanitizableAddress.HouseNumber, x => x.HouseNumber);
        setComponentValues(sanitizableAddress.StreetDirectionPrefix, x => x.StreetDirectionPrefix);
        if (string.IsNullOrEmpty(sanitizableAddress.Street))
            throw new AddressSanitizerException("StreetName cannot be null or empty");
        setComponentValues(sanitizableAddress.Street, x => x.Street);

        setComponentValues(sanitizableAddress.StreetDirectionSuffix, x => x.StreetDirectionSuffix);

        setComponentValues(sanitizableAddress.Unit, x => x.Unit);

        setComponentValues(sanitizableAddress.Building, x => x.Building);

        setComponentValues(sanitizableAddress.Floor, x => x.Floor);


        if (string.IsNullOrEmpty(sanitizableAddress.City))
            throw new AddressSanitizerException("City cannot be null or empty");
        setComponentValues(sanitizableAddress.City, x => x.City);

        if (string.IsNullOrEmpty(sanitizableAddress.StateOrProvince))
            throw new AddressSanitizerException("State cannot be null or empty");
        setComponentValues(sanitizableAddress.StateOrProvince, x => x.StateOrProvince);
        if (string.IsNullOrEmpty(sanitizableAddress.PostalCode))
            throw new AddressSanitizerException("Zip code cannot be null or empty");
        setComponentValues(sanitizableAddress.PostalCode, x => x.PostalCode);

        if (string.IsNullOrEmpty(sanitizableAddress.Country))
            throw new AddressSanitizerException("Country cannot be null or empty");
        setComponentValues(sanitizableAddress.Country, x => x.Country);
    }

    public LinkedList<ParseableAddressComponent> LinkedSourceComponents { get; } = [];
    public List<ITargetMatchScenario> TargetMatchScenarios { get; } = [];

    public (TSanitizedAddress SanitizedAddress, Dictionary<string, TargetMatchResult> TargetMatchResults) Parse<TSanitizedAddress>()
    where TSanitizedAddress : ISanitizedAddress, new()
    {
        Dictionary<string, TargetMatchResult> targetMatchResults = new();

        //!!WARNING!! The order these properties are set in is very important because it controls the order in which each target value is parsed which can in turn effect the parsed value. !!WARNING!!
        var parseZipCodeResults = parseComponents(x => x.PostalCode);
        targetMatchResults.Add(nameof(ISanitizedAddress.PostalCode), parseZipCodeResults.MatchResult);

        var parseCountryResults = parseComponents(x => x.Country);
        targetMatchResults.Add(nameof(ISanitizedAddress.Country), parseCountryResults.MatchResult);

        var parseStateOrProvinceResults = parseComponents(x => x.StateOrProvince);
        targetMatchResults.Add(nameof(ISanitizedAddress.StateOrProvince), parseStateOrProvinceResults.MatchResult);

        var parseCityResults = parseComponents(x => x.City);
        targetMatchResults.Add(nameof(ISanitizedAddress.City), parseCityResults.MatchResult);

        var parseStreetSuffixResults = parseComponents(x => x.StreetSuffix);
        targetMatchResults.Add(nameof(ISanitizedAddress.StreetSuffix), parseStreetSuffixResults.MatchResult);

        var parseStreetDirectionPrefixResults = parseComponents(x => x.StreetDirectionPrefix);
        targetMatchResults.Add(nameof(ISanitizedAddress.StreetDirectionPrefix), parseStreetDirectionPrefixResults.MatchResult);

        var parseStreetDirectionSuffixResults = parseComponents(x => x.StreetDirectionSuffix);
        targetMatchResults.Add(nameof(ISanitizedAddress.StreetDirectionSuffix), parseStreetDirectionSuffixResults.MatchResult);

        var parseFloorResults = parseComponents(x => x.Floor);
        targetMatchResults.Add(nameof(ISanitizedAddress.Floor), parseFloorResults.MatchResult);

        var parseHouseNumberResults = parseComponents(x => x.HouseNumber);
        targetMatchResults.Add(nameof(ISanitizedAddress.HouseNumber), parseHouseNumberResults.MatchResult);

        var parseBuildingResults = parseComponents(x => x.Building);
        targetMatchResults.Add(nameof(ISanitizedAddress.Building), parseBuildingResults.MatchResult);

        var parseUnitResults = parseComponents(x => x.Unit);
        targetMatchResults.Add(nameof(ISanitizedAddress.Unit), parseUnitResults.MatchResult);

        var parseStreetResults = parseComponents(x => x.Street);
        targetMatchResults.Add(nameof(ISanitizedAddress.Street), parseStreetResults.MatchResult);

        var sanitizedAddressResult = new TSanitizedAddress()
        {
            PostalCode = parseZipCodeResults.ParsedValue,
            Country = parseCountryResults.ParsedValue,
            StateOrProvince = parseStateOrProvinceResults.ParsedValue,
            City = parseCityResults.ParsedValue,
            StreetSuffix = parseStreetSuffixResults.ParsedValue,
            StreetDirectionPrefix = parseStreetDirectionPrefixResults.ParsedValue,
            StreetDirectionSuffix = parseStreetDirectionSuffixResults.ParsedValue,
            Floor = parseFloorResults.ParsedValue,
            HouseNumber = parseHouseNumberResults.ParsedValue,
            Building = parseBuildingResults.ParsedValue,
            Unit = parseUnitResults.ParsedValue,
            Street = parseStreetResults.ParsedValue
        };
        sanitizedAddressResult.Formatted = ToFormattedAddressString(sanitizedAddressResult);
        return (sanitizedAddressResult, targetMatchResults);
    }

    private (TKey ParsedValue, TargetMatchResult MatchResult) parseComponents<TKey>(Expression<Func<ISanitizedAddress, TKey>> targetPropertyExpression)
    {
        var isTargetPropertyNullable = typeof(ISanitizedAddress).IsPropertyNullable(targetPropertyExpression.GetMemberName());
        var relevantTargetMatchScenarios =
            TargetMatchScenarios.Where(x => x.TargetProperty.Equals(targetPropertyExpression.GetMemberName())).ToList();

        var targetPropertyName = targetPropertyExpression.GetMemberName();

        if (!isTargetPropertyNullable && relevantTargetMatchScenarios.Count == 0)
        {
            throw new AddressSanitizerException(
                $"Failed to parse value for required target property {targetPropertyName}. No target match scenarios are configured.");
        }

        if (isTargetPropertyNullable && relevantTargetMatchScenarios.Count == 0)
        {
            return default;
        }

        var targetMatchResults = _componentEvaluator.EvaluateSourceComponents(relevantTargetMatchScenarios,
            _sourceComponents, targetPropertyName);

        if (targetMatchResults.MatchingSourceComponents.Count == 0 && isTargetPropertyNullable)
        {
            return default;
        }

        if (targetMatchResults.MatchingSourceComponents.Count == 0 && !isTargetPropertyNullable)
        {
            throw new AddressSanitizerException(
                $"Failed to parse value for required target property {targetPropertyName}. No matching source components were found.");
        }

        var selectedMatchScenario =
            relevantTargetMatchScenarios.First(x => x.ScenarioNumber.Equals(targetMatchResults.MatchingScenarioNumber));

        if (selectedMatchScenario.TargetValueParserCallback is
            Expression<RelativeValueParserCallback<TKey, ParseableAddressComponent>> multiSourceParserCallbackExpression)
        {
            return parseTargetValue(targetMatchResults, multiSourceParserCallbackExpression.Compile());
        }

        if (selectedMatchScenario.TargetValueParserCallback is
            Expression<ValueParserCallback<TKey, ParseableAddressComponent>> singleSourceParserCallbackExpression)
        {
            return parseTargetValue(targetMatchResults,
                singleSourceParserCallbackExpression.Compile());
        }

        throw new AddressSanitizerException(
            $"Failed to parse value for target property {targetPropertyExpression.GetMemberName()}. A valid parser callback expression was not found.");
    }

    private (TKey ParsedValue, TargetMatchResult MatchResult) parseTargetValue<TKey>(TargetMatchResult matchResult,
        RelativeValueParserCallback<TKey, ParseableAddressComponent> valueParserCallback)
    {
        TKey parsedResult = valueParserCallback.Invoke(matchResult.MatchingSourceComponents[0], matchResult.MatchingSourceComponents);
        return (parsedResult, matchResult);
    }

    private (TKey ParsedValue, TargetMatchResult MatchResult) parseTargetValue<TKey>(TargetMatchResult matchResult,
        ValueParserCallback<TKey, ParseableAddressComponent> valueParserCallback)
    {
        var parsedResult = valueParserCallback.Invoke(matchResult.MatchingSourceComponents.First());
        return (parsedResult, matchResult);
    }

    public static string ToFormattedAddressString(ISanitizedAddress sanitizedAddress)
    {
        var formattedStringBuilder = new StringBuilder();
        formattedStringBuilder.Append(sanitizedAddress.HouseNumber);

        if (sanitizedAddress.StreetDirectionPrefix.HasValue)
            formattedStringBuilder.Append(" ")
                .Append(sanitizedAddress.StreetDirectionPrefix.Value.GetFullName().ToUpper());

        formattedStringBuilder.Append(" ")
            .Append(sanitizedAddress.Street);

        if (!string.IsNullOrEmpty(sanitizedAddress.StreetSuffix))
            formattedStringBuilder.Append(" ")
                .Append(sanitizedAddress.StreetSuffix);

        if (sanitizedAddress.StreetDirectionSuffix.HasValue)
            formattedStringBuilder
                .Append(" ")
                .Append(sanitizedAddress.StreetDirectionSuffix.Value.GetFullName().ToUpper());


        if (!string.IsNullOrEmpty(sanitizedAddress.Building))
            formattedStringBuilder
                .Append(", ")
                .Append("BUILDING")
                .Append(" ")
                .Append(sanitizedAddress.Building);

        if (sanitizedAddress.Floor.HasValue)
            formattedStringBuilder
                .Append(", ")
                .Append("FLOOR")
                .Append(" ")
                .Append(sanitizedAddress.Floor);

        if (!string.IsNullOrEmpty(sanitizedAddress.Unit))
            formattedStringBuilder.Append(", ")
                .Append(sanitizedAddress.Unit);


        formattedStringBuilder
            .Append(", ")
            .Append(sanitizedAddress.City)
            .Append(", ")
            .Append(sanitizedAddress.StateOrProvince.Name.ToUpper())
            .Append(" ")
            .Append(sanitizedAddress.PostalCode)
            .Append(", ")
            .Append(sanitizedAddress.Country.Name.ToUpper());

        return formattedStringBuilder.ToString();
    }

    private string? replaceInvalidCharacters(string? str)
    {
        if (string.IsNullOrEmpty(str) || string.IsNullOrWhiteSpace(str)) return null;

        var stringBuilder = new StringBuilder();
        foreach (var character in str)
            if (_validCharacterRegex.IsMatch([character]))
            {
                stringBuilder.Append(character);
            }
            else
            {
                stringBuilder.Append(" ");
            }

        var trimmedString = stringBuilder.ToString().Trim();
        return trimmedString.ToUpper();
    }

    private void setComponentValues<TKey>(string? value, Expression<Func<ISanitizableAddress, TKey>> sourcePropertyExpression)
    {
        if (string.IsNullOrEmpty(value)) return;
        var components = createSplitComponents(value, sourcePropertyExpression.GetMemberName());
        var propertyName = sourcePropertyExpression.GetMemberName();
        foreach (var component in components)
        {
            var parseableComponent = new ParseableAddressComponent(component, propertyName);
            parseableComponent.Node = LinkedSourceComponents.AddLast(parseableComponent);
            _sourceComponents.Add(parseableComponent);
        }
    }

    private List<AddressComponent> createSplitComponents(string inputValue, string sourcePropertyName)
    {
        var results = new List<AddressComponent>();

        var trimmedValue = replaceInvalidCharacters(inputValue.ToUpper());
        if (string.IsNullOrEmpty(trimmedValue))
            throw new AddressSanitizerException("Failed to create source address components. No valid characters found in source address.");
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

            results.Add(new AddressComponent(splitValue, currentComponentIndex, subComponents, sourcePropertyName));
            currentComponentIndex++;
        }

        return results;
    }

    private int? getMaxSubComponentIndex()
    {
        var subComponents = _sourceComponents.SelectMany(x => x.SubComponents).ToList();
        if (subComponents.Count == 0) return null;

        var maxIndex = subComponents.Max(x => x.CharacterIndex);
        return maxIndex;
    }

    private int? getMaxComponentIndex()
    {
        if (_sourceComponents.Count == 0) return null;

        var maxIndex = _sourceComponents.Max(x => x.Index);
        return maxIndex;
    }
}