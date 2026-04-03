using FluentValidation;
using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Enums;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.AI.Commands;

public record EditContentWithAiCommand(
    Guid CompanyId,
    string PositionTitle,
    string Description,
    string? Benefits,
    string? WorkType,
    decimal? Salary) : IRequest<AiResponseDto>;

public class EditContentWithAiCommandValidator : AbstractValidator<EditContentWithAiCommand>
{
    public EditContentWithAiCommandValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("validation.content_required");
        RuleFor(x => x.PositionTitle)
            .NotEmpty().WithMessage("validation.position_title_required");
    }
}

public class EditContentWithAiCommandHandler : IRequestHandler<EditContentWithAiCommand, AiResponseDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IAiService _aiService;
    private readonly ICacheService _cacheService;

    public EditContentWithAiCommandHandler(
        IApplicationDbContext context,
        IAiService aiService,
        ICacheService cacheService)
    {
        _context = context;
        _aiService = aiService;
        _cacheService = cacheService;
    }

    public async Task<AiResponseDto> Handle(EditContentWithAiCommand request, CancellationToken cancellationToken)
    {
        var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == request.CompanyId, cancellationToken)
            ?? throw new NotFoundException(nameof(Company), request.CompanyId);

        if (company.AiCredits <= 0)
            throw new BusinessRuleException("errors.ai_credits_exhausted");

        var prohibitedWords = await _cacheService.GetProhibitedWordsAsync();
        var prohibitedWordsList = string.Join(", ", prohibitedWords);

        var jobContext = $"Pozisyon: {request.PositionTitle}";
        if (!string.IsNullOrWhiteSpace(request.Benefits))
            jobContext += $"\nYan Haklar: {request.Benefits}";
        if (!string.IsNullOrWhiteSpace(request.WorkType))
            jobContext += $"\nÇalışma Türü: {request.WorkType}";
        if (request.Salary.HasValue)
            jobContext += $"\nÜcret: {request.Salary:N0} TL";

        var systemPrompt = $"""
            Sen profesyonel bir iş ilanı içerik editörüsün.
            Aşağıdaki iş ilanı açıklamasını daha profesyonel, açık ve çekici hale getir.
            İlan bilgileri:
            {jobContext}

            ÖNEMLİ: Şu kelimeleri ASLA kullanma: {prohibitedWordsList}
            Sadece düzenlenmiş açıklama metnini döndür, başka açıklama ekleme.
            """;

        var aiResponse = await _aiService.SendPromptAsync(systemPrompt, request.Description);

        company.AiCredits -= 1;

        var transaction = new AiCreditTransaction
        {
            Id = Guid.CreateVersion7(),
            CompanyId = company.Id,
            Amount = -1,
            TransactionType = CreditTransactionType.Consumed,
            FeatureType = AiFeatureType.ContentEdit,
            Description = $"AI edit: {request.PositionTitle}",
            AiPrompt = request.Description,
            AiResponse = aiResponse,
            CreatedAt = DateTime.UtcNow
        };

        _context.AiCreditTransactions.Add(transaction);
        await _context.SaveChangesAsync(cancellationToken);

        return new AiResponseDto(aiResponse, company.AiCredits);
    }
}
