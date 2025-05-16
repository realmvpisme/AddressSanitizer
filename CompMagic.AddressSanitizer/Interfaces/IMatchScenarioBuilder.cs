using System.Collections.Immutable;
using System.Linq.Expressions;
using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Models;

namespace CompMagic.AddressSanitizer.Interfaces;

public interface IMatchScenarioBuilder<TTargetValue, TSource, TTargetMatchingCallback>
where TTargetMatchingCallback : Delegate
{
    public Expression<TTargetMatchingCallback> TargetMatchingCallbackExpression { get; }
    public TargetConfigurationBuilder ParentConfigurationBuilder { get; }
    public ConfigureValueParserCallback<TTargetValue, TSource, TTargetMatchingCallback> ConfigureValueParserCallback { get; }

    public TargetConfigurationBuilder SetValueParser(
        Expression<ValueParserCallback<TTargetValue, TSource>> valueParserCallbackExpression);
}

public delegate TTargetValue ValueParserCallback<out TTargetValue, in TSource>(TSource source);

public delegate void ConfigureValueParserCallback<TTargetValue, TSource, TMatchComponentCallback>(
    Expression<ValueParserCallback<TTargetValue, TSource>> valueParserCallbackExpression, Expression<TMatchComponentCallback> targetMatchingCallback)
    where TMatchComponentCallback : Delegate;


public delegate bool TargetMatchSingleSourceComponentCallback(ParseableAddressComponent currentSourceComponent);

public delegate bool TargetMatchingSingleSourceComponentRelativeCallback(
    ParseableAddressComponent currentSourceComponent, ImmutableList<ParseableAddressComponent> allSourceComponents);

public delegate ImmutableList<ParseableAddressComponent> TargetMatchMultipleSourceComponentCallback(
    ImmutableList<ParseableAddressComponent> allSourceComponents);
