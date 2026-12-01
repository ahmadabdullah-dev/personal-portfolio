using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class TranslationSampleController : BaseApiController
{
    private readonly ITranslationSampleService _translationSampleService;
    public TranslationSampleController(ITranslationSampleService translationSampleService)
    {
        _translationSampleService = translationSampleService;
    }
    //[Authorize(Roles = "Admin")]
    [HttpPost("add-translation-sample")]
    public async Task<IActionResult> AddTranslationSample([FromForm] AddTranslationSampleDto dto, CancellationToken ct)
    {
        var result = await _translationSampleService.AddTranslationSampleAsync(dto, ct);
        return HandleResult(result);
    }
}
