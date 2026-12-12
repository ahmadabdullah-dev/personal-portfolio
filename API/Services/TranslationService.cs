using CloudinaryDotNet.Actions;
using Microsoft.EntityFrameworkCore;

namespace API.Services;

public class TranslationService : ITranslationService
{
    private readonly ITranslationRepository _translationRepository;
    private readonly IFileService _fileService;
    private readonly ILogger<TranslationService> _logger;
    private readonly ITranslationSampleRepository _translationSampleRepository;

    public TranslationService(
        ITranslationRepository translationRepository,
        IFileService fileService,
        ILogger<TranslationService> logger,
        ITranslationSampleRepository translationSampleRepository)
    {
        _translationRepository = translationRepository;
        _fileService = fileService;
        _logger = logger;
        _translationSampleRepository = translationSampleRepository;
    }

    public async Task<Result<string>> AddTranslationAsync(AddTranslationDto dto, CancellationToken ct)
    {
        _logger.LogInformation("Adding translation. Slug {Slug}, Language {Language}, HasImage {HasImage}",dto.Slug, dto.Language, dto.Image is not null);

        string? imageUrl = null;
        string? imagePublicId = null;

        if (dto.Image is not null)
        {
            var imageResult = await _fileService.UploadImage(dto.Image);

            if (!imageResult.IsSuccess)
            {
                _logger.LogWarning("Translation not added: image upload failed. Slug {Slug}", dto.Slug);
                return Result<string>.Failure(imageResult.Error!, 400);
            }

            imageUrl = imageResult.Value!.Url;
            imagePublicId = imageResult.Value.PublicId;
        }

        var translation = new Translation
        {
            SourceLanguage = dto.SourceLanguage,
            Slug = dto.Slug,
            Currency = dto.Currency ?? "",
            Description = dto.Description ?? "",
            Tagline = dto.Tagline,
            PriceNote = dto.PriceNote,
            PricePerWord = dto.PricePerWord ?? 0,
            LanguageCode = dto.LanguageCode,
            DisplayOrder = dto.DisplayOrder,
            IsFeatured = dto.IsFeatured,
            Language = dto.Language,
            ImageUrl = imageUrl,
            ImagePublicId = imagePublicId
        };

        try
        {
            await _translationRepository.AddAsync(translation, ct);
            await _translationRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save translation. Slug {Slug}", dto.Slug);

            if (imagePublicId is not null)
                await CleanupFileAsync(imagePublicId, "AddTranslationFailed");

            return Result<string>.Failure("Failed to add translation", 500);
        }

        _logger.LogInformation("Translation added. TranslationId {TranslationId}, Slug {Slug}", translation.Id, translation.Slug);
        return Result<string>.Success("Translation added successfully");
    }

    public async Task<Result<PagedList<TranslationDto>>> GetTranslationsAsync(
        PaginationParams paginationParams, CancellationToken ct)
    {
        _logger.LogInformation("Fetching translations. Page {Page}, PageSize {PageSize}", paginationParams.Page, paginationParams.PageSize);

        var translations = await _translationRepository.GetAllAsync(paginationParams, ct);

        var dtos = new PagedList<TranslationDto>
        {
            Items = translations.Items.Select(MapTranslation).ToList(),
            CurrentPage = translations.CurrentPage,
            TotalCount = translations.TotalCount,
            TotalPages = translations.TotalPages
        };

        _logger.LogInformation("Fetched {ItemCount} translations (page {CurrentPage} of {TotalPages}, total {TotalCount})",
            dtos.Items.Count, dtos.CurrentPage, dtos.TotalPages, dtos.TotalCount);

        return Result<PagedList<TranslationDto>>.Success(dtos);
    }

    public async Task<Result<TranslationDto>> GetTranslationByIdAsync(string id, CancellationToken ct)
    {
        _logger.LogInformation("Fetching translation. TranslationId {TranslationId}", id);

        var translation = await _translationRepository.GetByIdAsync(id, ct);

        if (translation is null)
        {
            _logger.LogWarning("Translation not found. TranslationId {TranslationId}", id);
            return Result<TranslationDto>.Failure("Translation not found", 404);
        }

        return Result<TranslationDto>.Success(MapTranslation(translation));
    }

