using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CompMagic.AddressSanitizer.Extensions;

internal static class EnumExtensions
{
    public static string GetDisplayName(this Enum value)
    {
        var fieldInfo = value.GetType().GetField(value.ToString());
        var attributes = fieldInfo?.GetCustomAttributes(false);
        var displayAttribute = attributes?.OfType<DisplayAttribute>().FirstOrDefault();
        return displayAttribute?.Name ?? value.ToString();
    }

    public static bool IsDeclaredByValueOrDisplayName<TEnum>(string? valueOrDisplayName, bool ignoreCase)
        where TEnum : struct, Enum =>
        TryParseValueThenDisplayName(valueOrDisplayName, ignoreCase, out TEnum _);
    public static bool TryParseValueThenDisplayName<TEnum>(string? valueOrDisplayName, bool ignoreCase,
        out TEnum parsedValue)
        where TEnum : struct, Enum
    {
        if (string.IsNullOrEmpty(valueOrDisplayName))
        {
            parsedValue = default;
            return false;
        }

        var parseValueSuccess = Enum.TryParse(valueOrDisplayName, ignoreCase, out TEnum parsedEnumResult);
        if (parseValueSuccess && Enum.IsDefined(parsedEnumResult))
        {
            parsedValue = parsedEnumResult;
            return true;
        }

        var parseDisplayNameSuccess = TryParseDisplayName(valueOrDisplayName, ignoreCase, out TEnum parsedDisplayNameResult);
        if (parseDisplayNameSuccess && Enum.IsDefined(parsedDisplayNameResult))
        {
            parsedValue = parsedDisplayNameResult;
            return true;
        }

        parsedValue = default;
        return false;
    }

    public static bool TryParseDisplayName<TEnum>(string? name, bool ignoreCase, out TEnum parsedValue)
        where TEnum : struct, Enum
    {

        if (string.IsNullOrEmpty(name))
        {
            parsedValue = default;
            return false;
        }

        var members = typeof(TEnum).GetMembers().Where(m => m.DeclaringType == typeof(TEnum)).ToList();
        foreach (var member in members)
        {
            var selectedAttribute = member.GetCustomAttribute(typeof(DisplayAttribute));
            if (selectedAttribute == null)
            {
                var enumParseSuccess = Enum.TryParse(name, ignoreCase, out TEnum parsedEnum);
                if (enumParseSuccess && Enum.IsDefined(parsedEnum))
                {
                    parsedValue = parsedEnum;
                    return true;
                }

                continue;
            }

            string? attributeValue = ((DisplayAttribute)selectedAttribute!).Name;


            if (attributeValue?.ToLower() == name.ToLower())
            {
                parsedValue = (TEnum)Enum.Parse(typeof(TEnum), member.Name, ignoreCase);
                return true;
            }
        }

        parsedValue = default;
        return false;
    }
}