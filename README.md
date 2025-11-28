# CompMagic.AddressSanitizer
A .NET Core library for parsing and sanitizing street addresses.

## Getting Started

### Configuring Addresss Sanitizer

Create an instance of `AddressSanitizerOptionsBuilder`.
```
//Can be instantiated with or without default settings.

var optionsBuilder = AddressSanitizerOptionsBuilder.Initialize();

//or

var optionsBuilder = AddressSanitizerOptionsBuilder.InitializeWithDefaultSettings();

```

A regular expression indicating characters for all source properties that will be considered valid. Any invalid/non-matching characters will be converted to spaces.
```
optionsBuilder.SetValidCharacterExpression(new Regex("[0-9a-zA-Z\\s]|-|\\s+&|/"));
```

Set value markers for specific target properties. Value markers indicate a relationship with an adjacent source component.
```
optionsBuilder.AddValueMarker(x => x.Building, "BUILDING");
optionsBuilder.AddValueMarker(x => x.Building, "BLDG");
```

Configure target property matching
```
optionsBuilder.ConfigureTarget(x => x.StreetAddress)
 .AddSourceMatchScenario((c, a) =>
     c.HasSourcePropertyName(p => p.Street)
     && !c.IsValueInSourceProperty(x => x.HouseNumber, a)
     && !c.IsValueInSourceProperty(p => p.Unit, a))
 .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

```