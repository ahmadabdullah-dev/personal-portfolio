using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Repositories;

public class TranslationRepository : BaseRepository<Translation>, ITranslationRepository
{
    public TranslationRepository(ApplicationDbContext context) : base(context) {}

    public async override Task<PagedList<Translation>> GetAllAsync(PaginationParams paginationParams, CancellationToken ct)
    {
        var query = DbSet.Where(t => t.IsPublished)
            .Include(t => t.Samples)
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt);

        return await PagedList<Translation>.CreateAsync(query, paginationParams.Page, paginationParams.PageSize, ct);
    }
    public async Task<Translation> GetBySlugAsync(string slug, CancellationToken ct)
    {
        return await DbSet.SingleAsync(t => t.Slug == slug, ct);
    }
    public async Task<bool> IsExistsAsync(string id, CancellationToken ct = default)
    {
        return await DbSet.AnyAsync(t => t.Id == id, ct);
    }
}
