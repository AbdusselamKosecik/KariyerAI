using KariyerAI.API.Base;
using KariyerAI.Application.Companies.Commands;
using KariyerAI.Application.Companies.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KariyerAI.API.Controllers.Company;

[Route("api/company/profile")]
[Authorize(Policy = "Company")]
public class CompanyProfileController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var result = await Sender.Send(new GetCompanyByIdQuery(CurrentUser.UserId));
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateCompanyCommand command)
    {
        var result = await Sender.Send(command with { Id = CurrentUser.UserId });
        return Ok(result);
    }

    [HttpPost("logo")]
    public async Task<IActionResult> UploadLogo(IFormFile file)
    {
        if (file.Length == 0) return BadRequest(new { error = "validation.file_required" });
        if (file.Length > 5 * 1024 * 1024) return BadRequest(new { error = "validation.file_too_large" });

        using var stream = file.OpenReadStream();
        var result = await Sender.Send(new UploadLogoCommand(
            CurrentUser.UserId, stream, file.FileName, file.ContentType));
        return Ok(new { url = result });
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var result = await Sender.Send(new GetCompanyDashboardQuery(CurrentUser.UserId));
        return Ok(result);
    }
}
