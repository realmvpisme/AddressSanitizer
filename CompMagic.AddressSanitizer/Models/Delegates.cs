using CompMagic.AddressSanitizer.Components;

namespace CompMagic.AddressSanitizer.Models;

internal delegate bool EvaluationCallback(ParseableAddressComponent sourceComponent, List<ParseableAddressComponent> allSourceComponents);

internal delegate TTargetValue StringValueConversionDelegate<TTargetValue>(string sourceValue);
internal delegate TTargetValue AddressComponentConversionDelegate<TTargetValue, TSourceComponent>(List<TSourceComponent> sourceComponents)
    where TSourceComponent : AddressComponent<string>;