namespace KariyerAI.Domain.ValueObjects;

public static class QualityScore
{
    public static byte Calculate(bool hasWorkType, bool hasSalary, bool hasBenefits, bool hasNoProhibitedWords)
    {
        byte score = 0;

        if (hasWorkType) score += 1;
        if (hasSalary) score += 1;
        if (hasBenefits) score += 1;
        if (hasNoProhibitedWords) score += 2;

        return score;
    }
}
