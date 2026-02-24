using CompMagic.AddressSanitizer.Exceptions;
using CompMagic.AddressSanitizer.Extensions;
using CompMagic.AddressSanitizer.Interfaces;
using CompMagic.AddressSanitizer.Models;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using CompMagic.AddressSanitizer.Enums;

namespace CompMagic.AddressSanitizer;

public class AddressSanitizerOptionsBuilder
{

    private readonly AddressSanitizerOptions _sanitizerOptions = new();

    /// <summary>
    /// Create an instance of <c>AddressSanitizerOptionsBuilder</c> without any settings configured.
    /// </summary>
    /// <returns>AddressSanitizerOptionsBuilder</returns>
    public static AddressSanitizerOptionsBuilder Initialize() => new ();

    /// <summary>
    /// Create an instance of <c>AddressSanitizerOptionsBuilder</c> with default settings configured.
    /// </summary>
    /// <returns>AddressSanitizerOptionsBuilder</returns>
    public static AddressSanitizerOptionsBuilder InitializeWithDefaultSettings() =>
        new DefaultAddressSanitizerOptionsBuilder();

    /// <summary>
    /// Builds and returns a <c>AddressSanitizerOptions</c> instance based on the configured settings.
    /// </summary>
    /// <returns>AddressSanitizerOptions</returns>
    /// <exception cref="AddressSanitizerException"></exception>
    public virtual AddressSanitizerOptions Build()
    {
        if (_sanitizerOptions.TargetMatchScenarios.Count == 0)
        {
            throw new AddressSanitizerException(null, new InvalidOperationException($"No target match scenarios configured. Configure target match scenarios by calling {nameof(ConfigureTarget)}() method.;"));
        }

        if (_sanitizerOptions.TargetValueMarkers.Count == 0)
        {
            throw new AddressSanitizerException(null, new InvalidOperationException($"No target value markers configured. Configure value markers by calling {nameof(AddValueMarker)}() method."));
        }

        if (_sanitizerOptions.ValidCharacterExpression == null)
        {
            throw new AddressSanitizerException(null, new InvalidOperationException($"Valid character expression not configured. Configure the valid character expression by calling {nameof(SetValidCharacterExpression)}() method."));
        }

        return _sanitizerOptions;
    }

    /// <summary>
    /// Sets regular expression to validate allowed characters in all properties of an <c>ISanitizableAddress</c> instance. Any characters not matched will be excluded.
    /// </summary>
    /// <param name="validCharacterExpression"></param>
    public void SetValidCharacterExpression(Regex validCharacterExpression)
    {
        _sanitizerOptions.ValidCharacterExpression = validCharacterExpression;
    }

    /// <summary>
    /// Configures a target property for matching with one or more source property values based on set criteria.
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <param name="targetPropertyExpression">An expression configuring the target property to be matched.</param>
    /// <returns><c>TargetConfigurationBuilder</c></returns>
    public TargetConfigurationBuilder<TKey> ConfigureTarget<TKey>(
        Expression<Func<ISanitizedAddress, TKey>> targetPropertyExpression)
    {
        return new TargetConfigurationBuilder<TKey>(targetPropertyExpression.GetMemberName(),buildMatchScenarios);
    }

    /// <summary>
    /// Configures a string which identifies an adjacent address value. Example: "FLR", "APT", "Building", etc.
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <param name="targetPropertyExpression"></param>
    /// <param name="valueMarker"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public void AddValueMarker<TKey>(Expression<Func<ISanitizedAddress, TKey>> targetPropertyExpression,
        string valueMarker)
    {
        var memberName = targetPropertyExpression.GetMemberName();
        if (string.IsNullOrEmpty(valueMarker)) throw new ArgumentNullException(nameof(valueMarker));

        var markerExists = _sanitizerOptions.TargetValueMarkers.Any(x =>
            x.Key.Equals(memberName) && x.Value.Any(y => y.Equals(valueMarker)));

        if (markerExists) return;

        if (_sanitizerOptions.TargetValueMarkers.ContainsKey(memberName))
            _sanitizerOptions.TargetValueMarkers[memberName].Add(valueMarker);
        else
            _sanitizerOptions.TargetValueMarkers.Add(memberName, [valueMarker]);
    }

    /// <summary>
    /// Returns a list of configured value markers for a given target property.
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <param name="targetPropertyExpression"></param>
    /// <returns></returns>
    public List<string> GetValueMarkers<TKey>(Expression<Func<ISanitizedAddress, TKey>> targetPropertyExpression)
    {
        var valueMarkers = _sanitizerOptions.TargetValueMarkers.Where(x => x.Key.Equals(targetPropertyExpression.GetMemberName()))
            .SelectMany(x => x.Value);
        return valueMarkers.ToList();
    }

    private void buildMatchScenarios(List<ITargetMatchScenario> targetMatchScenarios)
    {
        _sanitizerOptions.TargetMatchScenarios.AddRange(targetMatchScenarios);
    }
}