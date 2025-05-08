using CompMagic.AddressSanitizer.Enums;

namespace CompMagic.AddressSanitizer.Models;

public struct TargetEvaluationScore(AddressComponentType targetType, int score) : IComparable<TargetEvaluationScore>
{
    public AddressComponentType TargetType { get; set; } = targetType;
    public int Score { get; set; } = score;

    public int CompareTo(TargetEvaluationScore other)
    {
        var targetTypeComparison = TargetType.CompareTo(other.TargetType);
        if (targetTypeComparison != 0) return targetTypeComparison;
        return Score.CompareTo(other.Score);
    }
}