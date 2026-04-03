using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.JobListings.Commands;

public record UploadJobImageCommand(Guid JobId, Guid CompanyId, Stream FileStream, string FileName, string ContentType) : IRequest<string>;

public class UploadJobImageCommandHandler : IRequestHandler<UploadJobImageCommand, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _storage;

    public UploadJobImageCommandHandler(IApplicationDbContext context, IFileStorageService storage)
    {
        _context = context;
        _storage = storage;
    }

    public async Task<string> Handle(UploadJobImageCommand request, CancellationToken cancellationToken)
    {
        var job = await _context.Jobs
            .FirstOrDefaultAsync(j => j.Id == request.JobId && j.CompanyId == request.CompanyId, cancellationToken)
            ?? throw new NotFoundException(nameof(Job), request.JobId);

        // Delete old image if exists
        if (!string.IsNullOrEmpty(job.ImageUrl))
        {
            try { await _storage.DeleteAsync("job-images", job.ImageUrl.Split('/').Last()); }
            catch { /* ignore */ }
        }

        var extension = Path.GetExtension(request.FileName);
        var objectName = $"{job.Id}{extension}";

        await _storage.UploadAsync("job-images", objectName, request.FileStream, request.ContentType);

        job.ImageUrl = $"job-images/{objectName}";
        await _context.SaveChangesAsync(cancellationToken);

        return job.ImageUrl;
    }
}
