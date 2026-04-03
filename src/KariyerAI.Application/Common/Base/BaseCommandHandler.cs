using MediatR;

namespace KariyerAI.Application.Common.Base;

public abstract class BaseCommandHandler<TRequest> : BaseRequestHandler<TRequest, Unit>
    where TRequest : IRequest<Unit>
{
    protected BaseCommandHandler(IServiceProvider serviceProvider) : base(serviceProvider) { }
}
