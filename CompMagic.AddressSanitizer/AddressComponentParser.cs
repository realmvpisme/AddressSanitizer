using System.Text;
using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Interfaces;

namespace CompMagic.AddressSanitizer;

internal class AddressComponentParser
{
    public AddressComponentEvaluator Evaluator { get; }
    public List<ParseableAddressComponent> Components { get; } = [];
    private readonly Regex _validCharacterRegex;
    public AddressComponentParser(ISanitizableAddress sanitizableAddress, Dictionary<AddressComponentType, List<string>> valueMarkers, Regex validCharacterExpression)
    {
        Evaluator = new AddressComponentEvaluator(valueMarkers);
        _validCharacterRegex = validCharacterExpression;
        
        setComponentValues(sanitizableAddress.HouseNumber, AddressComponentType.HouseNumber);
        setComponentValues(sanitizableAddress.StreetDirectionPrefix, AddressComponentType.StreetDirectionPrefix);
        if (string.IsNullOrEmpty(sanitizableAddress.Street))
        {
            throw new InvalidOperationException("StreetName cannot be null or empty");
        }
        setComponentValues(sanitizableAddress.Street, AddressComponentType.StreetName);
        setComponentValues(sanitizableAddress.StreetDirectionSuffix, AddressComponentType.StreetDirectionSuffix);
        if (string.IsNullOrEmpty(sanitizableAddress.City))
        {
            throw new InvalidOperationException("City cannot be null or empty");
        }
        setComponentValues(sanitizableAddress.City, AddressComponentType.City);

        if (string.IsNullOrEmpty(sanitizableAddress.State))
        {
            throw new InvalidOperationException("State cannot be null or empty");
        }
        setComponentValues(sanitizableAddress.State, AddressComponentType.State);
        if (string.IsNullOrEmpty(sanitizableAddress.ZipCode))
        {
            throw new InvalidOperationException("Zip code cannot be null or empty");
        }
        setComponentValues(sanitizableAddress.ZipCode, AddressComponentType.ZipCode);

        if (string.IsNullOrEmpty(sanitizableAddress.Country))
        {
            throw new InvalidOperationException("Country cannot be null or empty");
        }
    }

    public ISanitizedAddress Parse()
    {
        throw new NotImplementedException();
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
        if (string.IsNullOrEmpty(value))
        {
            return;
        }
        var components = createSplitComponents(value);
        foreach (var component in components)
        {
            Components.Add(new ParseableAddressComponent(component, sourceType));
        }
    }

    private List<AddressComponent<string>> createSplitComponents(string inputValue)
    {
        var results = new List<AddressComponent<string>>();
        
        var trimmedValue = trimInvalidCharacters(inputValue.ToUpper());
        if (string.IsNullOrEmpty(trimmedValue))
        {
            throw new InvalidOperationException("No valid characters found in address component.");
        }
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
        if (subComponents.Count == 0)
        {
            return null;
        }

        var maxIndex = subComponents.Max(x => x.CharacterIndex);
        return maxIndex;
    }

    private int? getMaxComponentIndex()
    {
        if (Components.Count == 0)
        {
            return null;
        }

        var maxIndex = Components.Max(x => x.Index);
        return maxIndex;
    }
    
}
