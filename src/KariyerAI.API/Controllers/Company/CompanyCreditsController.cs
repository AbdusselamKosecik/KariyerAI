using KariyerAI.API.Base;
using KariyerAI.Application.Companies.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KariyerAI.API.Controllers.Company;

[Route("api/company/credits")]
[Authorize(Policy = "Company")]
public class CompanyCreditsController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetCredits()
    {
        var result = await Sender.Send(new GetCompanyDashboardQuery(CurrentUser.UserId));
        return Ok(result);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetCreditHistory([FromQuery] GetCreditHistoryQuery query)
    {
        query.CompanyId = CurrentUser.UserId;
        var result = await Sender.Send(query);
        return Ok(result);
    }
}
