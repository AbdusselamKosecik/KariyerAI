using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Companies.Commands;

public record UploadLogoCommand(Guid CompanyId, Stream FileStream, string FileName, string ContentType) : IRequest<string>;

public class UploadLogoCommandHandler : IRequestHandler<UploadLogoCommand, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _storage;

    public UploadLogoCommandHandler(IApplicationDbContext context, IFileStorageService storage)
    {
        _context = context;
        _storage = storage;
    }

    public async Task<string> Handle(UploadLogoCommand request, CancellationToken cancellationToken)
    {
        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Id == request.CompanyId, cancellationToken)
            ?? throw new NotFoundException(nameof(Company), request.CompanyId);

        // Delete old logo if exists
        if (!string.IsNullOrEmpty(company.LogoUrl))
        {
            try { await _storage.DeleteAsync("logos", company.LogoUrl.Split('/').Last()); }
            catch { /* ignore if old file doesn't exist */ }
        }

        var extension = Path.GetExtension(request.FileName);
        var objectName = $"{company.Id}{extension}";

        await _storage.UploadAsync("logos", objectName, request.FileStream, request.ContentType);

        company.LogoUrl = $"logos/{objectName}";
        await _context.SaveChangesAsync(cancellationToken);

        return company.LogoUrl;
    }
}
