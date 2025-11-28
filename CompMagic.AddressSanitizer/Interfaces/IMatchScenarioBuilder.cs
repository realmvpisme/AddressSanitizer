using System.Collections.Immutable;
using System.Linq.Expressions;
using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Models;

namespace CompMagic.AddressSanitizer.Interfaces;

public interface IMatchScenarioBuilder<TTargetMatchingCallback, TValueParserCallback, TTargetValue>
where TTargetMatchingCallback : Delegate
where TValueParserCallback : Delegate
{
    public Expression<TTargetMatchingCallback> TargetMatchingCallbackExpression { get; }
    public TargetConfigurationBuilder<TTargetValue> ParentConfigurationBuilder { get; }
    public ConfigureValueParserCallback<TTargetMatchingCallback, TValueParserCallback> ConfigureValueParserCallback { get; }

    public TargetConfigurationBuilder<TTargetValue> SetValueParser(
        Expression<TValueParserCallback> valueParserCallbackExpression);
}

public delegate TTargetValue ValueParserCallback<out TTargetValue, in TSource>(TSource source);

public delegate TTargetValue RelativeValueParserCallback<out TTargetValue, TSource>(TSource source,
    IEnumerable<TSource> sourceCollection);

public delegate void ConfigureValueParserCallback<TMatchComponentCallback, TValueParserCallback>(
    Expression<TValueParserCallback> valueParserCallbackExpression, Expression<TMatchComponentCallback> targetMatchingCallback)
    where TMatchComponentCallback : Delegate;


public delegate bool TargetMatchCallback(ParseableAddressComponent currentSourceComponent);

public delegate bool TargetRelativeMatchCallback(
    ParseableAddressComponent currentSourceComponent, ImmutableList<ParseableAddressComponent> allSourceComponents);