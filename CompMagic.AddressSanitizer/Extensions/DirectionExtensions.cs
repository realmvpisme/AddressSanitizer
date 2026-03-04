using System.Reflection;
using CompMagic.AddressSanitizer.Attributes;
using CompMagic.AddressSanitizer.Enums;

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