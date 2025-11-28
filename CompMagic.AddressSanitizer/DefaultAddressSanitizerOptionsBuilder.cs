using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Extensions;
using System.Text.RegularExpressions;

namespace CompMagic.AddressSanitizer;

public sealed class DefaultAddressSanitizerOptionsBuilder : AddressSanitizerOptionsBuilder
{
    public DefaultAddressSanitizerOptionsBuilder()
    {
        createDefaultValueMarkers();

        createDefaultTargetMatchScenarios();
        SetValidCharacterExpression(new("[0-9a-zA-Z\\s]|-|\\s+&|/"));
    }

    private void createDefaultTargetMatchScenarios()
    {
        /*What's happening here?

         There are no universal address format standards. There is also a significant possibility that the source data is full of errors, even from reputable sources.
        The way we're handling this is by creating possible match scenarios for each target address property. If no match scenarios are successfully applied, the entire address will fail to parse with an error.
        These are just the default scenarios but should cover a wide range of address formats.

         TOUCH THIS AT YOUR OWN PERIL. Unit test thoroughly!*/

        #region ZipCode

        ConfigureTarget(x => x.ZipCode)
            .AddSourceMatchScenario(c => c.HasRegexMatch(new Regex("^[0-9]{5}$"))
                                         && c.HasSourcePropertyName(p => p.ZipCode)
                                         && c.HasIntegerMatch(5))
            .SetValueParser(c => c.ParseInteger())
            .AddSourceMatchScenario(c => c.HasRegexMatch(new Regex("^[0-9]{5}(?=-)"))
                                         && c.HasSourcePropertyName(p => p.ZipCode))
            .SetValueParser(c => int.Parse(Regex.Match(c.Value, "^[0-9]{5}(?=-)").Value))
            .Build();

        #endregion


        #region CountryCode

        ConfigureTarget(x => x.CountryCode)
            .AddSourceMatchScenario(c => c.IsEnum<Country>()
                                         && c.HasSourcePropertyName(p => p.Country))
            .SetValueParser(x => x.ParseEnum<Country>())
            .AddSourceMatchScenario((c, a) => c.IsMultiComponentEnum<Country>(a)
                                              && c.HasSourcePropertyName(p => p.Country))
            .SetValueParser((c, a) => c.ParseMultiComponentEnum<Country>(a))
            .Build();

        #endregion


        #region StateCode

        ConfigureTarget(x => x.StateCode)
            .AddSourceMatchScenario(x => x.IsEnum<State>()
                                         && x.HasSourcePropertyName(p => p.State))
            .SetValueParser(x => x.ParseEnum<State>())
            .Build();

        #endregion

        #region City

        ConfigureTarget(x => x.City)
            .AddSourceMatchScenario((c, a) => c.HasRegexMatch(new Regex("^[A-Z]+$"))
                                              && c.HasSourcePropertyName(p => p.City))
            .SetValueParser((c, a) => string.Join(" ", a.Select(v => v.Value)))
            .Build();

        #endregion


        #region StreetSuffix

        ConfigureTarget(x => x.StreetSuffix)
            .AddSourceMatchScenario((c, a) => c.IsStreetSuffix()
                                              && c.HasSourcePropertyName(x => x.Street)
                                              && c.IsAtSourcePropertyEnd(a, p => p.Street))
            .SetValueParser((c, a) => c.ParseStreetSuffix())
            .AddSourceMatchScenario((c, a) =>
                c.IsStreetSuffix()
                && c.HasSourcePropertyName(x => x.Street)
                && !c.PreviousComponent.ValueEquals("COUNTY")
                && !c.PreviousComponent.ValueEquals("STATE")
            )
            .SetValueParser((c, a) => c.ParseStreetSuffix())
            .Build();
        ConfigureTarget(x => x.StreetSuffix)
            .AddSourceMatchScenario((c, a) => c.IsStreetSuffix()
                                              && c.HasSourcePropertyName(x => x.Street)
                                              && c.IsAtSourcePropertyEnd(a, p => p.Street))
            .SetValueParser((c, a) => c.ParseStreetSuffix())
            .AddSourceMatchScenario((c, a) =>
                c.IsStreetSuffix()
                && c.HasSourcePropertyName(x => x.Street)
                && !c.PreviousComponent.ValueEquals("COUNTY")
                && !c.PreviousComponent.ValueEquals("STATE")
            )
            .SetValueParser((c, a) => c.ParseStreetSuffix())
            .Build();
        #endregion


        #region StreetDirectionPrefix

        ConfigureTarget(x => x.StreetDirectionPrefix)
            .AddSourceMatchScenario((c, a) => c.IsMultiPartStreetDirection(a)
                                              && c.HasSourcePropertyName(p => p.StreetDirectionPrefix))
            .SetValueParser((c, a) => a.ParseDirection())
            .AddSourceMatchScenario((c, a) => c.IsMultiPartStreetDirection(a)
                                              && c.HasSourcePropertyName(p => p.Street)
                                              && !c.NextComponent.IsStreetSuffix())
            .SetValueParser((c, a) => a.ParseDirection())
            .AddSourceMatchScenario(c =>
                c.IsStreetDirection()
                && c.HasSourcePropertyName(p => p.StreetDirectionPrefix))
            .SetValueParser(x => x.ParseDirection())
            .AddSourceMatchScenario(c =>
                c.IsStreetDirection()
                && c.HasSourcePropertyName(p => p.Street)
                && !c.NextComponent.IsStreetSuffix() && !c.PreviousComponent.IsStreetSuffix())
            .SetValueParser(x => x.ParseDirection())
            .Build();

        #endregion


        #region StreetDirectionSuffix

        ConfigureTarget(x => x.StreetDirectionSuffix)
            .AddSourceMatchScenario(c => c.HasSourcePropertyName(p => p.StreetDirectionSuffix)
                                         && c.IsStreetDirection())
            .SetValueParser(c => c.ParseDirection())
            .AddSourceMatchScenario(c => c.HasSourcePropertyName(p => p.Street)
                                         && c.IsStreetDirection()
                                         && !c.NextComponent.IsStreetSuffix())
            .SetValueParser(x => x.ParseDirection())
            .AddSourceMatchScenario((c, a) =>
                c.HasSourcePropertyName(p => p.StreetDirectionSuffix)
                && c.IsMultiPartStreetDirection(a))
            .SetValueParser((c, a) => a.ParseDirection())
            .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(p => p.Street)
                                              && c.IsMultiPartStreetDirection(a)
                                              && !c.NextComponent.IsStreetSuffix())
            .SetValueParser((c, a) => a.ParseDirection())
            .Build();

