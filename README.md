# CompMagic.AddressSanitizer
A .NET Core library for parsing and sanitizing street addresses.

Malformed addresses can be a real problem. Maybe a user types some of the address details in the wrong field. Or maybe it comes that way from a well known address API (believe it or not, it happens). This library is designed to eliminate malformed addresses and address formatting issues.
What AddressSanitizer does:
- Parse & sanitize addresses, outputing them in a standardized format.
- Filter addresses which cannot be properly sanitized.

What AddressSanitizer does NOT do:
- Validate the existince of an address.

## Getting Started

### Configuring Addresss Sanitizer

You can manually create individual instances of the `AddressSanitizer` class or create them via dependency injection.
_If using dependency injection, It is recommended to create scoped instances._

Start by creating an instance of `AddressSanitizerOptionsBuilder`. You can initialize it either with or without default settings.
_While the default settings cover a wide variety of common address formats, they are specific to the United States. If working with addresses in another country or US territories, you will need to create a custom rule set._
```

var optionsBuilder = AddressSanitizerOptionsBuilder.InitializeWithDefaultSettings();

//or

var optionsBuilder = AddressSanitizerOptionsBuilder.Initialize();

```

#### Custom Configuration

There are three key settings which must be configured.

**Valid Characters**
A regular expression indicating characters for all source properties that will be considered valid. Any invalid/non-matching characters will be converted to spaces.
```
optionsBuilder.SetValidCharacterExpression(new Regex("[0-9a-zA-Z\\s]|-|\\s+&|/"));
```

**Value Markers**
Set value markers for specific target properties. Value markers indicate a relationship with an adjacent source component.
```
//This indicates that source addresses may contain strings "BLDG" or "BUILDING" which may either be preceeded or followed by a building identifier (probably a letter or number).
optionsBuilder.AddValueMarker(x => x.Building, "BUILDING");
optionsBuilder.AddValueMarker(x => x.Building, "BLDG");
```

**Configure Target Match Scenarios**
Configure a set of rules by which a target value may be matched with a source property. Multiple rules may be configured for each target property.
_It's important to note that the order of the target configurations as well as the match scenario order for each target configuration is important. Each target match scenario is processed in sequential order. If is source component is matched to a target property, it cannot be matched with any other target properties._
```
//Example for matching US Postal Codes.
  ConfigureTarget(x => x.PostalCode)
            .AddSourceMatchScenario(c => c.HasRegexMatch(new Regex("^[0-9]{5}$"))
                                         && c.HasSourceProperty(p => p.PostalCode)
                                         && c.HasIntegerMatch(5))
            .SetValueParser(c => c.Value)

            .AddSourceMatchScenario(c => c.HasRegexMatch(new Regex("^[0-9]{5}-[0-9]{4}"))
                                         && c.HasSourceProperty(p => p.PostalCode))
            .SetValueParser(c => c.Value)
            .Build();

```
Countries and all their subordinate entities (states, provinces, parishes, emirates, etc.) adhere to the [ISO 3166-2 standard.](https://en.wikipedia.org/wiki/ISO_3166-2)
When configurating match scenarios for a state, province, or other country sublocation, if extension method `ParseableAddressComponent.IsStateOrProvince<T>()` is used, you can substitute the built in `USStates` class for type arguement `T` or another class which derives from `SubLocation`; itself derived from `ISO31662Location`.
Example:
```

public class IndianStates : SubLocation
{
    public IndianStates(int id, string code, string name, ISO31662Location parentLocation)
    {
    }

    public static IndianStates AP = new(1, nameof(AP), "Andhra Pradesh", Countries.IN);
    public static IndianStates AR = new(2, nameof(AR), "Arunachal Pradesh", Countries.IN);

    //...etc
}

optionsBuilder.ConfigureTarget(x => x.StateOrProvince)
    .AddSourceMatchScenario(c => c.IsStateOrProvince<IndianStates>()
        && c.HasSourceProperty(p => p.StateOrProvince()))
    .SetValueParse(x => x.ParseLocation<Country>())
```

#### Finalize Configuration

```
var addressSanitizerOptions = optionsBuilder.Build();
services.AddScoped<AddressSanitizer>(s => new AddressSanitizer(addressSanitizerOptions));

```

---

### Sanitizing Addresses
Here's an example of an address sanitizing operation.
```
public class SanitizableAddress : ISanitizableAddress
{
    string? HouseNumber { get; set; }   
    string? StreetDirectionPrefix { get; set; }
    string Street { get; set; }
    string? StreetDirectionSuffix { get; set; }
    string? Unit { get; set; }
    string? Building { get; set; }
    string? Floor { get; set; }
    string City { get; set; }
    string StateOrProvince { get; set; }
    string PostalCode { get; set; }
    string Country { get; set; }
}

var sanitizableAddress = new SanitizableAddress 
{
    HouseNumber = "2002",
    StreetDirectionPrefix = "southwest",
    Street = "ranger way",
    City = "Jellystone Park",
    StateOrProvince = "wy",
    PostalCode = "12345-2002"
}

var sanitizeResult = addressSanitizer.TrySanitize(sanitizableAddress, out SanitizedAddress? sanitizedAddress);

```

If the address was sanitized successfully, the `sanitizedAddress` output argument will have a value.
Additionally, the method returns a `SanitizerResult` class which contains valuable diagnostic information.

```
public bool Success { get; }
public string? ErrorMessage { get; }
public Dictionary<string, TargetMatchResult> TargetValueMatchResults { get; }
```

