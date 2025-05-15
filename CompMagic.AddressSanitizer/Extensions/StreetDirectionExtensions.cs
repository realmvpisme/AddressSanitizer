using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Exceptions;

namespace CompMagic.AddressSanitizer.Extensions;

[Obsolete]
public static class StreetDirectionExtensions
{
    /// <summary>
    ///     Parses a street direction, direction type, and containing subcomponents from a list of street address components.
    ///     Returns null if no directional components are found.
    /// </summary>
    /// <param name="streetAddressComponents"></param>
    /// <returns></returns>
    /// <exception cref="AddressSanitizerException"></exception>
    public static (StreetDirectionType Type, StreetDirection Direction, List<AddressSubComponent> SubComponents)?
        ParseStreetDirection<TComponent>(List<TComponent> streetAddressComponents)
    where TComponent : AddressComponent<string>
    {
        //Extracting directions from a street address string is tricky business. :(

        /*Order of operations is important here. We're looking for the split string directions first because if we search for "SOUTH" in an address string that contains "SOUTH WEST", it will match "SOUTH"
         even though that is not the full street direction.*/

        var potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
            ["NORTH", "EAST"], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                ["NORTH", "WEST"], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                ["SOUTH", "EAST"], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                ["SOUTH", "WEST"], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.N.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.N.GetDisplayName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.NE.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.NE.GetDisplayName()], x => x.Index);


        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.E.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.E.GetDisplayName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.SE.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.SE.GetDisplayName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.S.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.S.GetDisplayName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.SW.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.SW.GetDisplayName()], x => x.Index);


        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.W.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.W.GetDisplayName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.NW.ToString()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [StreetDirection.NW.GetDisplayName()], x => x.Index);


        if (potentialStreetDirection.Count == 0) return null;

        KeyValuePair<int, IEnumerable<(int Index, TComponent Item)>>? streetDirection =
            potentialStreetDirection.FirstOrDefault();

        var directionString = string.Join(" ", streetDirection.Value.Value.Select(x => x.Item.Value));

        var streetDirectionParseSuccess =
            StreetDirectionExtensions.TryParseStreetDirection(directionString, out var parsedDirection);

        if (!streetDirectionParseSuccess)
            throw new AddressSanitizerException("A street direction was found but could not be parsed.");


        var medianCharacterIndex = streetAddressComponents.SelectMany(x => x.SubComponents)
            .Select(y => y.CharacterIndex).ToList().Median();

        var firstStreetDirectionCharacterIndex = streetDirection.Value.Value.SelectMany(x => x.Item.SubComponents)
            .First().CharacterIndex;

        var containingSubComponents =
            streetDirection.Value.Value.Select(x => x.Item).SelectMany(y => y.SubComponents);

        var directionType = firstStreetDirectionCharacterIndex < medianCharacterIndex
            ? StreetDirectionType.Prefix
            : StreetDirectionType.Suffix;

        return (directionType, parsedDirection, containingSubComponents.ToList());
    }

    public static bool TryParseStreetDirection(string? str,
        out StreetDirection result)
    {
        switch (str?.ToUpper())
        {
            case "N":
            case "NORTH":
                result = StreetDirection.N;
                return true;

            case "N E":
            case "NORTHEAST":
            case "NORTH EAST":
            case "NE":
                result = StreetDirection.NE;
                return true;

            case "E":
            case "EAST":
                result = StreetDirection.E;
                return true;

            case "SE":
            case "S E":
            case "SOUTHEAST":
            case "SOUTH EAST":
                result = StreetDirection.SE;
                result = StreetDirection.SE;
                return true;

            case "S":
            case "SOUTH":
                result = StreetDirection.S;
                return true;

            case "SW":
            case "S W":
            case "SOUTHWEST":
            case "SOUTH WEST":
                result = StreetDirection.SW;
                return true;

            case "W":
            case "WEST":
                result = StreetDirection.W;
                return true;

            case "NW":
            case "N W":
            case "NORTHWEST":
            case "NORTH WEST":
                result = StreetDirection.NW;
                return true;

            default:
                result = default;
                return false;

        }
    }
}