        #endregion


        #region HouseNumber

        ConfigureTarget(x => x.HouseNumber)
            .AddSourceMatchScenario((c, a) =>
                c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[0-9]+$"), new("^\\d+\\/\\d+$") })
                && c.HasSourcePropertyName(p => p.HouseNumber))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario((c, a) =>
                c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[0-9]+$"), new("^\\d+\\/\\d+$") })
                && c.HasSourcePropertyName(p => p.Street))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario((c, a) =>
                c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[0-9]+$"), new("^[A-Z]{1}$") })
                && c.HasSourcePropertyName(p => p.HouseNumber))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario((c, a) =>
                c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[0-9]+$"), new("^[A-Z]{1}$") })
                && c.HasSourcePropertyName(p => p.Street))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario(c => c.HasRegexMatch(new Regex("^[0-9]+$"))
                                                 && c.HasSourcePropertyName(p => p.HouseNumber))
            .SetValueParser(x => x.Value.ToString())

            .AddSourceMatchScenario((c, a) => c.HasRegexMatch(new Regex("^[0-9]+$"))
                                                      && c.HasSourcePropertyName(p => p.Street)
                                                      && a.First(x => x.HasSourcePropertyName(p => p.Street)).Equals(c))
            .SetValueParser((c, a) => c.Value.ToString())

            .AddSourceMatchScenario((c, a) =>
                c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[0-9]$"), new("&") })
                && c.HasSourcePropertyName(p => p.HouseNumber))
            .SetValueParser((c, a) => a.First().Value)

