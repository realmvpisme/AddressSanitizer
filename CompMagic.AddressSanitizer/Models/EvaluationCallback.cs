using CompMagic.AddressSanitizer.Components;

namespace CompMagic.AddressSanitizer.Models;

internal delegate bool EvaluationCallback(ParseableAddressComponent sourceComponent, List<ParseableAddressComponent> allSourceComponents);