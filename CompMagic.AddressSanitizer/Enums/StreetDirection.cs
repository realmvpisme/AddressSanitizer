using System.ComponentModel.DataAnnotations;

namespace CompMagic.AddressSanitizer.Enums;

public enum StreetDirection
{
    [Display(Name = "NORTH")]
    N,
    [Display(Name = "NORTHEAST")]
    NE,
    [Display(Name = "EAST")]
    E,
    [Display(Name = "SOUTHEAST")]
    SE,
    [Display(Name = "SOUTH")]
    S,
    [Display(Name = "SOUTHWEST")]
    SW,
    [Display(Name = "WEST")]
    W,
    [Display(Name = "NORTHWEST")]
    NW
}