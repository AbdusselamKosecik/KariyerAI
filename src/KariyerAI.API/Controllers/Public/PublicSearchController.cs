using KariyerAI.API.Base;
using KariyerAI.Application.JobListings.Queries;
using Microsoft.AspNetCore.Mvc;

namespace KariyerAI.API.Controllers.Public;

[Route("api/public/search")]
public class PublicSearchController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? keyword,
        [FromQuery] int? minDaysRemaining,
        [FromQuery] int? maxDaysRemaining,
        [FromQuery] string? province,
        [FromQuery] string? workType,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await Sender.Send(new SearchJobListingsQuery(
            keyword,
            minDaysRemaining,
            maxDaysRemaining,
            province,
            workType,
            page,
            pageSize));
        return Ok(result);
    }
}
