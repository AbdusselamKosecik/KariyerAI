using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.JobListings.Commands;

public record DeactivateJobListingCommand(Guid Id) : IRequest;

public class DeactivateJobListingCommandHandler : IRequestHandler<DeactivateJobListingCommand>
{
    private readonly IApplicationDbContext _context;

    public DeactivateJobListingCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeactivateJobListingCommand request, CancellationToken cancellationToken)
    {
        var job = await _context.Jobs
            .FirstOrDefaultAsync(j => j.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Job), request.Id);

        job.Status = JobListingStatus.Passive;
        job.UpdatedAt = DateTime.UtcNow;


        await _context.SaveChangesAsync(cancellationToken);
    }
}
