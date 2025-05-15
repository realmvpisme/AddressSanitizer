using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using System.Collections.Immutable;
using System.Linq.Expressions;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Extensions;

namespace CompMagic.AddressSanitizer;

internal static class AddressComponentEvaluator
{
    public static TargetMatchResult EvaluateSourceComponents(
        ImmutableList<ITargetMatchScenario> targetMatchScenarios, ImmutableList<ParseableAddressComponent> sourceComponents, string targetPropertyName)
    {
        foreach (var targetMatchScenario in targetMatchScenarios.OrderBy(x => x.ScenarioNumber))
        {
            var targetMatchResult = evaluateSourceComponents(targetMatchScenario, sourceComponents);
            if (targetMatchResult.MatchingSourceComponents.Any())
            {
                return targetMatchResult;
            }
        }

        //No matches were found but target property is nullable so this is an acceptable outcome.
        if (typeof(ISanitizedAddress).IsPropertyNullable(targetPropertyName))
        {
            return new TargetMatchResult([], null);
        }

        //No matches were not found but target property is not nullable.
        throw new AddressSanitizerException(
            $"Source component evaluation failed for target property {targetPropertyName}. All match scenarios failed.");
    }

    private static TargetMatchResult evaluateSourceComponents(ITargetMatchScenario targetMatchScenario,
        ImmutableList<ParseableAddressComponent> sourceComponents)
    {
        if (targetMatchScenario.MatchCallbackExpression is Expression<TargetMatchSingleSourceComponentCallback> singleSourceCallbackExpression)
        {
            var matchResult = invokeMatchCallback(singleSourceCallbackExpression.Compile(), sourceComponents, targetMatchScenario.ScenarioNumber);
            return matchResult;
        }

        if (targetMatchScenario.MatchCallbackExpression is
            Expression<TargetMatchingSingleSourceComponentRelativeCallback> singleSourceRelativeCallbackExpression)
        {
            var matchResult = invokeMatchCallback(singleSourceRelativeCallbackExpression.Compile(), sourceComponents, targetMatchScenario.ScenarioNumber);
            return matchResult;
        }

        if (targetMatchScenario.MatchCallbackExpression is Expression<TargetMatchMultipleSourceComponentCallback>
            multiSourceCallbackExpression)
        {
            var matchResult = invokeMatchCallback(multiSourceCallbackExpression.Compile(), sourceComponents, targetMatchScenario.ScenarioNumber);
            return matchResult;
        }

        return new TargetMatchResult([], null);

    }

    private static TargetMatchResult invokeMatchCallback(TargetMatchSingleSourceComponentCallback targetMatchCallback,
        ImmutableList<ParseableAddressComponent> sourceComponents, int scenarioNumber)
    {
        var matchingComponents = new List<ParseableAddressComponent>();
        foreach (var component in sourceComponents)
        {
            var matchSuccess = targetMatchCallback.Invoke(component);
            if (matchSuccess)
            {
                matchingComponents.Add(component);
            }
        }

        return new TargetMatchResult(matchingComponents.ToImmutableList(), scenarioNumber);
    }

    private static TargetMatchResult invokeMatchCallback(
        TargetMatchingSingleSourceComponentRelativeCallback targetMatchCallback, ImmutableList<ParseableAddressComponent> sourceComponents, int scenarioNumber)
    {
        var matchingComponents = new List<ParseableAddressComponent>();

        foreach (var component in sourceComponents)
        {
            var matchSuccess = targetMatchCallback.Invoke(component, sourceComponents);
            if (matchSuccess)
            {
                matchingComponents.Add(component);
            }
        }

        return new TargetMatchResult(matchingComponents.ToImmutableList(), scenarioNumber);
    }

    private static TargetMatchResult invokeMatchCallback(TargetMatchMultipleSourceComponentCallback targetMatchCallback,
        ImmutableList<ParseableAddressComponent> sourceComponents, int scenarioNumber)
    {
        var matchSuccess = targetMatchCallback.Invoke(sourceComponents);
        return new TargetMatchResult(matchSuccess ? sourceComponents : [], scenarioNumber);
    }
}