namespace API.Services;

public class TranslationSampleService : ITranslationSampleService   
{
    private readonly ITranslationSampleRepository _translationSampleRepository;
    private readonly ITranslationService _translationService;
    private readonly IFileService _fileService;
    private readonly ILogger<TranslationSampleService> _logger;
    public TranslationSampleService(ITranslationSampleRepository translationSampleRepository, 
        ITranslationService translationService,
        IFileService fileService,
        ILogger<TranslationSampleService> logger)
    {
        _translationSampleRepository = translationSampleRepository;
        _translationService = translationService;
        _fileService = fileService;
        _logger = logger;
    }

    public async Task<Result<string>> AddTranslationSampleAsync(AddTranslationSampleDto dto, CancellationToken ct)
    {
        bool isTranslationExist = await _translationService.IsTranslationExistAsync(dto.TranslationId, ct);
        
        if (!isTranslationExist)
            return Result<string>.Failure("Translation does not exist",404);
       
        string? imageUrl = null;
        string? imagePublicId = null;
        string? documentUrl = null;
        string? documentPublicId = null;

        if (dto.Image is not null)
        {
            var imageResult = await _fileService.UploadImage(dto.Image);

            if (!imageResult.IsSuccess)
                return Result<string>.Failure(imageResult.Error!, 400);

            imageUrl = imageResult.Value!.Url;
            imagePublicId = imageResult.Value.PublicId;
        }
        if (dto.Document is not null)
        {
            var documentResult = await _fileService.UploadRawFile(dto.Document);

            if (!documentResult.IsSuccess)
                return Result<string>.Failure(documentResult.Error!, 400);

            documentUrl = documentResult.Value!.Url;
            documentPublicId = documentResult.Value.PublicId;
        }
        var translationSample = new TranslationSample
        {
            Title = dto.Title,
            Slug = dto.Slug,
            Approach = dto.Approach,
            TranslationId = dto.TranslationId,
            TranslatedText = dto.TranslatedText,
            ClientTestimonial = dto.ClientTestimonial,
            Challenges = dto.Challenges,
            Client = dto.Client,
            IsClientConfidential = dto.IsClientConfidential,
            ContentType = dto.ContentType,
            CompletedOn = dto.CompletedOn,
            DisplayOrder = dto.DisplayOrder,
            ImageUrl = imageUrl,
            ImagePublicId = imagePublicId,
            Industry = dto.Industry,
            IsPublished = dto.IsPublished,
            IsFeatured = dto.IsFeatured,
            SourceText = dto.SourceText,
            SourceWordCount = dto.SourceWordCount,
            Summary = dto.Summary,
            DocumentUrl = documentUrl,
            DocumentPublicId = documentPublicId
            
            
        };
        try
        {
            await _translationSampleRepository.AddAsync(translationSample, ct);
            await _translationSampleRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            if (imagePublicId is not null)
            {
                var cleanup = await _fileService.DeleteFile(imagePublicId);

                if (!cleanup.IsSuccess)
                    _logger.LogWarning($"Orphaned Cloudinary image {imagePublicId}");
            }
            if (documentPublicId is not null)
            {
                var cleanup = await _fileService.DeleteFile(documentPublicId, CloudinaryDotNet.Actions.ResourceType.Raw);
               
                if (!cleanup.IsSuccess)
                    _logger.LogWarning($"Orphaned Cloudinary document {documentPublicId}");
            }

            _logger.LogError(ex, "An error occurred while adding the blog.");
            return Result<string>.Failure($"Failed to add translation", 400);
        }
    

        return Result<string>.Success("Translation sample added successfully");
    }        
}
