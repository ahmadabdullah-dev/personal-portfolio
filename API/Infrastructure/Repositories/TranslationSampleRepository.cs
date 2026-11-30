namespace API.Infrastructure.Repositories;

public class TranslationSampleRepository : BaseRepository<TranslationSample>, ITranslationSampleRepository
{
    public TranslationSampleRepository(ApplicationDbContext context) : base(context) { }
}
