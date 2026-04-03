using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Interfaces;
using MapsterMapper;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Application.Common.Base;

public abstract class BaseRequestHandler<TRequest, TResponse> : IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IServiceProvider _serviceProvider;

    private IApplicationDbContext? _context;
    private ICurrentUser? _currentUser;
    private ICacheService? _cacheService;
    private ILoggerFactory? _loggerFactory;
    private IMediator? _mediator;
    private IMapper? _mapper;

    protected BaseRequestHandler(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected IApplicationDbContext Context => _context ??= _serviceProvider.GetRequiredService<IApplicationDbContext>();
    protected ICurrentUser CurrentUser => _currentUser ??= _serviceProvider.GetRequiredService<ICurrentUser>();
    protected ICacheService CacheService => _cacheService ??= _serviceProvider.GetRequiredService<ICacheService>();
    protected ILoggerFactory Logger => _loggerFactory ??= _serviceProvider.GetRequiredService<ILoggerFactory>();
    protected IMediator Mediator => _mediator ??= _serviceProvider.GetRequiredService<IMediator>();
    protected IMapper Mapper => _mapper ??= _serviceProvider.GetRequiredService<IMapper>();

    protected T Resolve<T>() where T : notnull => _serviceProvider.GetRequiredService<T>();

    public abstract Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
