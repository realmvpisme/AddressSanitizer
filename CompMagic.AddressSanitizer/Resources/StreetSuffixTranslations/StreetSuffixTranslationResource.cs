using System.Globalization;
using System.Reflection;
using System.Resources;

namespace CompMagic.AddressSanitizer.Resources.StreetSuffixTranslations;

public static class StreetSuffixTranslationResource
{
    private static readonly ResourceManager _resourceManager;

    static StreetSuffixTranslationResource()
    {
        _resourceManager =
            new ResourceManager("CompMagic.AddressSanitizer.Resources.StreetSuffixTranslations.StreetSuffixTranslations",
                Assembly.GetAssembly(typeof(StreetSuffixTranslationResource)));
    }

    public static Dictionary<string, List<string>> GetAllStreetSuffixes()
    {
        var results = new Dictionary<string, List<string>>();
        var resourceSet = _resourceManager.GetResourceSet(CultureInfo.InvariantCulture, true, false);
        var resourceEnumerator = resourceSet.GetEnumerator();
        using var disposableEnumerator = resourceEnumerator as IDisposable;
        while (resourceEnumerator.MoveNext())
        {
            results.Add(resourceEnumerator.Key.ToString()!, resourceEnumerator.Value!.ToString()!.Split(",").ToList());
        }
     
        return results;
    }

    public static string? GetStreetTranslation(string originalValue)
    {
        var suffixResources = _resourceManager.GetResourceSet(CultureInfo.InvariantCulture, true, false);
        var suffixTranslations = new Dictionary<string, List<string>>();

        var suffixes = suffixResources!.GetEnumerator();
        while(suffixes.MoveNext())
        {
            suffixTranslations.Add(suffixes.Key.ToString()!, suffixes.Value!.ToString()!.Split(",").ToList());
        }

        var replacementSuffix = suffixTranslations.FirstOrDefault(x => x.Key.ToUpper().Equals(originalValue.ToUpper()) ||
                                                                       x.Value.FirstOrDefault(y => y.ToUpper().Equals(originalValue.ToUpper())) != null);
        if (replacementSuffix.Key != null)
        {
            return replacementSuffix.Key;
        }

        return null;
    }
}