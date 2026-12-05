using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class TranslationController : BaseApiController
{
    private readonly ITranslationService _translationService;
    public TranslationController(ITranslationService translationService)
    {
        _translationService = translationService;
    }
    //[Authorize(Roles = "Admin")]
    [HttpPost("add-translation")]
    public async Task<IActionResult> AddTranslation([FromForm] AddTranslationDto dto, CancellationToken ct)
    {
        var result = await _translationService.AddTranslationAsync(dto, ct);
        return HandleResult(result);
    }
    [HttpGet("get-translations")]
    public async Task<IActionResult> GetTranslations([FromQuery] PaginationParams paginationParams, CancellationToken ct)
    {
        var result = await _translationService.GetTranslationsAsync(paginationParams, ct);
        return HandleResult(result);
    }
    //[Authorize(Roles = "Admin")]
    [HttpDelete("delete-translation/{id}")]
    public async Task<IActionResult> DeleteTranslation(string id, CancellationToken ct)
    {
        var result = await _translationService.DeleteTranslationAsync(id, ct);
        return HandleResult(result);
    }
    [HttpGet("get-translation/{id}")]
    public async Task<IActionResult> GetTranslationById(string id, CancellationToken ct)
    {
        var result = await _translationService.GetTranslationByIdAsync(id, ct);
        return HandleResult(result);
    }
    //[Authorize(Roles = "Admin")]
    [HttpPut("update-translation/{id}")]
    public async Task<IActionResult> UpdateTranslation([FromForm] UpdateTranslationDto dto, CancellationToken ct)
    {
        var result = await _translationService.UpdateTranslationAsync(dto, ct);
        return HandleResult(result);
    }
    [HttpGet("get-translation-by-slug/{slug}")]
    public async Task<IActionResult> GetTranslationBySlug(string slug, CancellationToken ct)
    {
        var result = await _translationService.GetTranslationBySlugAsync(slug, ct);
        return HandleResult(result);
    }
    //[Authorize(Roles = "Admin")]
    [HttpPost("add-translation-sample")]
    public async Task<IActionResult> AddTranslationSample([FromForm] AddTranslationSampleDto dto, CancellationToken ct)
    {
        var result = await _translationService.AddTranslationSampleAsync(dto, ct);
        return HandleResult(result);
    }
    [HttpGet("get-translation-samples")]
    public async Task<IActionResult> GetTranslationSamples([FromQuery] PaginationParams paginationParams, CancellationToken ct)
    {
        var result = await _translationService.GetTranslationSamplesAsync(paginationParams, ct);
        return HandleResult(result);
    }
   //[Authorize(Roles = "Admin")]
    [HttpDelete("delete-translation-sample/{id}")]
    public async Task<IActionResult> DeleteTranslationSample(string id, CancellationToken ct)
    {
        var result = await _translationService.DeleteTranslationSampleAsync(id, ct);
        return HandleResult(result);
    }
    //[Authorize(Roles = "Admin")]
    [HttpPut("update-translation-sample")]
    public async Task<IActionResult> UpdateTranslationSample([FromForm] UpdateTranslationSampleDto dto, CancellationToken ct)
    {
        var result = await _translationService.UpdateTranslationSampleAsync(dto, ct);
        return HandleResult(result);
    }
    [HttpGet("get-translation-sample-by-slug/{slug}")]
    public async Task<IActionResult> GetTranslationSampleBySlug(string slug, CancellationToken ct)
    {
        var result = await _translationService.GetTranslationSampleBySlugAsync(slug, ct);
        return HandleResult(result);
    }
}
