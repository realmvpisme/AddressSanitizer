using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Resources.StreetSuffixTranslations;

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
        new(targetPropertyExpression.GetMemberName(), buildMatchSCenarios);



    private void buildMatchSCenarios(List<ITargetMatchScenario> targetMatchScenarios) =>
        targetMatchScenarios.AddRange(targetMatchScenarios);

    private void createDefaultTargetMatchScenarios()
    {

        ConfigureTarget(x => x.ZipCode)
            .AddSingleSourceMatchScenario<int>(c => c.HasRegexMatch(new Regex("^[0-9]{5}$")) 
                                         && c.HasSourcePropertyName(p => p.ZipCode) 
                                            && c.HasIntegerMatch(5))
            .SetValueParser(c => c.ParseInteger())
            .Build();


        ConfigureTarget(x => x.CountryCode)
            .AddSingleSourceMatchScenario<Country>(c => c.IsEnum<Country>())
            .SetValueParser(x => x.ParseEnum<Country>())
            .AddMultipleSourceMatchScenario<Country>(c => c.HasMultipartEnum<Country>())
            .SetValueParser(x => x.ParseMultiPartEnum<Country>())
            .Build();

        ConfigureTarget(x => x.StateCode)
            .AddSingleSourceMatchScenario<State>(x => x.IsEnum<State>(
                && x.HasSourcePropertyName(p => p.State))
            .SetValueParser(x => x.ParseEnum<State>())
            .Build();

        ConfigureTarget(x => x.StreetSuffix)
            .AddSingleSourceMatchScenario<string>((c, a) => c.IsStreetSuffix()
            && c.IsAtSourcePropertyEnd(a, p => p.Street))
            .SetValueParser(x => x.ParseStreetSuffix())
            .Build();

        ConfigureTarget(x => x.StreetDirectionPrefix)
            .AddSingleSourceMatchScenario<StreetDirection?>((c, a) => c.IsEnum<StreetDirection>()
                                                                      && c.HasSourcePropertyName(p =>
                                                                          p.StreetDirectionPrefix)
                                                                      && c.IsFirstSubComponentIndexGreaterThanMedian(a))
            .SetValueParser(x => x.ParseEnum<StreetDirection>())
            .AddMultipleSourceMatchScenario<StreetDirection?>(c => c.IsMultiPartStreetDirection())
            .SetValueParser(x => x.ParseMultiPartStreetDirection())
            .Build();


        ConfigureTarget(x => x.City)
            .AddMultipleSourceMatchScenario<string>())

        #region City

        AddTargetMatchScenario(x => x.City, 2, c => c.HasRegexMatch(new Regex("^[A-Z]+\\s*[A-Z]*\\s*[A-Z]*")), true);
        AddTargetMatchScenario(x => x.City, 2, c => c.HasSourcePropertyName(x => x.City), true);
        #endregion
        
        AddTargetMatchScenario(x => x.StreetDirectionSuffix, 2, c => c.HasEnumMatch<StreetDirection>(), true);
        AddTargetMatchScenario(x => x.StreetDirectionSuffix, 2, c => c.HasSourcePropertyName(p => p.StreetDirectionSuffix), false);

        #endregion

        #region StreetDirectionPrefix
        AddTargetMatchScenario(x => x.StreetDirectionPrefix, 2, c => c.HasEnumMatch<StreetDirection>(), true);
        AddTargetMatchScenario(x => x.StreetDirectionSuffix, 2, c => c.HasSourcePropertyName(p => p.StreetDirectionPrefix), false);
        #endregion


        #region HouseNumber

        AddTargetMatchScenario(x => x.HouseNumber, 1, c => c.HasRegexMatch(new Regex("[0-9]+")), true);
        AddTargetMatchScenario(x => x.HouseNumber, 1, c => c.HasRegexMatch(new Regex("\\d+\\/\\d+")));

        #endregion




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