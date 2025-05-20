using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Interfaces;
using System.Linq.Expressions;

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
    public IMatchScenarioBuilder<TargetMatchCallback, ValueParserCallback<TTargetValue, ParseableAddressComponent>>
        AddSourceMatchScenario<TTargetValue>(
            Expression<TargetMatchCallback> targetMatchCallbackExpression)
    {
        var builder =
            new SingleComponentMatchScenarioBuilder<TTargetValue>(this, targetMatchCallbackExpression,
                createMatchScenario);
        return builder;
    }

    public IMatchScenarioBuilder<TargetRelativeMatchCallback, RelativeValueParserCallback<TTargetValue, ParseableAddressComponent>>
        AddSourceMatchScenario<TTargetValue>(
            Expression<TargetRelativeMatchCallback> targetMatchCallbackExpression)
    {
        var builder =
            new SingleRelationalComponentMatchScenarioBuilder<TTargetValue>(this, targetMatchCallbackExpression,
                createMatchScenario);
        return builder;
    }


    public void Build()
    {
        _buildMatchScenariosCallback.Invoke(_targetMatchScenarios);
    }

    private void createMatchScenario<TMatchComponentCallback, TValueParserCallback>(
        Expression<TValueParserCallback> valueParserCallbackExpression,
        Expression<TMatchComponentCallback> targetMatchingCallback)
        where TMatchComponentCallback : Delegate
    where TValueParserCallback : Delegate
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

public class SingleRelationalComponentMatchScenarioBuilder<TTargetValue> : IMatchScenarioBuilder<TargetRelativeMatchCallback, RelativeValueParserCallback<TTargetValue, ParseableAddressComponent>>
{
    public SingleRelationalComponentMatchScenarioBuilder(TargetConfigurationBuilder parentConfigurationBuilder,
        Expression<TargetRelativeMatchCallback> targetMatchingCallbackExpression,
        ConfigureValueParserCallback<TargetRelativeMatchCallback, RelativeValueParserCallback<TTargetValue, ParseableAddressComponent>> valueParserConfigureValueParserCallback)
    {
        ParentConfigurationBuilder = parentConfigurationBuilder;
        TargetMatchingCallbackExpression = targetMatchingCallbackExpression;
        ConfigureValueParserCallback = valueParserConfigureValueParserCallback;
    }

    public Expression<TargetRelativeMatchCallback> TargetMatchingCallbackExpression { get; }

    public TargetConfigurationBuilder ParentConfigurationBuilder { get; }
    public ConfigureValueParserCallback<TargetRelativeMatchCallback, RelativeValueParserCallback<TTargetValue, ParseableAddressComponent>> ConfigureValueParserCallback
    {
        get;
    }

    public TargetConfigurationBuilder SetValueParser(Expression<RelativeValueParserCallback<TTargetValue, ParseableAddressComponent>> valueParserCallbackExpression)
    {
        ConfigureValueParserCallback.Invoke(valueParserCallbackExpression, TargetMatchingCallbackExpression);
        return ParentConfigurationBuilder;
    }
}

public class SingleComponentMatchScenarioBuilder<TTargetValue> : IMatchScenarioBuilder<TargetMatchCallback, ValueParserCallback<TTargetValue, ParseableAddressComponent>>
{
    public SingleComponentMatchScenarioBuilder(TargetConfigurationBuilder parentConfigurationBuilder,
        Expression<TargetMatchCallback> targetMatchingCallbackExpression,
        ConfigureValueParserCallback<TargetMatchCallback, ValueParserCallback<TTargetValue, ParseableAddressComponent>>
            ValueParserConfigurationCallback)
    {
        ParentConfigurationBuilder = parentConfigurationBuilder;
        TargetMatchingCallbackExpression = targetMatchingCallbackExpression;
        ConfigureValueParserCallback = ValueParserConfigurationCallback;
    }

    public Expression<TargetMatchCallback> TargetMatchingCallbackExpression { get; }
    public TargetConfigurationBuilder ParentConfigurationBuilder { get; }
    public ConfigureValueParserCallback<TargetMatchCallback, ValueParserCallback<TTargetValue, ParseableAddressComponent>> ConfigureValueParserCallback
    {
        get;
    }


    public TargetConfigurationBuilder SetValueParser(
        Expression<ValueParserCallback<TTargetValue, ParseableAddressComponent>> valueParserCallbackExpression)
    {
        ConfigureValueParserCallback.Invoke(valueParserCallbackExpression, TargetMatchingCallbackExpression);
        return ParentConfigurationBuilder;
    }
}