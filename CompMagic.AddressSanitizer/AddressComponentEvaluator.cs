using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Models;
using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Extensions.BidirectionalEnumerator;
using CompMagic.AddressSanitizer.Resources.StreetSuffixTranslations;

namespace CompMagic.AddressSanitizer;

internal class AddressComponentEvaluator
{
    public static Dictionary<AddressComponentType, List<ComponentEvaluation>> EvaluationCriteria { get; }

    static AddressComponentEvaluator()
    {
        EvaluationCriteria = new Dictionary<AddressComponentType, List<ComponentEvaluation>>();
        buildEvaluationCriteria();
    }
    public AddressComponentEvaluator(Dictionary<AddressComponentType, List<string>> valueMarkers)
    {
        ValueMarkers = valueMarkers;   
    }

    public List<ComponentEvaluationScore> EvaluateTargetPotential(AddressComponentType targetType, List<ParseableAddressComponent> sourceComponents)
    {
        var results = new List<ComponentEvaluationScore>();
        var evaluationCriteria = EvaluationCriteria.GetValueOrDefault(targetType);

        if (evaluationCriteria == null)
        {
            foreach (var sourceComponent in sourceComponents)
            {
                results.Add(new ComponentEvaluationScore
                {
                    SourceComponent = sourceComponent,
                    TargetConfidenceScore = new TargetEvaluationScore(targetType, 0)
                });;
            }

            return results;
        }
        
        foreach (var currentSourceComponent in sourceComponents)
        {
            int finalScore = 0;
            foreach (var criteria in evaluationCriteria)
            {
                var evaluateToAffirmative = criteria.EvaluationExpression.Invoke(currentSourceComponent, sourceComponents);
                
                if (evaluateToAffirmative)
                {
                    finalScore += criteria.AffirmativeScore;
                }
                
            }
            results.Add(new ComponentEvaluationScore
            {
               SourceComponent = currentSourceComponent,
               TargetConfidenceScore = new TargetEvaluationScore(targetType, finalScore)
            }); 
        }
        
        return results;
    }
    
    public Dictionary<AddressComponentType, List<string>> ValueMarkers { get; }

    public static void AddEvaluationScenario(AddressComponentType componentType,
       EvaluationCallback evaluationExpression, int affirmativeScore)

    {
        if (EvaluationCriteria.ContainsKey(componentType))
        {
            EvaluationCriteria[componentType].Add(new ComponentEvaluation(evaluationExpression, affirmativeScore));
        }
        else
        {
            EvaluationCriteria.Add(componentType,
                [new ComponentEvaluation(evaluationExpression, affirmativeScore)]);
        }
    }
 
    static void buildEvaluationCriteria()
    {
        #region Zip Code
        AddEvaluationScenario(AddressComponentType.ZipCode, (currentSourceComponent, allSourceComponents) =>
        {
            var regex = new Regex("^[0-9]{5}$");
            var regexMatch = regex.IsMatch(currentSourceComponent.Value);
            return regexMatch;
        }, 1);

        AddEvaluationScenario(AddressComponentType.ZipCode, (currentSourceComponent, allSourceComponents) =>
        {
            var medianSubComponentIndex = allSourceComponents.GetMedianSubcomponentIndex();
            return currentSourceComponent.SubComponents.First().CharacterIndex > medianSubComponentIndex;
        }, 1);

        AddEvaluationScenario(AddressComponentType.ZipCode, (currentSourceComponent, allSourceComponents) =>
        {
            var regex = new Regex("^[0-9]{5}-[0-9]*$");
            var regexMatch = regex.IsMatch(currentSourceComponent.Value);
            return regexMatch;
        }, 1);

        AddEvaluationScenario(AddressComponentType.ZipCode, (currentSourceComponent, allSourceComponents) => currentSourceComponent.SourceType == AddressComponentType.ZipCode, 1);
        #endregion

        #region Country 

        AddEvaluationScenario(AddressComponentType.Country, (currentSourceComponent, allSourceComponents) => EnumExtensions.IsDeclaredByValueOrDisplayName<Country>(currentSourceComponent.Value, true), 1);
        AddEvaluationScenario(AddressComponentType.Country, (currentSourceComponent, allSourceComponents) => currentSourceComponent.SourceType == AddressComponentType.Country, 1);

        #endregion


        #region State

        AddEvaluationScenario(AddressComponentType.State, (currentSourceComponent, allSourceComponents) => EnumExtensions.IsDeclaredByValueOrDisplayName<State>(currentSourceComponent.Value, true), 1);
        AddEvaluationScenario(AddressComponentType.State, (currentSourceComponent, allSourceComponents) => currentSourceComponent.SourceType == AddressComponentType.State, 1);

        #endregion

        #region City 

        AddEvaluationScenario(AddressComponentType.City, (currentSourceComponent, allSourceComponents) => currentSourceComponent.SourceType == AddressComponentType.City, 1);
        AddEvaluationScenario(AddressComponentType.City, (currentSourceComponent, allSourceComponents) =>
        {
            var sourceComponentEnumerator = allSourceComponents.GetBidirectionalEnumerator();
            sourceComponentEnumerator.FindNext(x =>
                EnumExtensions.IsDeclaredByValueOrDisplayName<State>(x.Value, true));

            return sourceComponentEnumerator.CurrentIndex != null &&
                   currentSourceComponent.Index < sourceComponentEnumerator.CurrentIndex;

        }, 1);

        #endregion

        #region StreetSuffix

        AddEvaluationScenario(AddressComponentType.StreetSuffix, (currentSourceComponent, allSourceComponents) =>
        {
            var streetSuffixes = StreetSuffixTranslationResource.GetAllStreetSuffixes();

            return streetSuffixes.ContainsKey(currentSourceComponent.Value) ||
                   streetSuffixes.Values.Any(x => x.Any(v => v.Equals(currentSourceComponent.Value)));
        }, 1);

        AddEvaluationScenario(AddressComponentType.StreetSuffix, (currentSourceComponent, allSourceComponents) =>
        {
            var sourceComponentEnumerator = allSourceComponents.GetBidirectionalEnumerator();
            sourceComponentEnumerator.FindNext(x =>
                EnumExtensions.IsDeclaredByValueOrDisplayName<State>(x.Value, true));

            return sourceComponentEnumerator.CurrentIndex != null &&
                   currentSourceComponent.Index < sourceComponentEnumerator.CurrentIndex;
        }, 1);

        //addEvaluationCriteria(AddressComponentType.StreetSuffix, (currentSourceComponent, allSourceComponents) =>
        //{

        //});

        #endregion

        #region HouseNumber

        AddEvaluationScenario(AddressComponentType.HouseNumber, (currentSourceComponent, allSourceComponents) => Regex.IsMatch(currentSourceComponent.Value, "[0-9]+"), 1);
        AddEvaluationScenario(AddressComponentType.HouseNumber, (currentSourceComponent, allSourceComponents) => Regex.IsMatch(currentSourceComponent.Value, "\\d+\\/\\d+"), 1);
        AddEvaluationScenario(AddressComponentType.HouseNumber, (currentSourceComponent, allSourceComponents) => Regex.IsMatch(currentSourceComponent.Value, "[A-Z]{1}"), 1);
        AddEvaluationScenario(AddressComponentType.HouseNumber, (currentSourceComponent, allSourceComponents) => currentSourceComponent.Index == 0 || currentSourceComponent.Index == 1 || currentSourceComponent.Index == 2, 1);

        #endregion

    }
}