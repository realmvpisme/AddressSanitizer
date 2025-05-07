using CompMagic.AddressSanitizer.Enums;

namespace CompMagic.AddressSanitizer.Models;

public struct TargetEvaluationScore(AddressComponentType targetType, int score)
{
    public AddressComponentType TargetType { get; set; } = targetType;
    public int Score { get; set; } = score;
}