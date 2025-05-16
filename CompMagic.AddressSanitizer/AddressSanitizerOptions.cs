using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace CompMagic.AddressSanitizer;

public class AddressSanitizerOptions<TSanitizedAddress>
where TSanitizedAddress : ISanitizedAddress
{
    public Dictionary<string, List<string>> TargetValueMarkers { get; init; } = new();
    public Regex ValidCharacterExpression { get; set; } =  new("[0-9a-zA-Z\\s]|-|\\s+&|/");

    public List<ITargetMatchScenario> TargetMatchScenarios { get; init; } = [];
    public AddressSanitizerOptions()
    {
        createDefaultTargetMatchScenarios();
        TargetValueMarkers = createDefaultValueMarkers();
    }

    public TargetConfigurationBuilder ConfigureTarget<TSanitizedKey>(
        Expression<Func<TSanitizedAddress, TSanitizedKey>> targetPropertyExpression) =>
        new(targetPropertyExpression.GetMemberName(), buildMatchScenarios);



    private void buildMatchScenarios(List<ITargetMatchScenario> targetMatchScenarios) =>
        TargetMatchScenarios.AddRange(targetMatchScenarios);

    private void createDefaultTargetMatchScenarios()
    {

        ConfigureTarget(x => x.ZipCode)
            .AddSingleSourceMatchScenario<int>(c => c.HasRegexMatch(new Regex("^[0-9]{5}$")) 
                                         && c.HasSourcePropertyName(p => p.ZipCode) 
                                            && c.HasIntegerMatch(5))
            .SetValueParser(c => c.ParseInteger())
            .Build();


        ConfigureTarget(x => x.CountryCode)
            .AddSingleSourceMatchScenario<Country>(c => c.IsEnum<Country>()
            && !c.HasSourcePropertyName(p => p.State))
            .SetValueParser(x => x.ParseEnum<Country>())
            .AddMultipleSourceMatchScenario<Country>(c => c.HasMultipartEnum<Country>())
            .SetValueParser(x => x.ParseMultiPartEnum<Country>())
            .Build();

        ConfigureTarget(x => x.StateCode)
            .AddSingleSourceMatchScenario<State>(x => x.IsEnum<State>()
                && x.HasSourcePropertyName(p => p.State))
            .SetValueParser(x => x.ParseEnum<State>())
            .Build();

        ConfigureTarget(x => x.StreetSuffix)
            .AddSingleSourceMatchScenario<string>((c, a) => c.IsStreetSuffix() 
                                                            && c.HasSourcePropertyName(x => x.Street)
            && c.IsAtSourcePropertyEnd(a, p => p.Street))
            .SetValueParser(x => x.ParseStreetSuffix())
            .Build();

        ConfigureTarget(x => x.StreetDirectionPrefix)
            .AddMultipleSourceMatchScenario<StreetDirection?>(c => c.IsMultiPartStreetDirection())
            .SetValueParser(x => x.ParseMultiPartStreetDirection())
            .AddSingleSourceMatchScenario<StreetDirection?>((c, a) => c.IsEnum<StreetDirection>()
                                                                      && c.HasSourcePropertyName(p =>
                                                                          p.StreetDirectionPrefix))
            .SetValueParser(x => x.ParseEnum<StreetDirection>())
            .AddSingleSourceMatchScenario<StreetDirection?>((c, a) => c.IsEnum<StreetDirection>()
            && c.HasSourcePropertyName(p => p.Street)
            && c.IsFirstSubComponentIndexGreaterThanMedian(a.Where(x => 
                    x.HasSourcePropertyName(p => p.Street)).ToList()
            )).SetValueParser(x => x.ParseEnum<StreetDirection>())
            
            .Build();

        ConfigureTarget(x => x.StreetDirectionSuffix)
            .AddMultipleSourceMatchScenario<StreetDirection?>(c => c.IsMultiPartStreetDirection())
            .SetValueParser(x => x.ParseMultiPartStreetDirection())

            .AddSingleSourceMatchScenario<StreetDirection?>((c, a) => c.IsEnum<StreetDirection>()
                                                                      && c.HasSourcePropertyName(p =>
                                                                          p.StreetDirectionSuffix))
            .SetValueParser(x => x.ParseEnum<StreetDirection>())

            .AddSingleSourceMatchScenario<StreetDirection?>((c, a) => c.HasSourcePropertyName(y => y.Street)
                                                                      && !c.IsFirstSubComponentIndexGreaterThanMedian(
                                                                          a.Where(x =>
                                                                                  x.HasSourcePropertyName(p =>
                                                                                      p.Street))
                                                                              .ToList()) 
                                                                      && c.IsEnum<StreetDirection>())
            .SetValueParser(x =>
                x.ParseEnum<StreetDirection>())
            .Build();

        ConfigureTarget(x => x.City)
            .AddSingleSourceMatchScenario<string>(c => c.HasRegexMatch(new Regex("^[A-Z]+\\s*[A-Z]*\\s*[A-Z]*"))
            && c.HasSourcePropertyName(p => p.City))
            .SetValueParser(x => x.Value.ToString())
            .Build();


        ConfigureTarget(x => x.HouseNumber)
            .AddMultipleSourceMatchScenario<string>(c => 
                (c.HasSequentialRegexMatch(new List<Regex> {new("^[0-9]+$"), new("\\d+\\/\\d+")})))
            .SetValueParser(x => x.ParseSequentialRegexMatch(new List<Regex> { new("^[0-9]+$"), new("\\d+\\/\\d+")}))
            
            .AddMultipleSourceMatchScenario<string>(c => c.HasSequentialRegexMatch(new List<Regex> { new("^[0-9]+$"), new("[A-Z]{1}")}))
            .SetValueParser(x => x.ParseSequentialRegexMatch(new List<Regex> { new("^[0-9]+$"), new("[A-Z]{1}")}))

            .AddSingleSourceMatchScenario<string>(c => c.HasRegexMatch(new Regex("^[0-9]$+"))
                                                       && c.HasSourcePropertyName(p => p.HouseNumber))
            .SetValueParser(x => x.Value.ToString())
            .Build();
    }

    private Dictionary<string, List<string>> createDefaultValueMarkers()
    {
        var results = new Dictionary<string, List<string>>();
        results.Add(nameof(ISanitizedAddress.Building), ["BUILDING", "BLDG", "BLG"]);
        results.Add(nameof(ISanitizedAddress.Floor), ["FLOOR", "FLR", "FL"]);
        results.Add(nameof(ISanitizedAddress.Unit), ["UNIT", "APT", "#", "APARTMENT", "SUITE", "STE"]);

        return results;
    }
}