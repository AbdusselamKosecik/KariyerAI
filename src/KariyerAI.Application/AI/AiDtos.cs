using KariyerAI.Domain.Enums;

namespace KariyerAI.Application.AI;

public record AiResponseDto(
    string Content,
    int CreditsRemaining);

public record AiCreditDto(
    Guid Id,
    int Amount,
    CreditTransactionType TransactionType,
    AiFeatureType? FeatureType,
    string? Description,
    DateTime CreatedAt);
