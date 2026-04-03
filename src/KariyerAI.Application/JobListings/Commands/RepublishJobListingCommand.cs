using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Application.Services;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Enums;
using KariyerAI.Domain.Interfaces;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.JobListings.Commands;

public record RepublishJobListingCommand(Guid Id) : IRequest<JobListingDto>;

public class RepublishJobListingCommandHandler : IRequestHandler<RepublishJobListingCommand, JobListingDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly QualityScoreCalculator _qualityScoreCalculator;

    public RepublishJobListingCommandHandler(
        IApplicationDbContext context,
        ICacheService cacheService,
        QualityScoreCalculator qualityScoreCalculator)
    {
        _context = context;
        _cacheService = cacheService;
        _qualityScoreCalculator = qualityScoreCalculator;
    }

    public async Task<JobListingDto> Handle(RepublishJobListingCommand request, CancellationToken cancellationToken)
    {
        var job = await _context.Jobs
            .Include(j => j.Company)
            .Include(j => j.Province)
            .Include(j => j.District)
            .Include(j => j.Position)
            .FirstOrDefaultAsync(j => j.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Job), request.Id);

        if (job.Status != JobListingStatus.Passive && job.Status != JobListingStatus.Expired)
        {
            throw new BusinessRuleException("errors.listing_republish_invalid_status");
        }

        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Id == job.CompanyId, cancellationToken)
            ?? throw new NotFoundException(nameof(Company), job.CompanyId);

        if (company.PublishingRightsCount <= 0)
        {
            throw new BusinessRuleException("errors.publishing_rights_exhausted");
        }

        job.QualityScore = await _qualityScoreCalculator.CalculateAsync(job, _cacheService);

        job.Status = JobListingStatus.Active;
        job.PublishedAt = DateTime.UtcNow;
        job.ExpiresAt = DateTime.UtcNow.AddDays(15);
        job.UpdatedAt = DateTime.UtcNow;

        company.PublishingRightsCount -= 1;

        var creditTransaction = new ListingCreditTransaction
        {
            Id = Guid.CreateVersion7(),
            CompanyId = company.Id,
            JobListingId = job.Id,
            Amount = -1,
            TransactionType = CreditTransactionType.Consumed,
            Description = $"Publishing credit consumed for republishing listing '{job.PositionTitle}'.",
            CreatedAt = DateTime.UtcNow
        };

        _context.ListingCreditTransactions.Add(creditTransaction);

        await _context.SaveChangesAsync(cancellationToken);

        return job.Adapt<JobListingDto>();
    }
}

public class RepublishJobListingMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Job, JobListingDto>()
            .Map(d => d.CompanyName, s => s.Company != null ? s.Company.CompanyName : null)
            .Map(d => d.CompanyLogoUrl, s => s.Company != null ? s.Company.LogoUrl : null)
            .Map(d => d.ProvinceName, s => s.Province != null ? s.Province.Name : null)
            .Map(d => d.DistrictName, s => s.District != null ? s.District.Name : null)
            .Map(d => d.PositionName, s => s.Position != null ? s.Position.Name : null);
    }
}
