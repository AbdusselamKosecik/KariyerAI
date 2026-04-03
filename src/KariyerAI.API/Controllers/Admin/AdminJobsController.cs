using KariyerAI.API.Base;
using KariyerAI.Application.JobListings.Commands;
using KariyerAI.Application.JobListings.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KariyerAI.API.Controllers.Admin;

[Route("api/admin/jobs")]
[Authorize(Policy = "Admin")]
public class AdminJobsController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAllJobs([FromQuery] GetJobListingsByStatusQuery query)
    {
        var result = await Sender.Send(query);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetJobListing(Guid id)
    {
        var result = await Sender.Send(new GetJobListingByIdQuery(id));
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateJobListing(Guid id, [FromBody] UpdateJobListingCommand command)
    {
        var result = await Sender.Send(command with { Id = id });
        return Ok(result);
    }

    [HttpPost("{id:guid}/publish")]
    public async Task<IActionResult> PublishJobListing(Guid id)
    {
        var result = await Sender.Send(new PublishJobListingCommand(id));
        return Ok(result);
    }

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> DeactivateJobListing(Guid id)
    {
        await Sender.Send(new DeactivateJobListingCommand(id));
        return NoContent();
    }

    [HttpPost("{id:guid}/republish")]
    public async Task<IActionResult> RepublishJobListing(Guid id)
    {
        var result = await Sender.Send(new RepublishJobListingCommand(id));
        return Ok(result);
    }
}
