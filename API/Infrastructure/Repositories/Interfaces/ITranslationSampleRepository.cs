namespace API.Infrastructure.Repositories.Interfaces;
public interface ITranslationSampleRepository : IBaseRepository<TranslationSample>
{
    Task<bool> IsExistAsync(string id, CancellationToken ct);
    Task<TranslationSample?> GetBySlugAsync(string slug, CancellationToken ct);


}
