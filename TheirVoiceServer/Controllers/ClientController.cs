using Microsoft.AspNetCore.Mvc;
using TheirVoiceServer.Dtos;
using TheirVoiceServer.Services;

namespace TheirVoiceServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientController : ControllerBase
{
    private readonly DBService _db;

    public ClientController(DBService db) => _db = db;

    [HttpGet("languages")]
    public IActionResult GetAvailableLanguages()
    {
        var result = _db.GetLanguagesWithAvailablePromptLocs()
            .Select(l => new LanguageDto(l.Id, l.Name));
        return Ok(result);
    }

    [HttpGet("prompts/{langId:int}")]
    public IActionResult GetReadyPromptsInLanguage(int langId)
    {
        var result = _db.GetReadyToUseNonSystemPromptsInLanguage(langId)
            .Select(p => new PromptDto(p.Id, p.Name, p.EndConvoAbility, p.ActiveIfAvailable));
        return Ok(result);
    }
}