    public async Task<Result<TranslationDto>> GetTranslationBySlugAsync(string slug, CancellationToken ct)
    {
        _logger.LogInformation("Fetching translation. Slug {Slug}", slug);

        var translation = await _translationRepository.GetBySlugAsync(slug, ct);

        if (translation is null)
        {
            _logger.LogWarning("Translation not found. Slug {Slug}", slug);
            return Result<TranslationDto>.Failure("Translation not found", 404);
        }

        return Result<TranslationDto>.Success(MapTranslation(translation));
    }

    public async Task<Result<string>> UpdateTranslationAsync(UpdateTranslationDto dto, CancellationToken ct)
    {
        _logger.LogInformation("Updating translation. TranslationId {TranslationId}, ReplacingImage {ReplacingImage}",dto.Id, dto.Image is not null);

        var translation = await _translationRepository.GetByIdAsync(dto.Id, ct);

        if (translation is null)
        {
            _logger.LogWarning("Translation to update not found. TranslationId {TranslationId}", dto.Id);
            return Result<string>.Failure("Translation not found", 404);
        }

        string? oldImagePublicId = null;
        string? newImagePublicId = null;

        if (dto.Image is not null)
        {
            var uploadResult = await _fileService.UploadImage(dto.Image);

            if (!uploadResult.IsSuccess)
            {
                _logger.LogWarning(
                    "Translation not updated: image upload failed. TranslationId {TranslationId}", dto.Id);
                return Result<string>.Failure(uploadResult.Error!, 400);
            }

            oldImagePublicId = translation.ImagePublicId;
            newImagePublicId = uploadResult.Value!.PublicId;

            translation.ImageUrl = uploadResult.Value.Url;
            translation.ImagePublicId = newImagePublicId;
        }

        translation.Slug = dto.Slug ?? translation.Slug;
        translation.Language = dto.Language ?? translation.Language;
        translation.IsPublished = dto.IsPublished;
        translation.IsFeatured = dto.IsFeatured ?? translation.IsFeatured;
        translation.DisplayOrder = dto.DisplayOrder ?? translation.DisplayOrder;
        translation.LanguageCode = dto.LanguageCode ?? translation.LanguageCode;
        translation.SourceLanguage = dto.SourceLanguage ?? translation.SourceLanguage;
        translation.Tagline = dto.Tagline ?? translation.Tagline;
        translation.Description = dto.Description ?? translation.Description;
        translation.PricePerWord = dto.PricePerWord ?? translation.PricePerWord;
        translation.Currency = dto.Currency ?? translation.Currency;
        translation.PriceNote = dto.PriceNote ?? translation.PriceNote;

        try
        {
            _translationRepository.Update(translation);
            await _translationRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update translation. TranslationId {TranslationId}", dto.Id);

            if (newImagePublicId is not null)
                await CleanupFileAsync(newImagePublicId, "UpdateTranslationFailed");

            return Result<string>.Failure("An error occurred while updating the translation.", 500);
        }

        if (oldImagePublicId is not null)
            await CleanupFileAsync(oldImagePublicId, "ImageReplaced");

        _logger.LogInformation("Translation updated. TranslationId {TranslationId}", dto.Id);
        return Result<string>.Success("Translation updated successfully.");
    }

    public async Task<Result<string>> DeleteTranslationAsync(string id, CancellationToken ct)
    {
        _logger.LogInformation("Deleting translation. TranslationId {TranslationId}", id);

        var translation = await _translationRepository.GetByIdAsync(id, ct);

        if (translation is null)
        {
            _logger.LogWarning("Translation to delete not found. TranslationId {TranslationId}", id);
            return Result<string>.Failure("Translation not found", 404);
        }

        try
        {
            _translationRepository.Remove(translation);
            await _translationRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete translation. TranslationId {TranslationId}", id);
            return Result<string>.Failure("An error occurred while deleting the translation.", 500);
        }

        if (translation.ImagePublicId is not null)
            await CleanupFileAsync(translation.ImagePublicId, "TranslationDeleted");

        _logger.LogInformation("Translation deleted. TranslationId {TranslationId}", id);
        return Result<string>.Success("Translation deleted successfully.");
    }

