using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using System.Collections.Immutable;
using System.Linq.Expressions;
using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Extensions;
using Microsoft.Extensions.Logging;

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

                    targetMatchResult.MatchingSourceComponents.Where(x => !TargetedSourceComponents.Contains(x)).ToImmutableList();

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

    private TargetMatchResult evaluateSourceComponents(ITargetMatchScenario targetMatchScenario,
        ImmutableList<ParseableAddressComponent> sourceComponents)
    {
        if (targetMatchScenario.MatchCallbackExpression is Expression<TargetMatchSingleSourceComponentCallback> singleSourceCallbackExpression)
        {
            var matchResult = invokeMatchCallback(singleSourceCallbackExpression.Compile(), sourceComponents, targetMatchScenario.ScenarioNumber);
            _logger.LogInformation($"Source component evaluation for target property '{targetMatchScenario.TargetProperty}' completed using match scenario '{targetMatchScenario.ScenarioNumber}' with expression '{singleSourceCallbackExpression}'.");
            return matchResult;
        }

        if (targetMatchScenario.MatchCallbackExpression is
            Expression<TargetMatchingSingleSourceComponentRelativeCallback> singleSourceRelativeCallbackExpression)
        {
            var matchResult = invokeMatchCallback(singleSourceRelativeCallbackExpression.Compile(), sourceComponents, targetMatchScenario.ScenarioNumber);
            _logger.LogInformation($"Source component evaluation for target property '{targetMatchScenario.TargetProperty}' completed using match scenario '{targetMatchScenario.ScenarioNumber}' with expression '{singleSourceRelativeCallbackExpression}'.");

            return matchResult;
        }

        if (targetMatchScenario.MatchCallbackExpression is Expression<TargetMatchMultipleSourceComponentCallback>
            multiSourceCallbackExpression)
        {
            var matchResult = invokeMatchCallback(multiSourceCallbackExpression.Compile(), sourceComponents, targetMatchScenario.ScenarioNumber);
            _logger.LogInformation($"Source component evaluation for target property '{targetMatchScenario.TargetProperty}' completed using match scenario '{targetMatchScenario.ScenarioNumber}' with expression '{multiSourceCallbackExpression}'.");
            return matchResult;
        }

        return new TargetMatchResult([], null);

    }

    private TargetMatchResult invokeMatchCallback(TargetMatchSingleSourceComponentCallback targetMatchCallback,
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

    private TargetMatchResult invokeMatchCallback(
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

    private TargetMatchResult invokeMatchCallback(TargetMatchMultipleSourceComponentCallback targetMatchCallback,
        ImmutableList<ParseableAddressComponent> sourceComponents, int scenarioNumber)
    {
        var matches = targetMatchCallback.Invoke(sourceComponents);
        return new TargetMatchResult(matches, scenarioNumber);
    }
}