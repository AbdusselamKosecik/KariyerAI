using KariyerAI.API.Base;
using KariyerAI.Application.AI.Queries;
using KariyerAI.Application.Companies.Commands;
using KariyerAI.Application.Companies.Queries;
using KariyerAI.Application.JobListings.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KariyerAI.API.Controllers.Admin;

[Route("api/admin/companies")]
[Authorize(Policy = "Admin")]
public class AdminCompaniesController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAllCompanies([FromQuery] GetAllCompaniesQuery query)
    {
        var result = await Sender.Send(query);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetCompany(Guid id)
    {
        var result = await Sender.Send(new GetCompanyByIdQuery(id));
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateCompany(Guid id, [FromBody] UpdateCompanyCommand command)
    {
        var result = await Sender.Send(command with { Id = id });
        return Ok(result);
    }

    [HttpGet("{id:guid}/dashboard")]
    public async Task<IActionResult> GetDashboard(Guid id)
    {
        var result = await Sender.Send(new GetCompanyDashboardQuery(id));
        return Ok(result);
    }

    [HttpPost("{id:guid}/credits/listing")]
    public async Task<IActionResult> AddListingCredits(Guid id, [FromBody] AddCreditsCommand command)
    {
        var result = await Sender.Send(command with { CompanyId = id, CreditType = "listing" });
        return Ok(result);
    }

    [HttpPost("{id:guid}/credits/ai")]
    public async Task<IActionResult> AddAiCredits(Guid id, [FromBody] AddCreditsCommand command)
    {
        var result = await Sender.Send(command with { CompanyId = id, CreditType = "ai" });
        return Ok(result);
    }

    [HttpGet("{id:guid}/listings")]
    public async Task<IActionResult> GetListings(Guid id, [FromQuery] GetJobListingsByCompanyQuery query)
    {
        query.CompanyId = id;
        var result = await Sender.Send(query);
        return Ok(result);
    }

    [HttpPost("{id:guid}/logo")]
    public async Task<IActionResult> UploadLogo(Guid id, IFormFile file)
    {
        if (file.Length == 0) return BadRequest(new { error = "validation.file_required" });
        using var stream = file.OpenReadStream();
        var result = await Sender.Send(new UploadLogoCommand(id, stream, file.FileName, file.ContentType));
        return Ok(new { url = result });
    }

    [HttpGet("{id:guid}/ai-history")]
    public async Task<IActionResult> GetAiHistory(Guid id, [FromQuery] GetAiHistoryQuery query)
    {
        query.CompanyId = id;
        var result = await Sender.Send(query);
        return Ok(result);
    }
}