            .AddSourceMatchScenario((c, a) =>
                (c.HasSourcePropertyName(p => p.HouseNumber) || c.HasSourcePropertyName(p => p.Street))
                                                      && c.HasSequentialRegexMatches(p => p.Value, a, new List<Regex> { new("^BOX$"), new("^[0-9]+$") }))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario((c, a) => c.HasRegexMatch(new Regex("^[A-Za-z]{1}[0-9]+$"))
                                                      && c.HasSourcePropertyName(p => p.HouseNumber))
            .SetValueParser((c, a) => c.Value.ToString())

            .AddSourceMatchScenario((c, a) => c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[A-Za-z]{1}[0-9]+$"), new("[A-Za-z]{1}") })
                                                      && c.HasSourcePropertyName(p => p.Street)
                                                      && c.HasComponentIndex(0))
            .SetValueParser((c, a) => c.Value)

            //Example House Number: "W266N2150". There are lots of rural addresses in Wisconsin with this house number format.
            .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(p => p.HouseNumber)
            && c.HasRegexMatch(new Regex("^[A-Za-z]+\\d+[A-Za-z]+\\d+$")))
            .SetValueParser((c, a) => c.Value)

            .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(p => p.Street)
                                                      && c.HasComponentIndex(0)
                                                      && c.HasSequentialRegexMatches(x => x.Value, a, new List<Regex> { new("^[A-Za-z]+\\d+[A-Za-z]+\\d+$"), new("^[A-Za-z]{1}") }))
            .SetValueParser((c, a) => c.Value)
            .Build();

        #endregion


        #region Floor

        ConfigureTarget(x => x.Floor)
           .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(p => p.Floor)
                                                   && c.HasRegexMatch(new Regex("[0-9]+"))
                                                   && !c.NextComponent.IsValueMarker(
                                                       GetValueMarkers(v => v.Building))
                                                   && !c.PreviousComponent.IsValueMarker(
                                                       GetValueMarkers(v => v.Building))
                                                   && !c.NextComponent.IsValueMarker(GetValueMarkers(v => v.Unit))
                                                   && !c.PreviousComponent.IsValueMarker(
                                                       GetValueMarkers(v => v.Unit)))
           .SetValueParser((c, a) => c.ParseNullableInteger())

           .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(p => p.Building)
                                                   && c.HasRegexMatch(new Regex("[0-9]+"))
                                                   && !c.IsValueMarker(GetValueMarkers(v => v.Building))
                                                   && !c.IsValueMarker(GetValueMarkers(v => v.Unit))
                                                   && (c.NextComponent.IsValueMarker(
                                                           GetValueMarkers(v => v.Floor)) ||
                                                       c.PreviousComponent.IsValueMarker(
                                                           GetValueMarkers(v => v.Floor))))
           .SetValueParser((c, a) => c.ParseNullableInteger())

           .AddSourceMatchScenario((c, a) =>
               c.HasSourcePropertyName(x => x.Unit)
               && (c.NextComponent.IsValueMarker(GetValueMarkers(x => x.Floor))
                   || c.PreviousComponent.IsValueMarker(GetValueMarkers(x => x.Floor)))
               && c.HasRegexMatch(new Regex("[0-9]+")))
           .SetValueParser((c, a) => c.ParseNullableInteger())
           .Build();

        #endregion


        #region Building

        ConfigureTarget(x => x.Building)
            .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(x => x.Building)
                                              && c.HasRegexMatch(new Regex("[A-Z0-9]+"))
                                              && !c.IsValueMarker(GetValueMarkers(x => x.Unit))
                                              && !c.IsValueMarker(GetValueMarkers(x => x.Floor))
                                              && !c.NextComponent.IsValueMarker(GetValueMarkers(x => x.Unit))
                                              && !c.NextComponent.IsValueMarker(
                                                  GetValueMarkers(x => x.Floor))
                                              && !c.PreviousComponent.IsValueMarker(
                                                  GetValueMarkers(x => x.Unit))
                                              && !c.PreviousComponent.IsValueMarker(
                                                  GetValueMarkers(x => x.Floor)))
            .SetValueParser((c, a) => c.Value.ToString())

            .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(x => x.Unit)
                                              && !c.IsValueMarker(GetValueMarkers(x => x.Unit))
                                              && !c.IsValueMarker(GetValueMarkers(x => x.Floor))
                                              && (c.NextComponent.IsValueMarker(
                                                      GetValueMarkers(v => v.Building))
                                                  || c.PreviousComponent.IsValueMarker(
                                                      GetValueMarkers(v => v.Building))))
            .SetValueParser((c, a) => c.Value.ToString())
            .Build();

        #endregion


        #region Unit

        ConfigureTarget(x => x.Unit)

          .AddSourceMatchScenario((c, a) =>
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

          .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(x => x.Street) && !c.IsStreetDirection()
          && !c.IsStreetDirection()
          && (c.IsValueMarker(GetValueMarkers(x => x.Unit)) || c.PreviousComponent.IsValueMarker(GetValueMarkers(x => x.Unit))))
          .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))


          .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(x => x.Street)
                                            && !c.IsStreetDirection()
                                            && !c.IsStreetSuffix()
                                            && ((c.PreviousComponent.IsValueMarker(GetValueMarkers(x => x.Unit))
                                                 && !c.IsValueMarker(GetValueMarkers(x => x.Unit))
                                                 && c.IsAtSourcePropertyEnd(a, x => x.Street))
                                                || (c.IsValueMarker(GetValueMarkers(x => x.Unit))
                                                    && !c.NextComponent.IsValueMarker(GetValueMarkers(x => x.Unit))
                                                    && c.NextComponent.IsAtSourcePropertyEnd(a, x => x.Street)))
                                           )
          .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

          .AddSourceMatchScenario((c, a) => (c.HasSourcePropertyName(p => p.Building)
                                                      || c.HasSourcePropertyName(p => p.Floor)
                                                      || c.HasSourcePropertyName(p => p.Street)) &&
                                                     (c.NextComponent.IsValueMarker(GetValueMarkers(v => v.Unit)) ||
                                                      (c.IsValueMarker(GetValueMarkers(v => v.Unit))
                                                       && !c.IsValueInSourceProperty(p => p.ZipCode, a)
                                                       && !c.IsValueInSourceProperty(p => p.City, a)
                                                       && !c.IsValueInSourceProperty(p => p.State, a)
                                                       && !c.IsEnum<Country>(true)
                                                       && !c.IsEnum<State>(true)
                                                       && !c.IsMultiComponentEnum<Country>(a)
                                                       && !c.IsMultiComponentEnum<State>(a))))
          .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

          .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(x => x.Unit)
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

          .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(x => x.Unit)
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

        #endregion


        #region Street

        ConfigureTarget(x => x.Street)

            .AddSourceMatchScenario((c, a) =>
                c.HasSourcePropertyName(p => p.Street)
                && !c.IsValueInSourceProperty(x => x.HouseNumber, a)
                && !c.IsValueInSourceProperty(p => p.Unit, a))
            .SetValueParser((c, a) => string.Join(" ", a.Select(x => x.Value)))

            .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(p => p.Street)
                                              && c.HasSequentialRegexMatches(p => p.Value, a, new List<Regex> { new("^[A-Za-z]{1}[0-9]+$"), new("^[A-Z]{1}") })
                                              && c.HasComponentIndex(1)
                                              && !c.IsValueInSourceProperty(p => p.HouseNumber, a)
                                              && !c.IsValueInSourceProperty(p => p.Unit, a))
            .SetValueParser((c, a) => c.Value.ToString())

            .AddSourceMatchScenario((c, a) => c.HasSourcePropertyName(p => p.Street)
                                              && c.HasRegexMatch(new("^[A-Za-z]{1}$"))
                                              && c.NextComponent.IsStreetSuffix()
                                              && !c.IsValueInSourceProperty(p => p.HouseNumber, a)
                                              && !c.IsValueInSourceProperty(p => p.Unit, a))
            .SetValueParser((c, a) => c.Value.ToString())

            .Build();

        #endregion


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
        AddValueMarker(x => x.Unit, "SUITE");
        AddValueMarker(x => x.Unit, "STE");
        AddValueMarker(x => x.Unit, "PH");
        AddValueMarker(x => x.Unit, "SPC");
        AddValueMarker(x => x.Unit, "LOT");
        AddValueMarker(x => x.Unit, "LT");
    }
}