    public async Task<bool> IsTranslationExistAsync(string id, CancellationToken ct)
    {
        var exists = await _translationRepository.IsExistsAsync(id, ct);
        _logger.LogDebug("Translation existence check. TranslationId {TranslationId}, Exists {Exists}", id, exists);
        return exists;
    }


    public async Task<Result<string>> AddTranslationSampleAsync(AddTranslationSampleDto dto, CancellationToken ct)
    {
        _logger.LogInformation(
            "Adding translation sample. Slug {Slug}, HasImage {HasImage}, HasDocument {HasDocument}",
            dto.Slug, dto.Image is not null, dto.Document is not null);

        string? imageUrl = null;
        string? imagePublicId = null;
        string? documentUrl = null;
        string? documentPublicId = null;

        if (dto.Image is not null)
        {
            var imageResult = await _fileService.UploadImage(dto.Image);

            if (!imageResult.IsSuccess)
            {
                _logger.LogWarning("Sample not added: image upload failed. Slug {Slug}", dto.Slug);
                return Result<string>.Failure(imageResult.Error!, 400);
            }

            imageUrl = imageResult.Value!.Url;
            imagePublicId = imageResult.Value.PublicId;
        }

        if (dto.Document is not null)
        {
            var documentResult = await _fileService.UploadRawFile(dto.Document);

            if (!documentResult.IsSuccess)
            {
                _logger.LogWarning("Sample not added: document upload failed. Slug {Slug}", dto.Slug);

                if (imagePublicId is not null)
                    await CleanupFileAsync(imagePublicId, "DocumentUploadFailed");

                return Result<string>.Failure(documentResult.Error!, 400);
            }

            documentUrl = documentResult.Value!.Url;
            documentPublicId = documentResult.Value.PublicId;
        }

        var translationSample = new TranslationSample
        {
            Title = dto.Title,
            Slug = dto.Slug,
            Approach = dto.Approach,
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
            _logger.LogError(ex, "Failed to save translation sample. Slug {Slug}", dto.Slug);

            if (imagePublicId is not null)
                await CleanupFileAsync(imagePublicId, "AddSampleFailed");

            if (documentPublicId is not null)
                await CleanupFileAsync(documentPublicId, "AddSampleFailed", ResourceType.Raw);

            return Result<string>.Failure("Failed to add translation sample", 500);
        }

        _logger.LogInformation(
            "Translation sample added. SampleId {SampleId}, Slug {Slug}", translationSample.Id, translationSample.Slug);
        return Result<string>.Success("Translation sample added successfully");
    }

    public async Task<Result<PagedList<TranslationSampleDto>>> GetTranslationSamplesAsync(
        PaginationParams paginationParams, CancellationToken ct)
    {
        _logger.LogInformation(
            "Fetching translation samples. Page {Page}, PageSize {PageSize}",
            paginationParams.Page, paginationParams.PageSize);

        var samples = await _translationSampleRepository.GetAllAsync(paginationParams, ct);

        var dtos = new PagedList<TranslationSampleDto>
        {
            Items = samples.Items.Select(MapSample).ToList(),
            CurrentPage = samples.CurrentPage,
            TotalCount = samples.TotalCount,
            TotalPages = samples.TotalPages
        };

        _logger.LogInformation(
            "Fetched {ItemCount} translation samples (page {CurrentPage} of {TotalPages}, total {TotalCount})",
            dtos.Items.Count, dtos.CurrentPage, dtos.TotalPages, dtos.TotalCount);

        return Result<PagedList<TranslationSampleDto>>.Success(dtos);
    }

