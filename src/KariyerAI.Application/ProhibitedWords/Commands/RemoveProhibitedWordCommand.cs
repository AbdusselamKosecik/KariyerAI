using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.ProhibitedWords.Commands;

public record RemoveProhibitedWordCommand(Guid Id) : IRequest;

public class RemoveProhibitedWordCommandHandler : IRequestHandler<RemoveProhibitedWordCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    public RemoveProhibitedWordCommandHandler(
        IApplicationDbContext context,
        ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task Handle(RemoveProhibitedWordCommand request, CancellationToken cancellationToken)
    {
        var word = await _context.ProhibitedWords
            .FirstOrDefaultAsync(w => w.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ProhibitedWord), request.Id);

        _context.ProhibitedWords.Remove(word);
        await _context.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveAsync("prohibited_words");
    }
}
