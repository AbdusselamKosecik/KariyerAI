using Gridify;
using Gridify.EntityFramework;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Application.Common.Models;
using KariyerAI.Domain.Common;
using KariyerAI.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Companies.Queries;

public class GetAllCompaniesQuery() : BaseQueryCommand<PagedResult<CompanyDto>>;

public class GetAllCompaniesQueryHandler : IRequestHandler<GetAllCompaniesQuery, PagedResult<CompanyDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllCompaniesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<CompanyDto>> Handle(GetAllCompaniesQuery request, CancellationToken cancellationToken)
    {
        var result = await _context.Companies
            .AsNoTracking()
            .GridifyAsync(request);

        return new PagedResult<CompanyDto>(
            result.Data.Select(c => c.Adapt<CompanyDto>()).ToList(),
            result.Count,
            request.Page,
            request.PageSize);
    }
}

public class GetAllCompaniesMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Company, CompanyDto>();
    }
}
