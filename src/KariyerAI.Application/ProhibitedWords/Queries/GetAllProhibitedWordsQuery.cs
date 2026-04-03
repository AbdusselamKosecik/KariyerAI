using KariyerAI.Domain.Interfaces;
using MediatR;

namespace KariyerAI.Application.ProhibitedWords.Queries;

public record GetAllProhibitedWordsQuery : IRequest<List<string>>;

public class GetAllProhibitedWordsQueryHandler : IRequestHandler<GetAllProhibitedWordsQuery, List<string>>
{
    private readonly ICacheService _cacheService;

    public GetAllProhibitedWordsQueryHandler(ICacheService cacheService)
    {
        _cacheService = cacheService;
    }

    public async Task<List<string>> Handle(GetAllProhibitedWordsQuery request, CancellationToken cancellationToken)
    {
        var words = await _cacheService.GetProhibitedWordsAsync();
        return words.ToList();
    }
}
