namespace API.Services;

public class TranslationSampleService : ITranslationSampleService   
{
    private readonly ITranslationSampleRepository _translationSampleRepository;
    public TranslationSampleService(ITranslationSampleRepository translationSampleRepository)
    {
        _translationSampleRepository = translationSampleRepository;
    }
}
