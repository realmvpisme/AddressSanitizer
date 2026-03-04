using System.ComponentModel.DataAnnotations;
using CompMagic.AddressSanitizer.Attributes;

namespace CompMagic.AddressSanitizer.Enums;

public enum Direction
{
    [CompassDirection(Type = DirectionType.Cardinal, Name = "NORTH")]
    N,
    [CompassDirection(Type = DirectionType.Intercardinal, Name = "NORTH EAST")]
    NE,
    [CompassDirection(Type = DirectionType.Cardinal, Name = "EAST")]
    E,
    [CompassDirection(Type = DirectionType.Intercardinal, Name = "SOUTH EAST")]
    SE,
    [CompassDirection(Type = DirectionType.Cardinal, Name = "SOUTH")]
    S,
    [CompassDirection(Type = DirectionType.Intercardinal, Name = "SOUTH WEST")]
    SW,
    [CompassDirection(Type = DirectionType.Cardinal, Name = "WEST")]
    W,
    [CompassDirection(Type = DirectionType.Intercardinal, Name = "NORTH WEST")]
    NW
}