using KariyerAI.API.Base;
using KariyerAI.Application.Lookups.Queries;
using Microsoft.AspNetCore.Mvc;

namespace KariyerAI.API.Controllers.Public;

[Route("api/public/lookups")]
public class PublicLookupsController : BaseController
{
    [HttpGet("provinces")]
    public async Task<IActionResult> GetProvinces()
    {
        var result = await Sender.Send(new GetProvincesQuery());
        return Ok(result);
    }

    [HttpGet("provinces/{id:int}/districts")]
    public async Task<IActionResult> GetDistricts(int id)
    {
        var result = await Sender.Send(new GetDistrictsQuery(id));
        return Ok(result);
    }

    [HttpGet("positions")]
    public async Task<IActionResult> GetPositions()
    {
        var result = await Sender.Send(new GetPositionsQuery());
        return Ok(result);
    }

    [HttpGet("benefits")]
    public async Task<IActionResult> GetBenefits()
    {
        var result = await Sender.Send(new GetBenefitsQuery());
        return Ok(result);
    }

    [HttpGet("worktypes")]
    public async Task<IActionResult> GetWorkTypes()
    {
        var result = await Sender.Send(new GetWorkTypesQuery());
        return Ok(result);
    }
}
