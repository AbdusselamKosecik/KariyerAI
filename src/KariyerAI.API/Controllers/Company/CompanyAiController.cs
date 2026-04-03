using KariyerAI.API.Base;
using KariyerAI.Application.AI.Commands;
using KariyerAI.Application.AI.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KariyerAI.API.Controllers.Company;

[Route("api/company/ai")]
[Authorize(Policy = "Company")]
public class CompanyAiController : BaseController
{
    [HttpPost("edit-content")]
    public async Task<IActionResult> EditContent([FromBody] EditContentWithAiCommand command)
    {
        var result = await Sender.Send(command with { CompanyId = CurrentUser.UserId });
        return Ok(result);
    } 
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] GetAiHistoryQuery query)
    {
        query.CompanyId = CurrentUser.UserId;
        var result = await Sender.Send(query);
        return Ok(result);
    }
}
