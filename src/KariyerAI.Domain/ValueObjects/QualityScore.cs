namespace KariyerAI.Domain.ValueObjects;

public static class QualityScore
{
    public const byte MaxScore = 5;

    public static byte Clamp(byte score)
    {
        return score > MaxScore ? MaxScore : score;
    }
}
