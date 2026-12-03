using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Repositories;

public class TranslationSampleRepository : BaseRepository<TranslationSample>, ITranslationSampleRepository
{
    public TranslationSampleRepository(ApplicationDbContext context) : base(context) { }

    public async Task<bool> IsExistAsync(string id, CancellationToken ct)
    {
        return await DbSet.AnyAsync(t => t.Id == id, ct);
    }
}
