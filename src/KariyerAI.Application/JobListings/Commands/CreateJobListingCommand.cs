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

public record CreateJobListingCommand(
    Guid CompanyId,
    string PositionTitle,
    string Description,
    string? Benefits,
    WorkTypeEnum? WorkType,
    decimal? Salary,
    int? ProvinceId,
    int? DistrictId,
    Guid? PositionId) : IRequest<JobListingDto>;

public class CreateJobListingCommandValidator : AbstractValidator<CreateJobListingCommand>
{
    public CreateJobListingCommandValidator()
    {
        RuleFor(x => x.CompanyId)
            .NotEmpty().WithMessage("validation.company_id_required");

        RuleFor(x => x.PositionTitle)
            .NotEmpty().WithMessage("validation.position_title_required");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("validation.description_required")
            .MinimumLength(10).WithMessage("validation.description_min_length");
    }
}

public class CreateJobListingCommandHandler : IRequestHandler<CreateJobListingCommand, JobListingDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly QualityScoreCalculator _qualityScoreCalculator;

    public CreateJobListingCommandHandler(
        IApplicationDbContext context,
        ICacheService cacheService,
        QualityScoreCalculator qualityScoreCalculator)
    {
        _context = context;
        _cacheService = cacheService;
        _qualityScoreCalculator = qualityScoreCalculator;
    }

    public async Task<JobListingDto> Handle(CreateJobListingCommand request, CancellationToken cancellationToken)
    {
        var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == request.CompanyId, cancellationToken)
            ?? throw new NotFoundException(nameof(Company), request.CompanyId);

        var job = new Job
        {
            Id = Guid.CreateVersion7(),
            CompanyId = request.CompanyId,
            PositionTitle = request.PositionTitle,
            Description = request.Description,
            Benefits = request.Benefits,
            WorkType = request.WorkType,
            Salary = request.Salary,
            ProvinceId = request.ProvinceId,
            DistrictId = request.DistrictId,
            PositionId = request.PositionId,
            Status = JobListingStatus.Draft,
            ViewCount = 0,
            CreatedAt = DateTime.UtcNow
        };

        job.QualityScore = await _qualityScoreCalculator.CalculateAsync(job, _cacheService);

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync(cancellationToken);

        job.Company = company;
        return job.Adapt<JobListingDto>();
    }
}

public class CreateJobListingMappingProfile : IRegister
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
