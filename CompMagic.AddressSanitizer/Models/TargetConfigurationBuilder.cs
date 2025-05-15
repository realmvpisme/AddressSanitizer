using System.Collections.Immutable;
using System.Linq.Expressions;
using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Interfaces;

namespace CompMagic.AddressSanitizer.Models;

public class TargetConfigurationBuilder
{
    private readonly Action<List<ITargetMatchScenario>> _buildMatchScenariosCallback;

    private int _scenarioOrder = 1;
    private readonly List<ITargetMatchScenario> _targetMatchScenarios = [];


    public TargetConfigurationBuilder(string targetPropertyName,
        Action<List<ITargetMatchScenario>> buildMatchScenarioCallback)
    {
        TargetPropertyName = targetPropertyName;
        _buildMatchScenariosCallback = buildMatchScenarioCallback;
    }

    public string TargetPropertyName { get; }

    /// <summary>
    ///     Adds a new target match scenario expression. Will not add a new scenario expression if the input expression is a
    ///     duplicate of an existing one.
    /// </summary>
    /// <param name="targetMatchCallbackExpression"></param>
    /// <returns></returns>
    public IMatchScenarioBuilder<TTargetValue, ParseableAddressComponent, TargetMatchSingleSourceComponentCallback>
        AddSingleSourceMatchScenario<TTargetValue>(
            Expression<TargetMatchSingleSourceComponentCallback> targetMatchCallbackExpression)
    {
        var builder =
            new SingleComponentMatchScenarioBuilder<TTargetValue>(this, targetMatchCallbackExpression,
                createMatchScenario);
        return builder;
    }

    public IMatchScenarioBuilder<TTargetValue, ParseableAddressComponent,
            TargetMatchingSingleSourceComponentRelativeCallback>
        AddSingleSourceMatchScenario<TTargetValue>(
            Expression<TargetMatchingSingleSourceComponentRelativeCallback> targetMatchCallbackExpression)
    {
        var builder =
            new SingleRelationalComponentMatchScenarioBuilder<TTargetValue>(this, targetMatchCallbackExpression,
                createMatchScenario);
        return builder;
    }


    public IMatchScenarioBuilder<TTargetValue, ImmutableList<ParseableAddressComponent>,
            TargetMatchMultipleSourceComponentCallback>
        AddMultipleSourceMatchScenario<TTargetValue>(
            Expression<TargetMatchMultipleSourceComponentCallback> matchCallbackExpression)
    {
        var builder =
            new MultiComponentMatchScenarioBuilder<TTargetValue>(this, matchCallbackExpression, createMatchScenario);
        return builder;
    }


    public void Build()
    {
        _buildMatchScenariosCallback.Invoke(_targetMatchScenarios);
    }

    private void createMatchScenario<TTargetValue, TSource, TMatchComponentCallback>(
        Expression<ValueParserCallback<TTargetValue, TSource>> valueParserCallbackExpression,
        Expression<TMatchComponentCallback> targetMatchingCallback)
        where TMatchComponentCallback : Delegate
    {
        var targetMatchScenario =
            Activator.CreateInstance<TargetMatchScenario>();
        targetMatchScenario.TargetProperty = TargetPropertyName;
        targetMatchScenario.MatchCallbackExpression = targetMatchingCallback;
        targetMatchScenario.TargetValueParserCallback = valueParserCallbackExpression;
        targetMatchScenario.ScenarioNumber = _scenarioOrder;
        _scenarioOrder++;
        _targetMatchScenarios.Add(targetMatchScenario);
    }
}