    public async Task<Result<TranslationSampleDto>> GetTranslationSampleBySlugAsync(string slug, CancellationToken ct)
    {
        _logger.LogInformation("Fetching translation sample. Slug {Slug}", slug);

        var sample = await _translationSampleRepository.GetBySlugAsync(slug, ct);

        if (sample is null)
        {
            _logger.LogWarning("Translation sample not found. Slug {Slug}", slug);
            return Result<TranslationSampleDto>.Failure("Translation sample not found", 404);
        }

        return Result<TranslationSampleDto>.Success(MapSample(sample));
    }

    public async Task<bool> IsTranslationSampleExistAsync(string id, CancellationToken ct)
    {
        var exists = await _translationSampleRepository.IsExistAsync(id, ct);
        _logger.LogDebug("Translation sample existence check. SampleId {SampleId}, Exists {Exists}", id, exists);
        return exists;
    }

    public async Task<Result<string>> UpdateTranslationSampleAsync(UpdateTranslationSampleDto dto, CancellationToken ct)
    {
        _logger.LogInformation(
            "Updating translation sample. SampleId {SampleId}, ReplacingImage {ReplacingImage}, ReplacingDocument {ReplacingDocument}",
            dto.Id, dto.Image is not null, dto.Document is not null);

        var sample = await _translationSampleRepository.GetByIdAsync(dto.Id, ct);

        if (sample is null)
        {
            _logger.LogWarning("Translation sample to update not found. SampleId {SampleId}", dto.Id);
            return Result<string>.Failure("Translation sample not found", 404);
        }

        if (!string.IsNullOrWhiteSpace(dto.Slug) && dto.Slug != sample.Slug)
            sample.Slug = dto.Slug;

        string? oldImageId = null, oldDocId = null;
        string? newImageId = null, newDocId = null;

        if (dto.Image is not null)
        {
            var upload = await _fileService.UploadImage(dto.Image);

            if (!upload.IsSuccess)
            {
                _logger.LogWarning("Sample not updated: image upload failed. SampleId {SampleId}", dto.Id);
                return Result<string>.Failure(upload.Error!, 400);
            }

            oldImageId = sample.ImagePublicId;
            newImageId = upload.Value!.PublicId;
            sample.ImageUrl = upload.Value.Url;
            sample.ImagePublicId = newImageId;
        }

        if (dto.Document is not null)
        {
            var upload = await _fileService.UploadRawFile(dto.Document);

            if (!upload.IsSuccess)
            {
                _logger.LogWarning("Sample not updated: document upload failed. SampleId {SampleId}", dto.Id);

                if (newImageId is not null)
                    await CleanupFileAsync(newImageId, "DocumentUploadFailed");

                return Result<string>.Failure(upload.Error!, 400);
            }

            oldDocId = sample.DocumentPublicId;
            newDocId = upload.Value!.PublicId;
            sample.DocumentUrl = upload.Value.Url;
            sample.DocumentPublicId = newDocId;
        }

        if (!string.IsNullOrWhiteSpace(dto.Title))
            sample.Title = dto.Title;

        sample.Summary = dto.Summary;
        sample.Client = dto.Client;
        sample.IsClientConfidential = dto.IsClientConfidential;
        sample.Industry = dto.Industry;
        sample.ContentType = dto.ContentType;
        sample.CompletedOn = dto.CompletedOn;
        sample.ClientTestimonial = dto.ClientTestimonial;
        sample.SourceText = dto.SourceText;
        sample.TranslatedText = dto.TranslatedText;
        sample.SourceWordCount = dto.SourceWordCount;
        sample.Challenges = dto.Challenges;
        sample.Approach = dto.Approach;
        sample.IsFeatured = dto.IsFeatured;
        sample.IsPublished = dto.IsPublished;
        sample.DisplayOrder = dto.DisplayOrder;

        try
        {
            _translationSampleRepository.Update(sample);
            await _translationSampleRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            if (ex is DbUpdateConcurrencyException)
                _logger.LogWarning(ex, "Concurrency conflict updating translation sample. SampleId {SampleId}", dto.Id);
            else
                _logger.LogError(ex, "Failed to update translation sample. SampleId {SampleId}", dto.Id);

            if (newImageId is not null)
                await CleanupFileAsync(newImageId, "UpdateSampleFailed");

            if (newDocId is not null)
                await CleanupFileAsync(newDocId, "UpdateSampleFailed", ResourceType.Raw);

            return ex is DbUpdateConcurrencyException
                ? Result<string>.Failure("The record was modified by someone else.", 409)
                : Result<string>.Failure("An error occurred while updating the translation sample.", 500);
        }

        if (oldImageId is not null)
            await CleanupFileAsync(oldImageId, "ImageReplaced");

        if (oldDocId is not null)
            await CleanupFileAsync(oldDocId, "DocumentReplaced", ResourceType.Raw);

        _logger.LogInformation("Translation sample updated. SampleId {SampleId}", dto.Id);
        return Result<string>.Success("Translation sample updated successfully.");
    }

