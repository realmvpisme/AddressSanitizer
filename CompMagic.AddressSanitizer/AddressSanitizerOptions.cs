using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Enums;

namespace CompMagic.AddressSanitizer;

public class AddressSanitizerOptions<TSanitizedAddress>
    where TSanitizedAddress : ISanitizedAddress
{
    public AddressSanitizerOptions()
    {
        if (!TargetMatchScenarios.Any()) createDefaultTargetMatchScenarios();

        if (!TargetValueMarkers.Any()) createDefaultValueMarkers();
    }

    public Dictionary<string, List<string>> TargetValueMarkers { get; init; } = new();
    public Regex ValidCharacterExpression { get; init; } = new("[0-9a-zA-Z\\s]|-|\\s+&|/");

    public List<ITargetMatchScenario> TargetMatchScenarios { get; init; } = [];

    public TargetConfigurationBuilder ConfigureTarget<TSanitizedKey>(
        Expression<Func<TSanitizedAddress, TSanitizedKey>> targetPropertyExpression)
    {
        return new TargetConfigurationBuilder(targetPropertyExpression.GetMemberName(), buildMatchScenarios);
    }

    public void AddValueMarker<TKey>(Expression<Func<TSanitizedAddress, TKey>> targetPropertyExpression,
        string valueMarker)
    {
        if (string.IsNullOrEmpty(valueMarker)) throw new ArgumentNullException(nameof(valueMarker));

        var markerExists = TargetValueMarkers.Any(x =>
            x.Key.Equals(targetPropertyExpression.GetMemberName()) && x.Value.Any(y => y.Equals(valueMarker)));

        if (markerExists) return;

        if (TargetValueMarkers.ContainsKey(targetPropertyExpression.GetMemberName()))
            TargetValueMarkers[targetPropertyExpression.GetMemberName()].Add(valueMarker);
        else
            TargetValueMarkers.Add(targetPropertyExpression.GetMemberName(), [valueMarker]);
    }

    public List<string> GetValueMarkers<TKey>(Expression<Func<TSanitizedAddress, TKey>> targetPropertyExpression)
    {
        var valueMarkers = TargetValueMarkers.Where(x => x.Key.Equals(targetPropertyExpression.GetMemberName()))
            .SelectMany(x => x.Value);
        return valueMarkers.ToList();
    }


    private void buildMatchScenarios(List<ITargetMatchScenario> targetMatchScenarios)
    {
        TargetMatchScenarios.AddRange(targetMatchScenarios);
    }

    private void createDefaultTargetMatchScenarios()
    {
        /*What's happening here?

         There are no universal address format standards. There is also a significant possibility that the source data is full of errors, even from reputable sources.
        We can't afford to have errors in our address data. The way we're handling this is by creating possible match scenarios for each target address property. If no match scenarios are successfully applied, the entire address will fail to parse with an error.
        These are just the default scenarios but should cover a wide range of address formats.

         TOUCH THIS AT YOUR OWN PERIL. Unit test thoroughly!*/


        ConfigureTarget(x => x.ZipCode)
            .AddSourceMatchScenario<int>(c => c.HasRegexMatch(new Regex("^[0-9]{5}$"))
                                              && c.HasSourcePropertyName(p => p.ZipCode)
                                              && c.HasIntegerMatch(5))
            .SetValueParser(c => c.ParseInteger())
            .AddSourceMatchScenario<int>(c => c.HasRegexMatch(new Regex("^[0-9]{5}(?=-)"))
                                              && c.HasSourcePropertyName(p => p.ZipCode))
            .SetValueParser(c => int.Parse(Regex.Match(c.Value, "^[0-9]{5}(?=-)").Value))
            .Build();


        ConfigureTarget(x => x.CountryCode)
            .AddSourceMatchScenario<Country>(c => c.IsEnum<Country>()
                                                  && c.HasSourcePropertyName(p => p.Country))
            .SetValueParser(x => x.ParseEnum<Country>())
            .AddSourceMatchScenario<Country>((c, a) => c.IsMultiComponentEnum<Country>(a)
                                                       && c.HasSourcePropertyName(p => p.Country))
            .SetValueParser((c, a) => c.ParseMultiComponentEnum<Country>(a))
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
            .AddSourceMatchScenario<string>((c, a) =>
                c.IsStreetSuffix()
                && c.HasSourcePropertyName(x => x.Street)
                && !c.PreviousComponent.Value.ToUpper().Equals("COUNTY")
                && !c.PreviousComponent.Value.ToUpper().Equals("STATE")
            )
            .SetValueParser((c, a) => c.ParseStreetSuffix())
            .Build();

        ConfigureTarget(x => x.StreetDirectionPrefix)
            .AddSourceMatchScenario<Direction?>((c, a) => c.IsMultiPartStreetDirection(a)
                                                          && c.HasSourcePropertyName(p => p.StreetDirectionPrefix))
            .SetValueParser((c, a) => a.ParseDirection())
            .AddSourceMatchScenario<Direction?>((c, a) => c.IsMultiPartStreetDirection(a)
                                                          && c.HasSourcePropertyName(p => p.Street)
                                                          && !c.NextComponent.IsStreetSuffix())
            .SetValueParser((c, a) => a.ParseDirection())
            .AddSourceMatchScenario<Direction?>(c =>
                c.IsStreetDirection()
                && c.HasSourcePropertyName(p => p.StreetDirectionPrefix))
            .SetValueParser(x => x.ParseDirection())
            .AddSourceMatchScenario<Direction?>(c =>
                c.IsStreetDirection()
                && c.HasSourcePropertyName(p => p.Street)
                && !c.NextComponent.IsStreetSuffix())
            .SetValueParser(x => x.ParseDirection())
            .Build();


        ConfigureTarget(x => x.StreetDirectionSuffix)
            .AddSourceMatchScenario<Direction?>(c => c.HasSourcePropertyName(p => p.StreetDirectionSuffix)
                                                     && c.IsStreetDirection())
            .SetValueParser(c => c.ParseDirection())
            .AddSourceMatchScenario<Direction?>(c => c.HasSourcePropertyName(p => p.Street)
                                                     && c.IsStreetDirection()
                                                     && !c.NextComponent.IsStreetSuffix())
            .SetValueParser(x => x.ParseDirection())
            .AddSourceMatchScenario<Direction?>((c, a) =>
                c.HasSourcePropertyName(p => p.StreetDirectionSuffix)
                && c.IsMultiPartStreetDirection(a))
            .SetValueParser((c, a) => a.ParseDirection())
            .AddSourceMatchScenario<Direction?>((c, a) => c.HasSourcePropertyName(p => p.Street)
                                                          && c.IsMultiPartStreetDirection(a)
                                                          && !c.NextComponent.IsStreetSuffix())
            .SetValueParser((c, a) => a.ParseDirection())
            .Build();

        ConfigureTarget(x => x.HouseNumber)
            .AddSourceMatchScenario<string>((c, a) =>
                c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[0-9]+$"), new("^\\d+\\/\\d+$") })
                && c.HasSourcePropertyName(p => p.HouseNumber))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario<string>((c, a) =>
                c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[0-9]+$"), new("^\\d+\\/\\d+$") })
                && c.HasSourcePropertyName(p => p.Street))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario<string>((c, a) =>
                c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[0-9]+$"), new("^[A-Z]{1}$") })
                && c.HasSourcePropertyName(p => p.HouseNumber))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario<string>((c, a) =>
                c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[0-9]+$"), new("^[A-Z]{1}$") })
                && c.HasSourcePropertyName(p => p.Street))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario<string>(c => c.HasRegexMatch(new Regex("^[0-9]+$"))
                                                 && c.HasSourcePropertyName(p => p.HouseNumber))
            .SetValueParser(x => x.Value.ToString())

            .AddSourceMatchScenario<string>((c, a) => c.HasRegexMatch(new Regex("^[0-9]+$"))
                                                      && c.HasSourcePropertyName(p => p.Street)
                                                      && a.First(x => x.HasSourcePropertyName(p => p.Street)).Equals(c))
            .SetValueParser((c, a) => c.Value.ToString())

            .AddSourceMatchScenario<string>((c, a) =>
                c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[0-9]$"), new("&") })
                && c.HasSourcePropertyName(p => p.HouseNumber))
            .SetValueParser((c, a) => a.First().Value)

            //ToDo: This is to accomodate certain rural addresses in Arkansas. There are certainly other scenarios in which this could occur. Need to refactor this to be configurable via AddressSanitizerOptions.
            .AddSourceMatchScenario<string>((c, a) =>
                (c.HasSourcePropertyName(p => p.HouseNumber) || c.HasSourcePropertyName(p => p.Street))
                                                      && c.HasSequentialRegexMatches(p => p.Value, a, new List<Regex> { new("^BOX$"), new("^[0-9]+$") }))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario<string>((c, a) => c.HasRegexMatch(new Regex("^[A-Za-z]{1}[0-9]+$"))
                                                      && c.HasSourcePropertyName(p => p.HouseNumber))
            .SetValueParser((c, a) => c.Value.ToString())

            .AddSourceMatchScenario<string>((c, a) => c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[A-Za-z]{1}[0-9]+$"), new("[A-Za-z]{1}") })
                                                      && c.HasSourcePropertyName(p => p.Street)
                                                      && c.HasComponentIndex(0))
            .SetValueParser((c, a) => c.Value)

            //Example House Number: "W266N2150". There are lots of rural addresses in Wisconsin with this house number format.
            .AddSourceMatchScenario<string>((c, a) => c.HasSourcePropertyName(p => p.HouseNumber)
            && c.HasRegexMatch(new Regex("^[A-Za-z]+\\d+[A-Za-z]+\\d+$")))
            .SetValueParser((c, a) => c.Value)

            .AddSourceMatchScenario<string>((c, a) => c.HasSourcePropertyName(p => p.Street)
                                                      && c.HasComponentIndex(0)
                                                      && c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[A-Za-z]+\\d+[A-Za-z]+\\d+$"), new("^[A-Za-z]{1}") }))
            .SetValueParser((c, a) => c.Value)
            .Build();

        ConfigureTarget(x => x.Floor)
            .AddSourceMatchScenario<int?>((c, a) => c.HasSourcePropertyName(p => p.Floor)
                                                    && c.HasRegexMatch(new Regex("[0-9]+"))
                                                    && !c.IsNextComponentValueMarker(a,
                                                        GetValueMarkers(v => v.Building))
                                                    && !c.IsPreviousComponentValueMarker(a,
                                                        GetValueMarkers(v => v.Building))
                                                    && !c.IsNextComponentValueMarker(a, GetValueMarkers(v => v.Unit))
                                                    && !c.IsPreviousComponentValueMarker(a,
                                                        GetValueMarkers(v => v.Unit)))
            .SetValueParser((c, a) => c.ParseNullableInteger())

            .AddSourceMatchScenario<int?>((c, a) => c.HasSourcePropertyName(p => p.Building)
                                                    && c.HasRegexMatch(new Regex("[0-9]+"))
                                                    && !c.IsValueMarker(GetValueMarkers(v => v.Building))
                                                    && !c.IsValueMarker(GetValueMarkers(v => v.Unit))
                                                    && (c.IsNextComponentValueMarker(a,
                                                            GetValueMarkers(v => v.Floor)) ||
                                                        c.IsPreviousComponentValueMarker(a,
                                                            GetValueMarkers(v => v.Floor))))
            .SetValueParser((c, a) => c.ParseNullableInteger())

            .AddSourceMatchScenario<int?>((c, a) =>
                c.HasSourcePropertyName(x => x.Unit)
                && (c.IsNextComponentValueMarker(a, GetValueMarkers(x => x.Floor))
                    || c.IsPreviousComponentValueMarker(a, GetValueMarkers(x => x.Floor)))
                && c.HasRegexMatch(new Regex("[0-9]+")))
            .SetValueParser((c, a) => c.ParseNullableInteger())

            .AddSourceMatchScenario<int?>((c, a) =>
                (c.HasSourcePropertyName(p => p.Floor) || c.HasSourcePropertyName(p => p.Unit) ||
                 c.HasSourcePropertyName(p => p.Building))
                && c.HasRegexMatch(new Regex($"{GetValueMarkerLookbehindRegex(x => x.Floor)}[0-9]+")))
            .SetValueParser((c, a) => c.ParseNullableInteger())
            .Build();

        ConfigureTarget(x => x.Building)
            .AddSourceMatchScenario<string?>((c, a) => c.HasSourcePropertyName(x => x.Building)
                                                       && c.HasRegexMatch(new Regex("[A-Z0-9]+"))
                                                       && !c.IsValueMarker(GetValueMarkers(x => x.Unit))
                                                       && !c.IsValueMarker(GetValueMarkers(x => x.Floor))
                                                       && !c.IsNextComponentValueMarker(a, GetValueMarkers(x => x.Unit))
                                                       && !c.IsNextComponentValueMarker(a,
                                                           GetValueMarkers(x => x.Floor))
                                                       && !c.IsPreviousComponentValueMarker(a,
                                                           GetValueMarkers(x => x.Unit))
                                                       && !c.IsPreviousComponentValueMarker(a,
                                                           GetValueMarkers(x => x.Floor)))
            .SetValueParser((c, a) => c.Value.ToString())

            .AddSourceMatchScenario<string?>((c, a) => c.HasSourcePropertyName(x => x.Unit)
                                                       && !c.IsValueMarker(GetValueMarkers(x => x.Unit))
                                                       && !c.IsValueMarker(GetValueMarkers(x => x.Floor))
                                                       && (c.IsNextComponentValueMarker(a,
                                                               GetValueMarkers(v => v.Building))
                                                           || c.IsPreviousComponentValueMarker(a,
                                                               GetValueMarkers(v => v.Building))))
            .SetValueParser((c, a) => c.Value.ToString())
            .Build();

        ConfigureTarget(x => x.Unit)
            .AddSourceMatchScenario<string?>((c, a) =>
                                                        c.HasSourcePropertyName(p => p.Unit)
                                                      && !c.IsValueInSourceProperty(p => p.ZipCode, a)
                                                      && !c.IsValueInSourceProperty(p => p.City, a)
                                                      && !c.IsValueInSourceProperty(p => p.State, a)
                                                      && !c.IsEnum<Country>(true)
                                                      && !c.IsEnum<State>(true)
                                                      && !c.IsMultiComponentEnum<Country>(a)
                                                      && !c.IsMultiComponentEnum<State>(a)
                                                        && !c.IsValueMarker(GetValueMarkers(x => x.Floor))
                                                        && !c.IsValueMarker(GetValueMarkers(x => x.Building))
                                                        && (c.IsValueMarker(GetValueMarkers(x => x.Unit)) || c.PreviousComponent.IsValueMarker(GetValueMarkers(x => x.Unit))))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))


            .AddSourceMatchScenario<string?>((c, a) => (c.HasSourcePropertyName(p => p.Building)
                                                        || c.HasSourcePropertyName(p => p.Floor)
                                                        || c.HasSourcePropertyName(p => p.Street)) &&
                                                       (c.IsNextComponentValueMarker(a, GetValueMarkers(v => v.Unit)) ||
                                                        (c.IsValueMarker(GetValueMarkers(v => v.Unit))
                                                         && !c.IsValueInSourceProperty(p => p.ZipCode, a)
                                                         && !c.IsValueInSourceProperty(p => p.City, a)
                                                         && !c.IsValueInSourceProperty(p => p.State, a)
                                                         && !c.IsEnum<Country>(true)
                                                         && !c.IsEnum<State>(true)
                                                         && !c.IsMultiComponentEnum<Country>(a)
                                                         && !c.IsMultiComponentEnum<State>(a))))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario<string?>((c, a) => c.HasSourcePropertyName(x => x.Unit)
                                                       && (c.HasRegexMatch(new Regex("^[0-9A-Z]+$")) ||
                                                           c.IsValueMarker(GetValueMarkers(v => v.Unit)))
                                                       && !c.IsValueMarker(GetValueMarkers(x => x.Building))
                                                       && !c.IsValueMarker(GetValueMarkers(x => x.Floor))
                                                       && !c.IsValueInSourceProperty(p => p.ZipCode, a)
                                                       && !c.IsValueInSourceProperty(p => p.City, a)
                                                       && !c.IsValueInSourceProperty(p => p.State, a)
                                                       && !c.IsEnum<Country>()
                                                       && !c.IsEnum<State>()
                                                       && !c.IsMultiComponentEnum<Country>(a)
                                                       && !c.IsMultiComponentEnum<State>(a))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario<string?>((c, a) => c.HasSourcePropertyName(x => x.Unit)
                                                       && c.HasRegexMatch(new Regex("^[0-9A-Z-]+$"))
                                                       && !c.IsValueMarker(GetValueMarkers(x => x.Unit))
                                                       && !c.IsValueMarker(GetValueMarkers(x => x.Building))
                                                       && !c.IsValueMarker(GetValueMarkers(x => x.Floor))
                                                       && !c.IsValueInSourceProperty(p => p.ZipCode, a)
                                                       && !c.IsValueInSourceProperty(p => p.City, a)
                                                       && !c.IsValueInSourceProperty(p => p.State, a)
                                                       && !c.IsEnum<Country>(true)
                                                       && !c.IsEnum<State>(true)
                                                       && !c.IsMultiComponentEnum<Country>(a)
                                                       && !c.IsMultiComponentEnum<State>(a))
            .SetValueParser((c, a) => c.Value)
            .Build();

        ConfigureTarget(x => x.Street)

            .AddSourceMatchScenario<string>((c, a) =>
                c.HasSourcePropertyName(p => p.Street)
            && !c.IsValueInSourceProperty(x => x.HouseNumber, a)
                && !c.IsValueInSourceProperty(p => p.Unit, a))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario<string>((c, a) => c.HasSourcePropertyName(p => p.Street)
                                                      && c.HasSequentialRegexMatches(p => p.Value, a, new List<Regex> { new("^[A-Za-z]{1}[0-9]+$"), new("^[A-Z]{1}") })
                                                      && c.HasComponentIndex(1)
                                                      && !c.IsValueInSourceProperty(p => p.HouseNumber, a)
                                                      && !c.IsValueInSourceProperty(p => p.Unit, a))
            .SetValueParser((c, a) => c.Value.ToString())

            .AddSourceMatchScenario<string>((c, a) => c.HasSourcePropertyName(p => p.Street)
                                                      && c.HasRegexMatch(new("^[A-Za-z]{1}$"))
                                                      && c.NextComponent.IsStreetSuffix()
                                                      && !c.IsValueInSourceProperty(p => p.HouseNumber, a)
                                                      && !c.IsValueInSourceProperty(p => p.Unit, a))
            .SetValueParser((c, a) => c.Value.ToString())

            .Build();
    }

    public string GetValueMarkerLookbehindRegex<TKey>(
        Expression<Func<TSanitizedAddress, TKey>> targetPropertyExpression)
    {
        var valueMarkers = GetValueMarkers(targetPropertyExpression);

        if (valueMarkers.Count == 0)
            throw new AddressSanitizerException(
                $"Executing {nameof(GetValueMarkerLookbehindRegex)} failed. No value markers are set for property {targetPropertyExpression.GetMemberName()}.");

        var stringBuilder = new StringBuilder("(?<=");
        foreach (var valueMarker in valueMarkers)
        {
            stringBuilder.Append(valueMarker);
            if (valueMarker != valueMarkers.Last()) stringBuilder.Append("|");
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