using KariyerAI.API.Base;
using KariyerAI.Application.ProhibitedWords.Commands;
using KariyerAI.Application.ProhibitedWords.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KariyerAI.API.Controllers.Admin;

[Route("api/admin/prohibited-words")]
[Authorize(Policy = "Admin")]
public class AdminProhibitedWordsController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetProhibitedWords()
    {
        var result = await Sender.Send(new GetAllProhibitedWordsQuery());
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddProhibitedWord([FromBody] AddProhibitedWordCommand command)
    {
        var result = await Sender.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> RemoveProhibitedWord(Guid id)
    {
        await Sender.Send(new RemoveProhibitedWordCommand(id));
        return NoContent();
    }
}
