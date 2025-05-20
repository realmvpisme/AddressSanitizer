using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;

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
            .AddSourceMatchScenario<string>((c, a) => c.HasRegexMatch(new Regex("^[A-Z]+$"))
                                                       && c.HasSourcePropertyName(p => p.City))
            .SetValueParser((c, a) => string.Join(" ", a.Select(v => v.Value)))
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
            .AddSourceMatchScenario<int?>((c, a) => c.HasSourcePropertyName(p => p.Floor)
            && c.HasRegexMatch(new Regex("[0-9]+"))
            && !c.IsNextComponentValueMarker(a, GetValueMarkers(v => v.Building))
            && !c.IsPreviousComponentValueMarker(a, GetValueMarkers(v => v.Building))
            && !c.IsNextComponentValueMarker(a, GetValueMarkers(v => v.Unit))
            && !c.IsPreviousComponentValueMarker(a, GetValueMarkers(v => v.Unit)))
            .SetValueParser((c, a) => c.ParseInteger())

            .AddSourceMatchScenario<int?>((c, a) => c.HasSourcePropertyName(p => p.Building)
            && c.HasRegexMatch(new Regex("[0-9]+"))
            && !c.IsValueMarker(GetValueMarkers(v => v.Building))
            && !c.IsValueMarker(GetValueMarkers(v => v.Unit))
            && (c.IsNextComponentValueMarker(a, GetValueMarkers(v => v.Floor)) || c.IsPreviousComponentValueMarker(a, GetValueMarkers(v => v.Floor))))
            .SetValueParser((c, a) => c.ParseInteger())


            .AddSourceMatchScenario<int?>((c, a) =>
                c.HasSourcePropertyName(x => x.Unit)
                && c.IsNextComponentValueMarker(a, GetValueMarkers(x => x.Floor))
                || c.IsPreviousComponentValueMarker(a, GetValueMarkers(x => x.Floor))
                && c.HasRegexMatch(new Regex("[0-9]+")))
            .SetValueParser((c, a) => c.ParseInteger())

            .AddSourceMatchScenario<int?>((c, a) => (c.HasSourcePropertyName(p => p.Floor) || c.HasSourcePropertyName(p => p.Unit) || c.HasSourcePropertyName(p => p.Building))
            && c.HasRegexMatch(new Regex($"{GetValueMarkerLookbehindRegex(x => x.Floor)}[0-9]+")))
            .SetValueParser((c, a) => c.ParseNullableInteger())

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
            .SetValueParser((c, a) => c.Value.ToString())

            .AddSourceMatchScenario<string?>((c, a) => c.HasSourcePropertyName(x => x.Unit)
            && !c.IsValueMarker(GetValueMarkers(x => x.Unit))
            && !c.IsValueMarker(GetValueMarkers(x => x.Floor))
            && (c.IsNextComponentValueMarker(a, GetValueMarkers(v => v.Building)) 
                || c.IsPreviousComponentValueMarker(a, GetValueMarkers(v => v.Building))))
            .SetValueParser((c, a) => c.Value.ToString())
            .Build();

        ConfigureTarget(x => x.Unit)
            .AddSourceMatchScenario<string?>((c, a) => (c.HasSourcePropertyName(p => p.Building) 
                                                   || c.HasSourcePropertyName(p => p.Floor) 
                                                   || c.HasSourcePropertyName(p => p.Street)) && (c.IsNextComponentValueMarker(a, GetValueMarkers(v => v.Unit)) || c.IsValueMarker(GetValueMarkers(v => v.Unit))))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario<string?>((c, a) => c.HasSourcePropertyName(x => x.Unit)
                                                  && (c.HasRegexMatch(new Regex("^[0-9A-Z]+$")) || c.IsValueMarker(GetValueMarkers(v => v.Unit)))
                                                  && !c.IsValueMarker(GetValueMarkers(x => x.Building))
                                                  && !c.IsValueMarker(GetValueMarkers(x => x.Floor)))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario<string?>(c => c.HasSourcePropertyName(x => x.Unit)
            && c.HasRegexMatch(new Regex("^[0-9A-Z]+$"))
            && !c.IsValueMarker(GetValueMarkers(x => x.Unit)) 
            && !c.IsValueMarker(GetValueMarkers(x => x.Building)) 
            && !c.IsValueMarker(GetValueMarkers(x => x.Floor)))
            .SetValueParser(x => x.Value)
            .Build();

        ConfigureTarget(x => x.Street)
            .AddSourceMatchScenario<string>((c, a) => c.HasSourcePropertyName(p => p.Street))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))
            .Build();
    }

    public string GetValueMarkerLookbehindRegex<TKey>(Expression<Func<TSanitizedAddress, TKey>> targetPropertyExpression)
    {
        var valueMarkers = GetValueMarkers(targetPropertyExpression);

        if (valueMarkers.Count == 0)
        {
            throw new AddressSanitizerException(
                $"Executing {nameof(GetValueMarkerLookbehindRegex)} failed. No value markers are set for property {targetPropertyExpression.GetMemberName()}.");
        }

        var stringBuilder = new StringBuilder("(?<=");
        foreach (var valueMarker in valueMarkers)
        {
            stringBuilder.Append(valueMarker);
            if (valueMarker != valueMarkers.Last())
            {
                stringBuilder.Append("|");
            }
        }

        stringBuilder.Append(")");
        return stringBuilder.ToString();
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