using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.JobListings.Commands;

public record IncrementViewCountCommand(
    Guid JobListingId,
    string? IpAddress) : IRequest;

public class IncrementViewCountCommandHandler : IRequestHandler<IncrementViewCountCommand>
{
    private readonly IApplicationDbContext _context;

    public IncrementViewCountCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(IncrementViewCountCommand request, CancellationToken cancellationToken)
    {
        var job = await _context.Jobs
            .FirstOrDefaultAsync(j => j.Id == request.JobListingId, cancellationToken)
            ?? throw new NotFoundException(nameof(Job), request.JobListingId);

        job.ViewCount += 1;

        var view = new JobListingView
        {
            Id = Guid.CreateVersion7(),
            JobListingId = job.Id,
            ViewedAt = DateTime.UtcNow,
            IpAddress = request.IpAddress
        };

        _context.JobListingViews.Add(view);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
