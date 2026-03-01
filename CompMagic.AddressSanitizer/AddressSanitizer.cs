using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using System.Text;

namespace CompMagic.AddressSanitizer;

public class AddressSanitizer
{
    public AddressSanitizer(AddressSanitizerOptions options)
    {
        Options = options;
    }


    public AddressSanitizerOptions Options { get; }

    public SanitizerResult TrySanitize<TSanitizableAddress, TSanitizedAddress>(TSanitizableAddress sanitizableAddress, out TSanitizedAddress? sanitizedAddress)
        where TSanitizableAddress : class, ISanitizableAddress
        where TSanitizedAddress : class, ISanitizedAddress, new()
    {
        try
        {
            var componentParser = new AddressComponentParser(sanitizableAddress, Options.ValidCharacterExpression!,
                Options.TargetMatchScenarios);
            var parseResults = componentParser.Parse<TSanitizedAddress>();
            sanitizedAddress = parseResults.SanitizedAddress;
            return new SanitizerResult(true, null, parseResults.TargetMatchResults);
        }
        catch (AddressSanitizerException e)
        {
            sanitizedAddress = null;
            return new SanitizerResult(false,
                $"Failed to parse address {originalSourceToString(sanitizableAddress)}. The following error occured: {e.Message}", null);
        }
        catch (Exception e)
        {
            sanitizedAddress = null;
            return new SanitizerResult(false,
                $"Failed to parse address {originalSourceToString(sanitizableAddress)}. An unhandled exception occured: {e.Message}", null);
        }
    }

    public SanitizerResult TrySanitize<TSanitizedAddress>(string streetAddress, string city, string state, string postalCode, string country, out TSanitizedAddress? sanitizedAddress)
    where TSanitizedAddress : class, ISanitizedAddress, new() => TrySanitize(streetAddress, null, city, state, postalCode, country, out sanitizedAddress);

    public SanitizerResult TrySanitize<TSanitizedAddress>(string streetAddress, string? unit, string city, string state,
        string zipCode, string country, out TSanitizedAddress? sanitizedAddress)
    where TSanitizedAddress : class, ISanitizedAddress, new()
    {
        var sanitizableAddress = new SanitizableAddress
        {
            Street = streetAddress,
            Unit = unit,
            City = city,
            StateOrProvince = state,
            PostalCode = zipCode,
            Country = country
        };
        return TrySanitize(sanitizableAddress, out sanitizedAddress);
    }

    private string originalSourceToString(ISanitizableAddress originalSource)
    {
        var stringBuilder = new StringBuilder();
        if (!string.IsNullOrEmpty(originalSource?.HouseNumber)) stringBuilder.Append(originalSource.HouseNumber);

        if (!string.IsNullOrEmpty(originalSource?.StreetDirectionPrefix))
            stringBuilder
                .Append(" ")
                .Append(originalSource.StreetDirectionPrefix);

        if (!string.IsNullOrEmpty(originalSource?.Street))
            stringBuilder
                .Append(" ")
                .Append(originalSource.Street);

        if (!string.IsNullOrEmpty(originalSource?.StreetDirectionSuffix))
        {
            stringBuilder.Append(" ")
                .Append(originalSource?.StreetDirectionSuffix);
        }

        if (!string.IsNullOrEmpty(originalSource?.Unit))
            stringBuilder.Append(" ")
                .Append(originalSource.Unit);

        if (!string.IsNullOrEmpty(originalSource?.Building))
            stringBuilder
                .Append(" ")
                .Append(originalSource.Building);

        if (!string.IsNullOrEmpty(originalSource?.Floor))
            stringBuilder.Append(" ")
                .Append(originalSource.Floor);

        if (!string.IsNullOrEmpty(originalSource?.City))
            stringBuilder
                .Append(" ")
                .Append(originalSource.City);
        if (!string.IsNullOrEmpty(originalSource?.StateOrProvince))
            stringBuilder
                .Append(", ")
                .Append(originalSource.StateOrProvince);

        if (!string.IsNullOrEmpty(originalSource?.PostalCode))
            stringBuilder.Append(" ")
                .Append(originalSource.PostalCode);
        if (!string.IsNullOrEmpty(originalSource?.Country))
            stringBuilder.Append(", ")
                .Append(originalSource.Country);


        return stringBuilder.ToString();
    }

   
}