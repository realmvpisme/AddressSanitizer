using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Interfaces;
using System.Linq.Expressions;
using System.Runtime.Intrinsics.X86;

namespace CompMagic.AddressSanitizer.Models;

public class TargetConfigurationBuilder
{
    public string TargetPropertyName { get; }
    private readonly Action<List<ITargetMatchScenario>> _buildMatchScenariosCallback;
    private List<ITargetMatchScenario> _targetMatchScenarios = [];


    private int _scenarioOrder = 1;

    


    public TargetConfigurationBuilder(string targetPropertyName, Action<List<ITargetMatchScenario>> buildMatchScenarioCallback)
    {
        TargetPropertyName = targetPropertyName;
        _buildMatchScenariosCallback = buildMatchScenarioCallback;
    }

    /// <summary>
    /// Adds a new target match scenario expression. Will not add a new scenario expression if the input expression is a duplicate of an existing one.
    /// </summary>
    /// <param name="targetMatchCallbackExpression"></param>
    /// <returns></returns>
    public IMatchScenarioBuilder<TTargetValue, ParseableAddressComponent, TargetMatchSingleSourceComponentCallback>
        AddSingleSourceMatchScenario<TTargetValue>(
            Expression<TargetMatchSingleSourceComponentCallback> targetMatchCallbackExpression)
    {
        var builder = new SingleComponentMatchScenarioBuilder<TTargetValue>(this, targetMatchCallbackExpression, createMatchScenario);
        return builder;
    }

    public IMatchScenarioBuilder<TTargetValue, ParseableAddressComponent, TargetMatchingSingleSourceComponentWithAllComponentsCallback>
        AddSingleSourceMatchScenario<TTargetValue>(
            Expression<TargetMatchingSingleSourceComponentWithAllComponentsCallback> targetMatchCallbackExpression)
    {
        var builder =
            new SingleRelationalComponentMatchScenarioBuilder<TTargetValue>(this, targetMatchCallbackExpression,
                createMatchScenario);
        return builder;
    }


    public IMatchScenarioBuilder<TTargetValue, List<ParseableAddressComponent>, TargetMatchMultipleSourceComponentCallback>
        AddMultipleSourceMatchScenario<TTargetValue>(
            Expression<TargetMatchMultipleSourceComponentCallback> matchCallbackExpression)
    {
        var builder = new MultiComponentMatchScenarioBuilder<TTargetValue>(this, matchCallbackExpression, createMatchScenario);
        return builder;
    }


    public void Build() => _buildMatchScenariosCallback.Invoke(_targetMatchScenarios);

    private void createMatchScenario<TTargetValue, TSource, TMatchComponentCallback>(Expression<ValueParserCallback<TTargetValue, TSource>> valueParserCallbackExpression, Expression<TMatchComponentCallback> targetMatchingCallback)
    where TMatchComponentCallback : Delegate
    {
        ITargetMatchScenario targetMatchScenario =
            Activator.CreateInstance<ITargetMatchScenario>();
        targetMatchScenario.TargetProperty = TargetPropertyName;
        targetMatchScenario.MatchCallbackExpression = targetMatchingCallback;
        targetMatchScenario.TargetValueParserCallback = valueParserCallbackExpression;
        targetMatchScenario.Order = _scenarioOrder;
        _scenarioOrder++;
        _targetMatchScenarios.Add(targetMatchScenario);
    }


}

