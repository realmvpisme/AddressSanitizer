using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Extensions.BidirectionalEnumerator;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using CompMagic.AddressSanitizer.Resources.StreetSuffixTranslations;
using System.Collections.Immutable;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace CompMagic.AddressSanitizer;

internal class AddressComponentEvaluator
{
    public ImmutableList<TargetMatchScenario> TargetMatchScenarios { get; }

    public AddressComponentEvaluator(ImmutableList<TargetMatchScenario> targetMatchScenarios)
    {
        TargetMatchScenarios = targetMatchScenarios;
    }

    public List<TargetMatchResult> EvaluateTargetPotential<TKey>(Expression<Func<ISanitizableAddress, TKey>> targetPropertyExpression, List<ParseableAddressComponent> sourceComponents)
    {
        var results = new List<ComponentEvaluationScore>();
        var relevantMatchScenarios =
            TargetMatchScenarios
                .Where(x => x.TargetProperty.Equals(targetPropertyExpression.GetMemberName()))
                .ToList();

        if (relevantMatchScenarios.Count == 0)
        {
            return [];
        }

    
        foreach (var currentSourceComponent in sourceComponents)
        {
            int finalScore = 0;
            foreach (var criteria in relevantMatchScenarios)
            {
                var evaluateToAffirmative = criteria.MatchDelegateExpression.Invoke();
                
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
}