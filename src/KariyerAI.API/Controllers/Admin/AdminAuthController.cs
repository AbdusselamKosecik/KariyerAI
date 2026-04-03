using KariyerAI.API.Base;
using KariyerAI.Application.Auth.Commands;
using Microsoft.AspNetCore.Mvc;

namespace KariyerAI.API.Controllers.Admin;

[Route("api/admin/auth")]
public class AdminAuthController : BaseController
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AdminLoginCommand command)
    {
        var result = await Sender.Send(command);
        return Ok(result);
    }
}