    public async Task<Result<string>> DeleteTranslationSampleAsync(string id, CancellationToken ct)
    {
        _logger.LogInformation("Deleting translation sample. SampleId {SampleId}", id);

        var sample = await _translationSampleRepository.GetByIdAsync(id, ct);

        if (sample is null)
        {
            _logger.LogWarning("Translation sample to delete not found. SampleId {SampleId}", id);
            return Result<string>.Failure("Translation sample not found", 404);
        }

        try
        {
            _translationSampleRepository.Remove(sample);
            await _translationSampleRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete translation sample. SampleId {SampleId}", id);
            return Result<string>.Failure("An error occurred while deleting the translation sample.", 500);
        }

        if (sample.ImagePublicId is not null)
            await CleanupFileAsync(sample.ImagePublicId, "SampleDeleted");

        if (sample.DocumentPublicId is not null)
            await CleanupFileAsync(sample.DocumentPublicId, "SampleDeleted", ResourceType.Raw);

        _logger.LogInformation("Translation sample deleted. SampleId {SampleId}", id);
        return Result<string>.Success("Translation sample deleted successfully.");
    }


    private async Task CleanupFileAsync(
        string publicId, string reason, ResourceType resourceType = ResourceType.Image)
    {
        var result = await _fileService.DeleteFile(publicId, resourceType);

        if (!result.IsSuccess)
            _logger.LogWarning( "Orphaned file left in cloud storage. PublicId {PublicId}, ResourceType {ResourceType}, Reason {Reason}", publicId, resourceType, reason);
        else
            _logger.LogInformation("Cleaned up file. PublicId {PublicId}, ResourceType {ResourceType}, Reason {Reason}", publicId, resourceType, reason);
    }

    private static TranslationDto MapTranslation(Translation t) => new()
    {
        Id = t.Id,
        Language = t.Language,
        LanguageCode = t.LanguageCode,
        SourceLanguage = t.SourceLanguage,
        Slug = t.Slug,
        Tagline = t.Tagline,
        Description = t.Description,
        PricePerWord = t.PricePerWord,
        Currency = t.Currency,
        PriceNote = t.PriceNote,
        IsPublished = t.IsPublished,
        IsFeatured = t.IsFeatured,
        DisplayOrder = t.DisplayOrder,
        ImageUrl = t.ImageUrl
    };

    private static TranslationSampleDto MapSample(TranslationSample s) => new()
    {
        Id = s.Id,
        Title = s.Title,
        Slug = s.Slug,
        Summary = s.Summary,
        Client = s.Client,
        IsClientConfidential = s.IsClientConfidential,
        Industry = s.Industry,
        ContentType = s.ContentType,
        CompletedOn = s.CompletedOn,
        ClientTestimonial = s.ClientTestimonial,
        SourceText = s.SourceText,
        TranslatedText = s.TranslatedText,
        SourceWordCount = s.SourceWordCount,
        Challenges = s.Challenges,
        Approach = s.Approach,
        DocumentUrl = s.DocumentUrl,
        ImageUrl = s.ImageUrl,
        IsFeatured = s.IsFeatured,
        IsPublished = s.IsPublished,
        DisplayOrder = s.DisplayOrder
    };
}