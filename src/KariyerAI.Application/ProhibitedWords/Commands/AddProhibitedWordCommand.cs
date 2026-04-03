using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Common;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.ProhibitedWords.Commands;

public record AddProhibitedWordCommand(string Word) : IRequest<Guid>;

public class AddProhibitedWordCommandHandler : IRequestHandler<AddProhibitedWordCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    public AddProhibitedWordCommandHandler(
        IApplicationDbContext context,
        ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<Guid> Handle(AddProhibitedWordCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.ProhibitedWords
            .AnyAsync(w => w.Word.ToLower() == request.Word.ToLower().Trim(), cancellationToken);

        if (exists)
            throw new BusinessRuleException("errors.prohibited_word_already_exists");

        var word = new ProhibitedWord
        {
            Id = Guid.CreateVersion7(),
            Word = request.Word.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.ProhibitedWords.Add(word);
        await _context.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveAsync(CacheKeys.ProhibitedWords);

        return word.Id;
    }
}
