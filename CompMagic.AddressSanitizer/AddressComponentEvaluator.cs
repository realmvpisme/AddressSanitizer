using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Immutable;
using System.Linq.Expressions;

namespace CompMagic.AddressSanitizer;

internal class AddressComponentEvaluator
{
    private readonly ILogger _logger;

    public List<ParseableAddressComponent> TargetedSourceComponents { get; } = [];
    public List<ParseableAddressComponent> IgnoredSourceComponents { get; } = [];
    public AddressComponentEvaluator(ILogger logger)
    {
        _logger = logger;
    }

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
                    ], targetMatchResult.MatchingScenarioNumber);

                //filteredMatchResult = filterTargetedComponentsBySequentialMatch(filteredMatchResult);

                TargetedSourceComponents.AddRange(filteredMatchResult.MatchingSourceComponents);

                return filteredMatchResult;
            }
        }

        //No matches were found but target property is nullable so this is an acceptable outcome.
        if (typeof(ISanitizedAddress).IsPropertyNullable(targetPropertyName))
        {
            _logger.LogInformation($"Source component evaluation failed for nullable target property {targetPropertyName}. All match scenarios failed. If this is not the expected result, configure more match scenarios in the {nameof(AddressSanitizerOptions<ISanitizedAddress>)}.");
            return new TargetMatchResult([], null);
        }

        _logger.LogError($"Source component evaluation failed for non-nullable target property {targetPropertyName}. All match scenarios failed.");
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
            sourceTargetMatchResult.MatchingScenarioNumber);
    }

    private TargetMatchResult evaluateSourceComponents(ITargetMatchScenario targetMatchScenario,
        ImmutableList<ParseableAddressComponent> sourceComponents)
    {
        if (targetMatchScenario.MatchCallbackExpression is Expression<TargetMatchCallback> singleSourceCallbackExpression)
        {
            var matchResult = invokeMatchCallback(singleSourceCallbackExpression, sourceComponents, targetMatchScenario.ScenarioNumber);
            _logger.LogInformation($"Source component evaluation for target property '{targetMatchScenario.TargetProperty}' completed using match scenario '{targetMatchScenario.ScenarioNumber}' with expression '{singleSourceCallbackExpression}'.");
            return matchResult;
        }

        if (targetMatchScenario.MatchCallbackExpression is
            Expression<TargetRelativeMatchCallback> singleSourceRelativeCallbackExpression)
        {
            var matchResult = invokeMatchCallback(singleSourceRelativeCallbackExpression, sourceComponents, targetMatchScenario.ScenarioNumber);
            _logger.LogInformation($"Source component evaluation for target property '{targetMatchScenario.TargetProperty}' completed using match scenario '{targetMatchScenario.ScenarioNumber}' with expression '{singleSourceRelativeCallbackExpression}'.");

            return matchResult;
        }

        return new TargetMatchResult([], null);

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

        return new TargetMatchResult(matchingComponents.ToImmutableList(), scenarioNumber);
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

        return new TargetMatchResult(matchingComponents.ToImmutableList(), scenarioNumber);
    }
}