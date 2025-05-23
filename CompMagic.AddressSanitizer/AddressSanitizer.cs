using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using System.Collections.Immutable;
using System.Text;
using CompMagic.AddressSanitizer.Configuration;
using Microsoft.Extensions.Logging;

namespace CompMagic.AddressSanitizer;

public class AddressSanitizer
{
    public AddressSanitizerOptions<ISanitizedAddress> Options { get; }
    public ISanitizableAddress? OriginalSource { get; private set; }
    private AddressComponentParser? _componentParser;
    private ILogger _logger;

    public AddressSanitizer(AddressSanitizerOptions<ISanitizedAddress>? options = null, ILogger? logger = null)
    {
        Options = options ?? new AddressSanitizerOptions<ISanitizedAddress>();
        _logger = logger ?? DefaultLoggerFactory.CreateConsoleLogger();
    }
    public SanitizerResult TrySanitize<TSanitizableAddress, TSanitizedAddress>(TSanitizableAddress sanitizableAddress, out TSanitizedAddress? sanitizedAddress)
        where TSanitizableAddress : class, ISanitizableAddress
        where TSanitizedAddress : class, ISanitizedAddress, new()
    {
        OriginalSource = sanitizableAddress;
        try
        {
            _componentParser = new AddressComponentParser(sanitizableAddress, Options.ValidCharacterExpression,
                Options.TargetMatchScenarios.ToImmutableList(), _logger);
            sanitizedAddress = _componentParser.Parse<TSanitizedAddress>();
            return new SanitizerResult(true, null);
        }
        catch (AddressSanitizerException e)
        {
            sanitizedAddress = null;
            return new SanitizerResult(false,
                $"Failed to parse address {originalSourceToString()}. The following error occured: {e.Message}");
        }
        catch (Exception e)
        {
            sanitizedAddress = null;
            return new SanitizerResult(false,
                $"Failed to parse address {originalSourceToString()}. An unhandled exception occured: {e.Message}");
        }
    }

    public SanitizerResult TrySanitize<TSanitizedAddress>(string streetAddress, string city, string state, string zipCode, string country, out TSanitizedAddress? sanitizedAddress)
    where TSanitizedAddress : class, ISanitizedAddress, new() => TrySanitize(streetAddress, null, city, state, zipCode, country, out sanitizedAddress);

    public SanitizerResult TrySanitize<TSanitizedAddress>(string streetAddress, string? unit, string city, string state,
        string zipCode, string country, out TSanitizedAddress? sanitizedAddress)
    where TSanitizedAddress : class, ISanitizedAddress, new()
    {
        var sanitizableAddress = new SanitizableAddress
        {
            Street = streetAddress,
            Unit = unit,
            City = city,
            State = state,
            ZipCode = zipCode,
            Country = country
        };
        return TrySanitize(sanitizableAddress, out sanitizedAddress);
    }

    private string originalSourceToString()
    {
        var stringBuilder = new StringBuilder();
        if (!string.IsNullOrEmpty(OriginalSource?.HouseNumber)) stringBuilder.Append(OriginalSource.HouseNumber);

        if (!string.IsNullOrEmpty(OriginalSource?.StreetDirectionPrefix))
            stringBuilder
                .Append(" ")
                .Append(OriginalSource.StreetDirectionPrefix);

        if (!string.IsNullOrEmpty(OriginalSource?.Street))
            stringBuilder
                .Append(" ")
                .Append(OriginalSource.Street);

        if (!string.IsNullOrEmpty(OriginalSource?.StreetDirectionSuffix))
        {
            stringBuilder.Append(" ")
                .Append(OriginalSource?.StreetDirectionSuffix);
        }

        if (!string.IsNullOrEmpty(OriginalSource?.Unit))
            stringBuilder.Append(" ")
                .Append(OriginalSource.Unit);

        if (!string.IsNullOrEmpty(OriginalSource?.Building))
            stringBuilder
                .Append(" ")
                .Append(OriginalSource.Building);

        if (!string.IsNullOrEmpty(OriginalSource?.Floor))
            stringBuilder.Append(" ")
                .Append(OriginalSource.Floor);

        if (!string.IsNullOrEmpty(OriginalSource?.City))
            stringBuilder
                .Append(" ")
                .Append(OriginalSource.City);
        if (!string.IsNullOrEmpty(OriginalSource?.State))
            stringBuilder
                .Append(", ")
                .Append(OriginalSource.State);

        if (!string.IsNullOrEmpty(OriginalSource?.ZipCode))
            stringBuilder.Append(" ")
                .Append(OriginalSource.ZipCode);
        if (!string.IsNullOrEmpty(OriginalSource?.Country))
            stringBuilder.Append(", ")
                .Append(OriginalSource.Country);


        return stringBuilder.ToString();
    }

   
}