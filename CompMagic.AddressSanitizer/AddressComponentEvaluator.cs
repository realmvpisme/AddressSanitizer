using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using System.Collections.Immutable;
using System.Linq.Expressions;

namespace CompMagic.AddressSanitizer;

internal class AddressComponentEvaluator
{

    public List<ParseableAddressComponent> TargetedSourceComponents { get; } = [];
    public List<ParseableAddressComponent> IgnoredSourceComponents { get; } = [];

    public TargetMatchResult EvaluateSourceComponents(
        ImmutableList<ITargetMatchScenario> targetMatchScenarios, ImmutableList<ParseableAddressComponent> sourceComponents, string targetPropertyName)
    {
        foreach (var targetMatchScenario in targetMatchScenarios.OrderBy(x => x.ScenarioNumber))
        {
            var targetMatchResult = evaluateSourceComponents(targetMatchScenario, sourceComponents);

            if (targetMatchResult.MatchingSourceComponents.Any())
            {
                //Each source component can only be targeted once. Filtering out source components that have already been targeted.
                var filteredMatchResult =
                    new TargetMatchResult(
                    [
                        .. targetMatchResult.MatchingSourceComponents.Where(x => !TargetedSourceComponents.Contains(x))
                    ], targetMatchResult.MatchingScenarioNumber, targetMatchResult.MatchingScenarioExpression);

                //filteredMatchResult = filterTargetedComponentsBySequentialMatch(filteredMatchResult);

                TargetedSourceComponents.AddRange(filteredMatchResult.MatchingSourceComponents);

                return filteredMatchResult;
            }
        }

        //No matches were found but target property is nullable so this is an acceptable outcome.
        if (typeof(ISanitizedAddress).IsPropertyNullable(targetPropertyName))
        {
            return new TargetMatchResult([], null, null);
        }

        //No matches were not found but target property is not nullable.
        throw new AddressSanitizerException(
            $"Source component evaluation failed for non-nullable target property {targetPropertyName}. All match scenarios failed.");
    }

    public TargetMatchResult filterTargetedComponentsBySequentialMatch(TargetMatchResult sourceTargetMatchResult)
    {
        if (sourceTargetMatchResult.MatchingSourceComponents.Count == 0)
        {
            return sourceTargetMatchResult;
        }

        var orderedTargetedComponents =
            TargetedSourceComponents.OrderBy(x => x.SubComponents.Select(p => p.CharacterIndex).Min()).ToList();

        var targetedSequentialValuesMatch = orderedTargetedComponents.Where(x => x.HasSequentialValues(y => y.Value,
            orderedTargetedComponents, sourceTargetMatchResult.MatchingSourceComponents.Select(p => p.Value)));

        var filteredComponents =
            sourceTargetMatchResult.MatchingSourceComponents.Where(x => !targetedSequentialValuesMatch.Contains(x));

        return new TargetMatchResult(filteredComponents.ToImmutableList(),
            sourceTargetMatchResult.MatchingScenarioNumber, sourceTargetMatchResult.MatchingScenarioExpression);
    }

    private TargetMatchResult evaluateSourceComponents(ITargetMatchScenario targetMatchScenario,
        ImmutableList<ParseableAddressComponent> sourceComponents)
    {
        if (targetMatchScenario.MatchCallbackExpression is Expression<TargetMatchCallback> singleSourceCallbackExpression)
        {
            var matchResult = invokeMatchCallback(singleSourceCallbackExpression, sourceComponents, targetMatchScenario.ScenarioNumber);
            return matchResult;
        }

        if (targetMatchScenario.MatchCallbackExpression is
            Expression<TargetRelativeMatchCallback> singleSourceRelativeCallbackExpression)
        {
            var matchResult = invokeMatchCallback(singleSourceRelativeCallbackExpression, sourceComponents, targetMatchScenario.ScenarioNumber);

            return matchResult;
        }

        return new TargetMatchResult([], null, null);

    }

    private TargetMatchResult invokeMatchCallback(Expression<TargetMatchCallback> targetMatchCallbackExpression,
        ImmutableList<ParseableAddressComponent> sourceComponents, int scenarioNumber)
    {
        var matchingComponents = new List<ParseableAddressComponent>();
        var targetMatchCallback = targetMatchCallbackExpression.Compile();
        foreach (var component in sourceComponents)
        {
            var matchSuccess = targetMatchCallback.Invoke(component);
            if (matchSuccess)
            {
                matchingComponents.Add(component);
            }
        }

        return new TargetMatchResult(matchingComponents.ToImmutableList(), scenarioNumber, targetMatchCallbackExpression.ToString());
    }

    private TargetMatchResult invokeMatchCallback(
        Expression<TargetRelativeMatchCallback> targetMatchMatchCallbackExpression, ImmutableList<ParseableAddressComponent> sourceComponents, int scenarioNumber)
    {
        var matchingComponents = new List<ParseableAddressComponent>();
        var targetMatchCallback = targetMatchMatchCallbackExpression.Compile();
        foreach (var component in sourceComponents)
        {
            var matchSuccess = targetMatchCallback.Invoke(component, sourceComponents);
            if (matchSuccess)
            {
                matchingComponents.Add(component);
            }
        }

        return new TargetMatchResult(matchingComponents.ToImmutableList(), scenarioNumber, targetMatchMatchCallbackExpression.ToString());
    }
}