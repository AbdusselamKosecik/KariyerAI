using Gridify;
using KariyerAI.API.Base;
using KariyerAI.Application.JobListings.Commands;
using KariyerAI.Application.JobListings.Queries;
using KariyerAI.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KariyerAI.API.Controllers.Company;

[Route("api/company/jobs")]
[Authorize(Policy = "Company")]
public class CompanyJobsController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetJobs([FromQuery] GetJobListingsByCompanyQuery query)
    {
        query.CompanyId = CurrentUser.UserId;
        var result = await Sender.Send(query);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateJob([FromBody] CreateJobListingCommand command)
    {
        var result = await Sender.Send(command with { CompanyId = CurrentUser.UserId });
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetJob(Guid id)
    {
        // TODO: ownership check would be in handler
        var result = await Sender.Send(new GetJobListingByIdQuery(id));
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateJob(Guid id, [FromBody] UpdateJobListingCommand command)
    {
        var result = await Sender.Send(command with { Id = id });
        return Ok(result);
    }

    [HttpPost("{id:guid}/publish")]
    public async Task<IActionResult> PublishJob(Guid id)
    {
        var result = await Sender.Send(new PublishJobListingCommand(id));
        return Ok(result);
    }

    [HttpPost("{id:guid}/republish")]
    public async Task<IActionResult> RepublishJob(Guid id)
    {
        var result = await Sender.Send(new RepublishJobListingCommand(id));
        return Ok(result);
    }

    [HttpPost("{id:guid}/image")]
    public async Task<IActionResult> UploadImage(Guid id, IFormFile file)
    {
        if (file.Length == 0) return BadRequest(new { error = "validation.file_required" });
        if (file.Length > 10 * 1024 * 1024) return BadRequest(new { error = "validation.file_too_large" });

        using var stream = file.OpenReadStream();
        var result = await Sender.Send(new UploadJobImageCommand(
            id, CurrentUser.UserId, stream, file.FileName, file.ContentType));
        return Ok(new { url = result });
    }

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> DeactivateJob(Guid id)
    {
        await Sender.Send(new DeactivateJobListingCommand(id));
        return NoContent();
    }
}
