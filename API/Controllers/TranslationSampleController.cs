namespace API.Controllers;

public class TranslationSampleController : BaseApiController
{
    private readonly ITranslationSampleService _translationSampleService;
    public TranslationSampleController(ITranslationSampleService translationSampleService)
    {
        _translationSampleService = translationSampleService;
    }
}