public class SingleRelationalComponentMatchScenarioBuilder<TTargetValue> : IMatchScenarioBuilder<TTargetValue,
    ParseableAddressComponent, TargetMatchingSingleSourceComponentRelativeCallback>
{
    public SingleRelationalComponentMatchScenarioBuilder(TargetConfigurationBuilder parentConfigurationBuilder,
        Expression<TargetMatchingSingleSourceComponentRelativeCallback> targetMatchingCallbackExpression,
        ConfigureValueParserCallback<TTargetValue, ParseableAddressComponent,
            TargetMatchingSingleSourceComponentRelativeCallback> valueParserConfigureValueParserCallback)
    {
        ParentConfigurationBuilder = parentConfigurationBuilder;
        TargetMatchingCallbackExpression = targetMatchingCallbackExpression;
        ConfigureValueParserCallback = valueParserConfigureValueParserCallback;
    }

    public Expression<TargetMatchingSingleSourceComponentRelativeCallback> TargetMatchingCallbackExpression { get; }

    public TargetConfigurationBuilder ParentConfigurationBuilder { get; }

    public ConfigureValueParserCallback<TTargetValue, ParseableAddressComponent,
        TargetMatchingSingleSourceComponentRelativeCallback> ConfigureValueParserCallback { get; }

    public TargetConfigurationBuilder SetValueParser(
        Expression<ValueParserCallback<TTargetValue, ParseableAddressComponent>> valueParserCallbackExpression)
    {
        ConfigureValueParserCallback.Invoke(valueParserCallbackExpression, TargetMatchingCallbackExpression);
        return ParentConfigurationBuilder;
    }
}

public class SingleComponentMatchScenarioBuilder<TTargetValue> : IMatchScenarioBuilder<TTargetValue,
    ParseableAddressComponent, TargetMatchSingleSourceComponentCallback>
{
    public SingleComponentMatchScenarioBuilder(TargetConfigurationBuilder parentConfigurationBuilder,
        Expression<TargetMatchSingleSourceComponentCallback> targetMatchingCallbackExpression,
        ConfigureValueParserCallback<TTargetValue, ParseableAddressComponent, TargetMatchSingleSourceComponentCallback>
            ValueParserConfigurationCallback)
    {
        ParentConfigurationBuilder = parentConfigurationBuilder;
        TargetMatchingCallbackExpression = targetMatchingCallbackExpression;
        ConfigureValueParserCallback = ValueParserConfigurationCallback;
    }

    public Expression<TargetMatchSingleSourceComponentCallback> TargetMatchingCallbackExpression { get; }
    public TargetConfigurationBuilder ParentConfigurationBuilder { get; }

    public ConfigureValueParserCallback<TTargetValue, ParseableAddressComponent,
        TargetMatchSingleSourceComponentCallback> ConfigureValueParserCallback { get; }

    public TargetConfigurationBuilder SetValueParser(
        Expression<ValueParserCallback<TTargetValue, ParseableAddressComponent>> valueParserCallbackExpression)
    {
        ConfigureValueParserCallback.Invoke(valueParserCallbackExpression, TargetMatchingCallbackExpression);
        return ParentConfigurationBuilder;
    }
}

public class MultiComponentMatchScenarioBuilder<TTargetValue> : IMatchScenarioBuilder<TTargetValue,
    ImmutableList<ParseableAddressComponent>, TargetMatchMultipleSourceComponentCallback>
{
    public MultiComponentMatchScenarioBuilder(TargetConfigurationBuilder parentConfigurationBuilder,
        Expression<TargetMatchMultipleSourceComponentCallback> targetMatchingCallbackExpression,
        ConfigureValueParserCallback<TTargetValue, ImmutableList<ParseableAddressComponent>,
            TargetMatchMultipleSourceComponentCallback> valueParserConfigurationCallback)
    {
        ParentConfigurationBuilder = parentConfigurationBuilder;
        TargetMatchingCallbackExpression = targetMatchingCallbackExpression;
        ConfigureValueParserCallback = valueParserConfigurationCallback;
    }

    public Expression<TargetMatchMultipleSourceComponentCallback> TargetMatchingCallbackExpression { get; }
    public TargetConfigurationBuilder ParentConfigurationBuilder { get; }

    public ConfigureValueParserCallback<TTargetValue, ImmutableList<ParseableAddressComponent>,
        TargetMatchMultipleSourceComponentCallback> ConfigureValueParserCallback { get; }

    public TargetConfigurationBuilder SetValueParser(
        Expression<ValueParserCallback<TTargetValue, ImmutableList<ParseableAddressComponent>>>
            valueParserCallbackExpression)
    {
        ConfigureValueParserCallback.Invoke(valueParserCallbackExpression, TargetMatchingCallbackExpression);
        return ParentConfigurationBuilder;
    }
}