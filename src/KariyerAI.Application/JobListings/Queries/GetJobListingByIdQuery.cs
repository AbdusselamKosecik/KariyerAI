using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.JobListings.Queries;

public record GetJobListingByIdQuery(Guid Id) : IRequest<JobListingDto>;

public class GetJobListingByIdQueryHandler : IRequestHandler<GetJobListingByIdQuery, JobListingDto>
{
    private readonly IApplicationDbContext _context;

    public GetJobListingByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<JobListingDto> Handle(GetJobListingByIdQuery request, CancellationToken cancellationToken)
    {
        var listing = await _context.Jobs
            .Include(j => j.Company)
            .Include(j => j.Province)
            .Include(j => j.District)
            .Include(j => j.Position)
            .AsNoTracking()
            .FirstOrDefaultAsync(j => j.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Job), request.Id);

        return listing.Adapt<JobListingDto>();
    }
}

public class GetJobListingByIdMappingProfile : IRegister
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
