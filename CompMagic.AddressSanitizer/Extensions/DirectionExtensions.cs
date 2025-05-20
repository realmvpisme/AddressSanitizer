using System.Reflection;
using CompMagic.AddressSanitizer.Attributes;
using CompMagic.AddressSanitizer.Components;
using CompMagic.AddressSanitizer.Enums;
using CompMagic.AddressSanitizer.Exceptions;

namespace CompMagic.AddressSanitizer.Extensions;

public static class DirectionExtensions
{
    public static string GetFullName(this Direction directionValue, bool combineNameWithSpaces = false)
    {
        var fieldInfo = directionValue.GetType().GetField(directionValue.ToString());
        var compassDirectionAttribute = (CompassDirectionAttribute?)fieldInfo?.GetCustomAttribute(typeof(CompassDirectionAttribute));

        if (compassDirectionAttribute == null)
        {
            return directionValue.ToString();
        }

        var nameResult = combineNameWithSpaces
            ? compassDirectionAttribute.Name.Replace(" ", string.Empty)
            : compassDirectionAttribute.Name;

        return nameResult;
    }

    /// <summary>
    ///     Parses a street direction, direction type, and containing subcomponents from a list of street address components.
    ///     Returns null if no directional components are found.
    /// </summary>
    /// <param name="streetAddressComponents"></param>
    /// <returns></returns>
    /// <exception cref="AddressSanitizerException"></exception>

    public static (StreetDirectionType Type, Direction Direction, List<AddressSubComponent> SubComponents)?
        ParseDirection<TComponent>(List<TComponent> streetAddressComponents)
    where TComponent : AddressComponent<string>
    {
        //Extracting directions from a street address string is tricky business. :(

        /*Order of operations is important here. We're looking for the split string directions first because if we search for "SOUTH" in an address string that contains "SOUTH WEST", it will match "SOUTH"
         even though that is not the full street direction.*/

        var potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
            Direction.NE.GetFullName().Split(" ").ToList(), x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                Direction.NW.GetFullName().Split(" ").ToList(), x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                Direction.SE.GetFullName().Split(" ").ToList(), x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                Direction.SW.GetFullName().Split(" ").ToList(), x => x.Index);



        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [nameof(Direction.N)], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [Direction.N.GetFullName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [nameof(Direction.NE)], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [Direction.NE.GetFullName(true)], x => x.Index);


        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [nameof(Direction.E)], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [Direction.E.GetFullName(true)], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [nameof(Direction.SE)], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [Direction.SE.GetFullName(true)], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [nameof(Direction.S)], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [Direction.S.GetFullName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [nameof(Direction.SW)], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [Direction.SW.GetFullName(true)], x => x.Index);


        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [nameof(Direction.W)], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [Direction.W.GetFullName()], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [nameof(Direction.NW)], x => x.Index);

        if (potentialStreetDirection.Count == 0)
            potentialStreetDirection = streetAddressComponents.GetSequentialValueMatches(x => x.Value,
                [Direction.NW.GetFullName(true)], x => x.Index);


        if (potentialStreetDirection.Count == 0) return null;

        KeyValuePair<int, IEnumerable<(int Index, TComponent Item)>>? streetDirection =
            potentialStreetDirection.FirstOrDefault();

        var directionString = string.Join(" ", streetDirection.Value.Value.Select(x => x.Item.Value));

        var streetDirectionParseSuccess =
            TryParseStreetDirection(directionString, out var parsedDirection);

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
        out Direction result)
    {
        switch (str?.ToUpper())
        {
            case "N":
            case "NORTH":
                result = Direction.N;
                return true;

            case "N E":
            case "NORTHEAST":
            case "NORTH EAST":
            case "NE":
                result = Direction.NE;
                return true;

            case "E":
            case "EAST":
                result = Direction.E;
                return true;

            case "SE":
            case "S E":
            case "SOUTHEAST":
            case "SOUTH EAST":
                result = Direction.SE;
                result = Direction.SE;
                return true;

            case "S":
            case "SOUTH":
                result = Direction.S;
                return true;

            case "SW":
            case "S W":
            case "SOUTHWEST":
            case "SOUTH WEST":
                result = Direction.SW;
                return true;

            case "W":
            case "WEST":
                result = Direction.W;
                return true;

            case "NW":
            case "N W":
            case "NORTHWEST":
            case "NORTH WEST":
                result = Direction.NW;
                return true;

            default:
                result = default;
                return false;

        }
    }
}