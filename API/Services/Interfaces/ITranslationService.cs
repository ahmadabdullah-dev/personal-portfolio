namespace API.Services.Interfaces;

public interface ITranslationService
{
    Task<Result<string>> AddTranslationAsync(AddTranslationDto dto, CancellationToken ct);
    Task<Result<PagedList<TranslationDto>>> GetTranslationsAsync(PaginationParams paginationParams, CancellationToken ct);
    Task<Result<string>> DeleteTranslationAsync(string id, CancellationToken ct);
    Task<Result<TranslationDto>> GetTranslationByIdAsync(string id, CancellationToken ct);
    Task<Result<string>> UpdateTranslationAsync(UpdateTranslationDto dto, CancellationToken ct);
    Task<Result<TranslationDto>> GetTranslationBySlugAsync(string slug, CancellationToken ct);
    Task<bool> IsTranslationExistAsync(string id, CancellationToken ct);
    Task<Result<string>> AddTranslationSampleAsync(AddTranslationSampleDto dto, CancellationToken ct);
    Task<Result<PagedList<TranslationSampleDto>>> GetTranslationSamplesAsync(PaginationParams paginationParams, CancellationToken ct);
    Task<Result<string>> DeleteTranslationSampleAsync(string id, CancellationToken ct);
    Task<Result<string>> UpdateTranslationSampleAsync(UpdateTranslationSampleDto dto, CancellationToken ct);
    Task<Result<TranslationSampleDto>> GetTranslationSampleBySlugAsync(string slug, CancellationToken ct);
}
