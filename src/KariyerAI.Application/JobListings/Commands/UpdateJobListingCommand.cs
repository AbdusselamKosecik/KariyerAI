using FluentValidation;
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

public record UpdateJobListingCommand(
    Guid Id,
    string PositionTitle,
    string Description,
    string? Benefits,
    WorkTypeEnum? WorkType,
    decimal? Salary,
    int? ProvinceId,
    int? DistrictId,
    Guid? PositionId) : IRequest<JobListingDto>;

public class UpdateJobListingCommandValidator : AbstractValidator<UpdateJobListingCommand>
{
    public UpdateJobListingCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("validation.job_listing_id_required");

        RuleFor(x => x.PositionTitle)
            .NotEmpty().WithMessage("validation.position_title_required");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("validation.description_required")
            .MinimumLength(10).WithMessage("validation.description_min_length");
    }
}

public class UpdateJobListingCommandHandler : IRequestHandler<UpdateJobListingCommand, JobListingDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly QualityScoreCalculator _qualityScoreCalculator;

    public UpdateJobListingCommandHandler(
        IApplicationDbContext context,
        ICacheService cacheService,
        QualityScoreCalculator qualityScoreCalculator)
    {
        _context = context;
        _cacheService = cacheService;
        _qualityScoreCalculator = qualityScoreCalculator;
    }

    public async Task<JobListingDto> Handle(UpdateJobListingCommand request, CancellationToken cancellationToken)
    {
        var job = await _context.Jobs
            .Include(j => j.Company)
            .Include(j => j.Province)
            .Include(j => j.District)
            .Include(j => j.Position)
            .FirstOrDefaultAsync(j => j.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Job), request.Id);

        if (job.Status != JobListingStatus.Draft && job.Status != JobListingStatus.Passive)
        {
            throw new BusinessRuleException("errors.listing_update_invalid_status");
        }

        job.PositionTitle = request.PositionTitle;
        job.Description = request.Description;
        job.Benefits = request.Benefits;
        job.WorkType = request.WorkType;
        job.Salary = request.Salary;
        job.ProvinceId = request.ProvinceId;
        job.DistrictId = request.DistrictId;
        job.PositionId = request.PositionId;
        job.UpdatedAt = DateTime.UtcNow;

        job.QualityScore = await _qualityScoreCalculator.CalculateAsync(job, _cacheService);

        if (job.Status == JobListingStatus.Active)
        {
        }

        await _context.SaveChangesAsync(cancellationToken);

        var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == job.CompanyId, cancellationToken);
        job.Company = company!;

        return job.Adapt<JobListingDto>();
    }
}

public class UpdateJobListingMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Job, JobListingDto>()
            .Map(d => d.CompanyName, s => s.Company )
            .Map(d => d.CompanyLogoUrl, s => s.Company )
            .Map(d => d.ProvinceName, s => s.Province  )
            .Map(d => d.DistrictName, s => s.District  )
            .Map(d => d.PositionName, s => s.Position  );
    }
}
