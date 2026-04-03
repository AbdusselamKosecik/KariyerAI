using KariyerAI.Application.Common.Interfaces;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace KariyerAI.API.Base;

[ApiController]
public abstract class BaseController : ControllerBase
{
    private ISender? _sender;
    private ICurrentUser? _currentUser;
    private ILoggerFactory? _loggerFactory;
    private IMapper? _mapper;

    protected ISender Sender => _sender ??= HttpContext.RequestServices.GetRequiredService<ISender>();
    protected ICurrentUser CurrentUser => _currentUser ??= HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
    protected ILoggerFactory LoggerFactory => _loggerFactory ??= HttpContext.RequestServices.GetRequiredService<ILoggerFactory>();
    protected IMapper Mapper => _mapper ??= HttpContext.RequestServices.GetRequiredService<IMapper>();
}