public class SingleRelationalComponentMatchScenarioBuilder<TTargetValue> : IMatchScenarioBuilder<TTargetValue,
    ParseableAddressComponent, TargetMatchingSingleSourceComponentWithAllComponentsCallback>
{
    public Expression<TargetMatchingSingleSourceComponentWithAllComponentsCallback> TargetMatchingCallbackExpression
    {
        get;
    }

    public TargetConfigurationBuilder ParentConfigurationBuilder { get; }
    public ConfigureValueParserCallback<TTargetValue, ParseableAddressComponent, TargetMatchingSingleSourceComponentWithAllComponentsCallback> ConfigureValueParserCallback
    {
        get;
    }

    public SingleRelationalComponentMatchScenarioBuilder(TargetConfigurationBuilder parentConfigurationBuilder,
        Expression<TargetMatchingSingleSourceComponentWithAllComponentsCallback> targetMatchingCallbackExpression,
        ConfigureValueParserCallback<TTargetValue, ParseableAddressComponent,
            TargetMatchingSingleSourceComponentWithAllComponentsCallback> valueParserConfigureValueParserCallback)
    {
        ParentConfigurationBuilder = parentConfigurationBuilder;
        TargetMatchingCallbackExpression = targetMatchingCallbackExpression;
        ConfigureValueParserCallback = valueParserConfigureValueParserCallback;
    }
    public TargetConfigurationBuilder SetValueParser(Expression<ValueParserCallback<TTargetValue, ParseableAddressComponent>> valueParserCallbackExpression)
    {
        ConfigureValueParserCallback.Invoke(valueParserCallbackExpression, TargetMatchingCallbackExpression);
        return ParentConfigurationBuilder;
    }
}

public class SingleComponentMatchScenarioBuilder<TTargetValue> : IMatchScenarioBuilder<TTargetValue, ParseableAddressComponent, TargetMatchSingleSourceComponentCallback> 
{
    public Expression<TargetMatchSingleSourceComponentCallback> TargetMatchingCallbackExpression { get; }
    public TargetConfigurationBuilder ParentConfigurationBuilder { get; }
    public Interfaces.ConfigureValueParserCallback<TTargetValue, ParseableAddressComponent, TargetMatchSingleSourceComponentCallback> ConfigureValueParserCallback
    {
        get;
    }


    public SingleComponentMatchScenarioBuilder(TargetConfigurationBuilder parentConfigurationBuilder, Expression<TargetMatchSingleSourceComponentCallback> targetMatchingCallbackExpression, ConfigureValueParserCallback<TTargetValue, ParseableAddressComponent, TargetMatchSingleSourceComponentCallback> ValueParserConfigurationCallback)
    {
        ParentConfigurationBuilder = parentConfigurationBuilder;
        TargetMatchingCallbackExpression = targetMatchingCallbackExpression;
        ConfigureValueParserCallback = ValueParserConfigurationCallback;
    }

    public TargetConfigurationBuilder SetValueParser(Expression<Interfaces.ValueParserCallback<TTargetValue, ParseableAddressComponent>> valueParserCallbackExpression)
    {
        ConfigureValueParserCallback.Invoke(valueParserCallbackExpression, TargetMatchingCallbackExpression);
        return ParentConfigurationBuilder;
    }
}

public class MultiComponentMatchScenarioBuilder<TTargetValue> : IMatchScenarioBuilder<TTargetValue,
    List<ParseableAddressComponent>, TargetMatchMultipleSourceComponentCallback>
{
    public Expression<TargetMatchMultipleSourceComponentCallback> TargetMatchingCallbackExpression { get; }
    public TargetConfigurationBuilder ParentConfigurationBuilder { get; }
    public ConfigureValueParserCallback<TTargetValue, List<ParseableAddressComponent>, TargetMatchMultipleSourceComponentCallback> ConfigureValueParserCallback
    {
        get;
    }


    public MultiComponentMatchScenarioBuilder(TargetConfigurationBuilder parentConfigurationBuilder,
        Expression<TargetMatchMultipleSourceComponentCallback> targetMatchingCallbackExpression,
        ConfigureValueParserCallback<TTargetValue, List<ParseableAddressComponent>, TargetMatchMultipleSourceComponentCallback> valueParserConfigurationCallback)
    {
        ParentConfigurationBuilder = parentConfigurationBuilder;
        TargetMatchingCallbackExpression = targetMatchingCallbackExpression;
        ConfigureValueParserCallback = valueParserConfigurationCallback;
    }

    public TargetConfigurationBuilder SetValueParser(
        Expression<Interfaces.ValueParserCallback<TTargetValue, List<ParseableAddressComponent>>>
            valueParserCallbackExpression)
    {
        ConfigureValueParserCallback.Invoke(valueParserCallbackExpression, TargetMatchingCallbackExpression);
        return ParentConfigurationBuilder;
    }

}