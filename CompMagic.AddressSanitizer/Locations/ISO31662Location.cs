using System.Reflection;
using CompMagic.AddressSanitizer.Exceptions;

namespace CompMagic.AddressSanitizer.Locations;

/// <summary>
/// A country, state, or province that adheres to ISO3166-2 naming standards.
/// </summary>
public abstract class ISO31662Location : IComparable
{
#pragma warning disable IDE0290
    protected ISO31662Location(int id, string code, string name)
#pragma warning restore IDE0290
    {
        Code = code;
        Id = id;
        Name = name;
    }
    public string Code { get; set; }
    public int Id { get; set; }
    public string Name { get; set; }

    public override string ToString() => Code;


    public override bool Equals(object? obj)
    {
        if (obj is not ISO31662Location otherValue) return false;
        var typeMatches = GetType() == obj.GetType();
        var idMatches = Id.Equals(otherValue.Id);
        return typeMatches && idMatches;
    }

    public int CompareTo(object? obj) => Id.CompareTo(((ISO31662Location?)obj)?.Id);

    public static IEnumerable<T> GetAll<T>()
        where T : ISO31662Location => typeof(T)
        .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly).Select(f => f.GetValue(null))
        .Cast<T>();

    public static bool TryParseFromCode<T>(string? code, bool ignoreCase, out T? parsedValue)
    where T : ISO31662Location
    {
        if (string.IsNullOrEmpty(code))
        {
            parsedValue = null;
            return false;
        }

        var allFields = GetAll<T>();

        parsedValue = ignoreCase
            ? allFields.FirstOrDefault(x => 
                x.Code.ToUpper().Equals(code.ToUpper()))
            : allFields.FirstOrDefault(x => x.Code.Equals(code));
        return parsedValue != null;
    }

    public static bool TryParseFromName<T>(string? name, bool ignoreCase, out T? parsedValue)
    where T : ISO31662Location
    {
        if (string.IsNullOrEmpty(name))
        {
            parsedValue = null;
            return false;
        }
        var allFields = GetAll<T>();

        parsedValue = ignoreCase
            ? allFields.FirstOrDefault(x =>
                x.Name.ToUpper().Equals(name.ToUpper()))
            : allFields.FirstOrDefault(x => x.Name.Equals(name));
        return parsedValue != null;
    }

    public static TLocation Parse<TLocation>(string nameOrCode)
    where TLocation : ISO31662Location
    {
        var parseSuccess = TryParseFromCode(nameOrCode, true, out TLocation? parsedCodeValue);

        if (parseSuccess) return parsedCodeValue!;

        parseSuccess = TryParseFromName(nameOrCode, true, out TLocation? parsedNameValue);
        if (parseSuccess) return parsedNameValue!;

        throw new AddressSanitizerException($"Failed to parse value of type {typeof(TLocation).Name}.");
    }
}