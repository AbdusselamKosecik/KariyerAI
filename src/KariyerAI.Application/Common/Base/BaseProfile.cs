using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Interfaces;
using Mapster;
using MediatR; 
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace KariyerAI.API.Base;
 
public abstract class BaseProfile : IRegister
{
    private readonly IServiceProvider _serviceProvider;

    private ICurrentUser? _currentUser; 
    private ICacheService? _cacheService;  

    protected BaseProfile(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected ICurrentUser CurrentUser => _currentUser ??= _serviceProvider.GetRequiredService<ICurrentUser>(); 
    protected ICacheService CacheService => _cacheService ??= _serviceProvider.GetRequiredService<ICacheService>();  
    public abstract void Register(TypeAdapterConfig config);

}
