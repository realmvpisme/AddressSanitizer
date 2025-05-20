using System.Collections.Immutable;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Components;

namespace CompMagic.AddressSanitizer;

public class AddressSanitizerOptions<TSanitizedAddress>
where TSanitizedAddress : ISanitizedAddress
{
    public Dictionary<string, List<string>> TargetValueMarkers { get; init; } = new();
    public Regex ValidCharacterExpression { get; init; } =  new("[0-9a-zA-Z\\s]|-|\\s+&|/");

    public List<ITargetMatchScenario> TargetMatchScenarios { get; init; } = [];
    public AddressSanitizerOptions()
    {
        if (!TargetMatchScenarios.Any())
        {
            createDefaultTargetMatchScenarios();
        }

        if (!TargetValueMarkers.Any())
        {
            createDefaultValueMarkers();
        }
    }

    public TargetConfigurationBuilder ConfigureTarget<TSanitizedKey>(
        Expression<Func<TSanitizedAddress, TSanitizedKey>> targetPropertyExpression) =>
        new(targetPropertyExpression.GetMemberName(), buildMatchScenarios);

    public void AddValueMarker<TKey>(Expression<Func<TSanitizedAddress, TKey>> targetPropertyExpression,
        string valueMarker)
    {
        if (string.IsNullOrEmpty(valueMarker)) throw new ArgumentNullException(nameof(valueMarker));

        var markerExists = TargetValueMarkers.Any(x =>
            x.Key.Equals(targetPropertyExpression.GetMemberName()) && x.Value.Any(y => y.Equals(valueMarker)));

        if (markerExists)
        {
            return;
        }

        if (TargetValueMarkers.ContainsKey(targetPropertyExpression.GetMemberName()))
        {
            TargetValueMarkers[targetPropertyExpression.GetMemberName()].Add(valueMarker);
        }
        else
        {
            TargetValueMarkers.Add(targetPropertyExpression.GetMemberName(), [valueMarker]);
        }
    }

    public List<string> GetValueMarkers<TKey>(Expression<Func<TSanitizedAddress, TKey>> targetPropertyExpression)
    {
        var valueMarkers = TargetValueMarkers.Where(x => x.Key.Equals(targetPropertyExpression.GetMemberName()))
            .SelectMany(x => x.Value);
        return valueMarkers.ToList();
    }


    private void buildMatchScenarios(List<ITargetMatchScenario> targetMatchScenarios) =>
        TargetMatchScenarios.AddRange(targetMatchScenarios);

    private void createDefaultTargetMatchScenarios()
    {

        ConfigureTarget(x => x.ZipCode)
            .AddSourceMatchScenario<int>(c => c.HasRegexMatch(new Regex("^[0-9]{5}$")) 
                                         && c.HasSourcePropertyName(p => p.ZipCode) 
                                            && c.HasIntegerMatch(5))
            .SetValueParser(c => c.ParseInteger())
            .Build();


        ConfigureTarget(x => x.CountryCode)
            .AddSourceMatchScenario<Country>(c => c.IsEnum<Country>()
            && !c.HasSourcePropertyName(p => p.State))
            .SetValueParser(x => x.ParseEnum<Country>())
            
            .AddSourceMatchScenario<Country>((c,a) => c.IsMultiComponentEnum<Country>(a))
            .SetValueParser((c,a) => c.ParseMultiComponentEnum<Country>(a))
            .Build();

        ConfigureTarget(x => x.StateCode)
            .AddSourceMatchScenario<State>(x => x.IsEnum<State>()
                && x.HasSourcePropertyName(p => p.State))
            .SetValueParser(x => x.ParseEnum<State>())
            .Build();

        ConfigureTarget(x => x.City)
            .AddSourceMatchScenario<string>(c => c.HasRegexMatch(new Regex("^[A-Z]+\\s*[A-Z]*\\s*[A-Z]*"))
                                                       && c.HasSourcePropertyName(p => p.City))
            .SetValueParser(x => x.Value.ToString())
            .Build();

        ConfigureTarget(x => x.StreetSuffix)
            .AddSourceMatchScenario<string>((c, a) => c.IsStreetSuffix() 
                                                            && c.HasSourcePropertyName(x => x.Street)
            && c.IsAtSourcePropertyEnd(a, p => p.Street))
            .SetValueParser((c, a) => c.ParseStreetSuffix())
            .Build();

        ConfigureTarget(x => x.StreetDirectionPrefix)
            .AddSourceMatchScenario<Direction?>(c => 
                c.IsStreetDirection() 
                && c.HasSourcePropertyName(p => p.StreetDirectionPrefix))
            .SetValueParser(x => x.ParseDirection())

            .AddSourceMatchScenario<Direction?>(c =>
                c.IsStreetDirection()
                && c.HasSourcePropertyName(p => p.Street))
            .SetValueParser(x => x.ParseDirection())

            .AddSourceMatchScenario<Direction?>((c, a) => c.IsMultiPartStreetDirection(a)
            && c.HasSourcePropertyName(p => p.StreetDirectionPrefix))
            .SetValueParser((c, a) => a.ParseDirection())

            .AddSourceMatchScenario<Direction?>((c, a) => c.IsMultiPartStreetDirection(a)
            && c.HasSourcePropertyName(p => p.Street))
            .SetValueParser((c, a) => a.ParseDirection())
            .Build();


        ConfigureTarget(x => x.StreetDirectionSuffix)
            .AddSourceMatchScenario<Direction?>(c => c.HasSourcePropertyName(p => p.StreetDirectionSuffix)
            && c.IsStreetDirection())
            .SetValueParser(c => c.ParseDirection())

            .AddSourceMatchScenario<Direction?>(c => c.HasSourcePropertyName(p => p.Street)
            && c.IsStreetDirection())
            .SetValueParser(x => x.ParseDirection())

            .AddSourceMatchScenario<Direction?>((c, a) => 
                c.HasSourcePropertyName(p => p.StreetDirectionSuffix)
            && c.IsMultiPartStreetDirection(a))
            .SetValueParser((c, a) => a.ParseDirection())

            .AddSourceMatchScenario<Direction?>((c, a) => c.HasSourcePropertyName(p => p.Street)
            && c.IsMultiPartStreetDirection(a))
            .SetValueParser((c, a) => a.ParseDirection())
            .Build();

        ConfigureTarget(x => x.HouseNumber)
            .AddSourceMatchScenario<string>((c, a) => c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[0-9]+$"), new("\\d+\\/\\d+") }) 
            && (c.HasSourcePropertyName(p => p.HouseNumber) || c.HasSourcePropertyName(p => p.Street)))
            .SetValueParser((c, a) => a.ParseSequentialRegexMatch(new List<Regex> { new("^[0-9]+$"), new("\\d+\\/\\d+") }))

            .AddSourceMatchScenario<string>((c, a) => c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[0-9]+$"), new("^[A-Z]{1}$") })
            && (c.HasSourcePropertyName(p => p.HouseNumber) || c.HasSourcePropertyName(p => p.Street)))
            .SetValueParser((c, a) => a.ParseSequentialRegexMatch(new List<Regex> { new("^[0-9]+$"), new("^[A-Z]{1}$") }))
            
            .AddSourceMatchScenario<string>(c => c.HasRegexMatch(new Regex("^[0-9]+$"))
                                                       && c.HasSourcePropertyName(p => p.HouseNumber))
            .SetValueParser(x => x.Value.ToString())
            .Build();

        ConfigureTarget(x => x.Floor)
            .AddSourceMatchScenario<int?>((c, a) =>
                c.HasSourcePropertyName(x => x.Unit)
                && c.IsNextComponentValueMarker(a, GetValueMarkers(x => x.Floor))
                || c.IsPreviousComponentValueMarker(a, GetValueMarkers(x => x.Floor))
                && c.HasRegexMatch(new Regex("[0-9]+")))
            .SetValueParser((c, a) => c.ParseInteger())
            .Build();

        ConfigureTarget(x => x.Building)
            .AddSourceMatchScenario<string?>((c, a) => c.HasSourcePropertyName(x => x.Building)
                                                             && c.HasRegexMatch(new Regex("[A-Z0-9]+"))
                                                        && !c.IsValueMarker(GetValueMarkers(x => x.Unit)) 
                                                        && !c.IsValueMarker(GetValueMarkers(x => x.Floor))
                                                        && !c.IsNextComponentValueMarker(a, GetValueMarkers(x => x.Unit))
                                                        && !c.IsNextComponentValueMarker(a, GetValueMarkers(x => x.Floor))
                                                        && !c.IsPreviousComponentValueMarker(a, GetValueMarkers(x => x.Unit))
                                                        && !c.IsPreviousComponentValueMarker(a, GetValueMarkers(x => x.Floor)))
            .SetValueParser((c, a) => c.Value)
            .Build();

        ConfigureTarget(x => x.Unit)
            .AddSourceMatchScenario<string?>(c => c.HasSourcePropertyName(x => x.Unit)
            && !c.IsValueMarker(GetValueMarkers(x => x.Unit)) && !c.IsValueMarker(GetValueMarkers(x => x.Building)) && !c.IsValueMarker(GetValueMarkers(x => x.Floor)))
            .SetValueParser(x => x.Value)
            .Build();

        ConfigureTarget(x => x.Street)
            .AddSourceMatchScenario<string>((c, a) => c.HasSourcePropertyName(p => p.Street))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))
            .Build();
    }


    private void createDefaultValueMarkers()
    {
        AddValueMarker(x => x.Building, "BUILDING");
        AddValueMarker(x => x.Building, "BLDG");
        AddValueMarker(x => x.Building, "BLG");

        AddValueMarker(x => x.Floor, "FLOOR");
        AddValueMarker(x => x.Floor, "FLR");
        AddValueMarker(x => x.Floor, "FL");
        
        AddValueMarker(x => x.Unit, "UNIT");
        AddValueMarker(x => x.Unit, "#");
        AddValueMarker(x => x.Unit, "APT");
        AddValueMarker(x => x.Unit, "APARTMENT");
        AddValueMarker(X => X.Unit, "SUITE");
        AddValueMarker(x => x.Unit, "STE");
    }
}