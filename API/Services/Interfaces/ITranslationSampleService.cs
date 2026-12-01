namespace API.Services.Interfaces;

public interface ITranslationSampleService
{
    Task<Result<string>> AddTranslationSampleAsync(AddTranslationSampleDto dto, CancellationToken ct);

}
