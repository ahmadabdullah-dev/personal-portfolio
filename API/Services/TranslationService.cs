using Microsoft.EntityFrameworkCore;

namespace API.Services;

public class TranslationService : ITranslationService
{
    private readonly ITranslationRepository _translationRepository;
    private readonly IFileService _fileService;
    private readonly ILogger<TranslationService> _logger;
    private readonly ITranslationSampleRepository _translationSampleRepository;

    public TranslationService(ITranslationRepository translationRepository, 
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
        string? imageUrl = null;
        string? imagePublicId = null;

        if (dto.Image is not null)
        {
            var imageResult = await _fileService.UploadImage(dto.Image);

            if (!imageResult.IsSuccess)
                return Result<string>.Failure(imageResult.Error!, 400);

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
            Language = dto.Language
        };
        try
        {
            await _translationRepository.AddAsync(translation, ct);
            await _translationRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            if (imagePublicId is not null)
            {
                var cleanup = await _fileService.DeleteFile(imagePublicId);

                if (!cleanup.IsSuccess)
                    _logger.LogWarning($"Orphaned Cloudinary image {imagePublicId}");
            }

            _logger.LogError(ex, "An error occurred while adding the blog.");
            return Result<string>.Failure($"Failed to add translation", 400);
        }
        return Result<string>.Success("Translation added successfully");
    }
    public async Task<Result<PagedList<TranslationDto>>> GetTranslationsAsync(PaginationParams paginationParams, CancellationToken ct)
    {
        var translations = await _translationRepository.GetAllAsync(paginationParams, ct);

        var dtos = new PagedList<TranslationDto>
        {
            Items = translations.Items.Select(t => new TranslationDto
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
            }).ToList(),

            CurrentPage = translations.CurrentPage,
            TotalCount = translations.TotalCount,
            TotalPages = translations.TotalPages
        };

        return Result<PagedList<TranslationDto>>.Success(dtos);
    }
    public async Task<Result<string>> DeleteTranslationAsync(string id, CancellationToken ct)
    {
        var translation = await _translationRepository.GetByIdAsync(id, ct);

        if (translation is null)
            return Result<string>.Failure("Translation not found", 404);

        try
        {
            if (translation.ImagePublicId is not null)
            {
                var deleteResult = await _fileService.DeleteFile(translation.ImagePublicId);
                if (!deleteResult.IsSuccess)
                    _logger.LogWarning($"Failed to delete image {translation.ImagePublicId} from cloud storage.");
            }
            _translationRepository.Remove(translation);
            await _translationRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting the translation.");
            return Result<string>.Failure("An error occurred while deleting the translation.", 400);
        }
        return Result<string>.Success("Translation deleted successfully.");
    }
    public async Task<Result<TranslationDto>> GetTranslationByIdAsync(string id, CancellationToken ct)
    {
        var translation = await _translationRepository.GetByIdAsync(id, ct);
       
        if (translation is null)
            return Result<TranslationDto>.Failure("Translation not found", 404);
        
        var dto = new TranslationDto
        {
            Id = translation.Id,
            Language = translation.Language,
            LanguageCode = translation.LanguageCode,
            SourceLanguage = translation.SourceLanguage,
            Slug = translation.Slug,
            Tagline = translation.Tagline,
            Description = translation.Description,
            PricePerWord = translation.PricePerWord,
            Currency = translation.Currency,
            PriceNote = translation.PriceNote,
            IsPublished = translation.IsPublished,
            IsFeatured = translation.IsFeatured,
            DisplayOrder = translation.DisplayOrder,
            ImageUrl = translation.ImageUrl
        };
        return Result<TranslationDto>.Success(dto);
    }
    public async Task<Result<string>> UpdateTranslationAsync(UpdateTranslationDto dto, CancellationToken ct)
    {
        var translation = await _translationRepository.GetByIdAsync(dto.Id, ct);

        if (translation is null)
            return Result<string>.Failure("Translation not found", 404);

        if (dto.Image is not null)
        {
            if (translation.ImagePublicId is not null)
            {
                var deleteResult = await _fileService.DeleteFile(translation.ImagePublicId);
                if (!deleteResult.IsSuccess)
                    _logger.LogWarning($"Failed to delete old image {translation.ImagePublicId} from cloud storage.");
            }

            var uploadResult = await _fileService.UploadImage(dto.Image);

            if (!uploadResult.IsSuccess)
                return Result<string>.Failure(uploadResult.Error!, 400);

            translation.ImageUrl = uploadResult.Value!.Url;
            translation.ImagePublicId = uploadResult.Value.PublicId;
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
            _logger.LogError(ex, "An error occurred while updating the translation.");
            return Result<string>.Failure("An error occurred while updating the translation.", 400);
        }
        return Result<string>.Success("Translation updated successfully.");
    }
    public async Task<Result<TranslationDto>> GetTranslationBySlugAsync(string slug, CancellationToken ct)
    {
        var translation = await _translationRepository.GetBySlugAsync(slug, ct);

        if (translation is null)
            return Result<TranslationDto>.Failure("Translation not found", 404);

        var dto = new TranslationDto
        {
            Id = translation.Id,
            Language = translation.Language,
            LanguageCode = translation.LanguageCode,
            SourceLanguage = translation.SourceLanguage,
            Slug = translation.Slug,
            Tagline = translation.Tagline,
            Description = translation.Description,
            PricePerWord = translation.PricePerWord,
            Currency = translation.Currency,
            PriceNote = translation.PriceNote,
            IsPublished = translation.IsPublished,
            IsFeatured = translation.IsFeatured,
            DisplayOrder = translation.DisplayOrder,
            ImageUrl = translation.ImageUrl
        };
        return Result<TranslationDto>.Success(dto);
    }
    public async Task<bool> IsTranslationExistAsync(string id, CancellationToken ct)
    {
        return await _translationRepository.IsExistsAsync(id, ct);
    }
    public async Task<Result<string>> AddTranslationSampleAsync(AddTranslationSampleDto dto, CancellationToken ct)
    {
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
    public async Task<Result<PagedList<TranslationSampleDto>>> GetTranslationSamplesAsync(PaginationParams paginationParams, CancellationToken ct)
    {
        var translationSamples = await _translationSampleRepository.GetAllAsync(paginationParams, ct);
        var dtos = new PagedList<TranslationSampleDto>
        {
            Items = translationSamples.Items.Select(s => new TranslationSampleDto
            {
                Id = s.Id,
                Title = s.Title,
                DocumentUrl = s.DocumentUrl,
                ImageUrl = s.ImageUrl,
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
                IsFeatured = s.IsFeatured,
                IsPublished = s.IsPublished,
                DisplayOrder = s.DisplayOrder
            }).ToList(),
            CurrentPage = translationSamples.CurrentPage,
            TotalCount = translationSamples.TotalCount,
            TotalPages = translationSamples.TotalPages
        };
        return Result<PagedList<TranslationSampleDto>>.Success(dtos);
    }
    public async Task<bool> IsTranslationSampleExistAsync(string id, CancellationToken ct)
    {
        return await _translationSampleRepository.IsExistAsync(id, ct);
    }
    public async Task<Result<string>> DeleteTranslationSampleAsync(string id, CancellationToken ct)
    {
        var translationSample = await _translationSampleRepository.GetByIdAsync(id, ct);
        
        if (translationSample is null)
            return Result<string>.Failure("Translation sample not found", 404);
        
        try
        {
            if (translationSample.ImagePublicId is not null)
            {
                var deleteResult = await _fileService.DeleteFile(translationSample.ImagePublicId);
                if (!deleteResult.IsSuccess)
                    _logger.LogWarning($"Failed to delete image {translationSample.ImagePublicId} from cloud storage.");
            }
            if (translationSample.DocumentPublicId is not null)
            {
                var deleteResult = await _fileService.DeleteFile(translationSample.DocumentPublicId, CloudinaryDotNet.Actions.ResourceType.Raw);
                if (!deleteResult.IsSuccess)
                    _logger.LogWarning($"Failed to delete document {translationSample.DocumentPublicId} from cloud storage.");
            }
            _translationSampleRepository.Remove(translationSample);
            await _translationSampleRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting the translation sample.");
            return Result<string>.Failure("An error occurred while deleting the translation sample.", 400);
        }
        return Result<string>.Success("Translation sample deleted successfully.");
    }
    public async Task<Result<string>> UpdateTranslationSampleAsync(UpdateTranslationSampleDto dto, CancellationToken ct)
    {
        var sample = await _translationSampleRepository.GetByIdAsync(dto.Id, ct);
       
        if (sample is null)
            return Result<string>.Failure("Translation sample not found", 404);

        if (!string.IsNullOrWhiteSpace(dto.Slug) && dto.Slug != sample.Slug)
        {
      
            sample.Slug = dto.Slug;
        }

        string? oldImageId = null, oldDocId = null;
        string? newImageId = null, newDocId = null;

        if (dto.Image is not null)
        {
            var upload = await _fileService.UploadImage(dto.Image);
            if (!upload.IsSuccess)
                return Result<string>.Failure(upload.Error!, 400);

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
                if (newImageId is not null) await _fileService.DeleteFile(newImageId); // roll back
                return Result<string>.Failure(upload.Error!, 400);
            }

            oldDocId = sample.DocumentPublicId;
            newDocId = upload.Value!.PublicId;
            sample.DocumentUrl = upload.Value.Url;
            sample.DocumentPublicId = newDocId;
        }

        if (!string.IsNullOrWhiteSpace(dto.Title))
            sample.Title = dto.Title;

        sample.Slug = dto.Slug;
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
            _logger.LogError(ex, "Error updating translation sample {Id}", dto.Id);

            if (newImageId is not null) await _fileService.DeleteFile(newImageId);
            if (newDocId is not null)
                await _fileService.DeleteFile(newDocId, CloudinaryDotNet.Actions.ResourceType.Raw);

            return ex is DbUpdateConcurrencyException
                ? Result<string>.Failure("The record was modified by someone else.", 409)
                : Result<string>.Failure("An error occurred while updating the translation sample.", 500);
        }

        if (oldImageId is not null)
        {
            var r = await _fileService.DeleteFile(oldImageId);
            if (!r.IsSuccess) _logger.LogWarning("Failed to delete old image {PublicId}", oldImageId);
        }
        if (oldDocId is not null)
        {
            var r = await _fileService.DeleteFile(oldDocId, CloudinaryDotNet.Actions.ResourceType.Raw);
            if (!r.IsSuccess) _logger.LogWarning("Failed to delete old document {PublicId}", oldDocId);
        }

        return Result<string>.Success("Translation sample updated successfully.");
    }

    public async Task<Result<TranslationSampleDto>> GetTranslationSampleBySlugAsync(string slug, CancellationToken ct)
    {
        var sample = await _translationSampleRepository.GetBySlugAsync(slug, ct);
        if (sample is null)
            return Result<TranslationSampleDto>.Failure("Translation sample not found", 404);
        var dto = new TranslationSampleDto
        {
            Id = sample.Id,
            Title = sample.Title,
            Slug = sample.Slug,
            Summary = sample.Summary,
            Client = sample.Client,
            IsClientConfidential = sample.IsClientConfidential,
            Industry = sample.Industry,
            ContentType = sample.ContentType,
            CompletedOn = sample.CompletedOn,
            ClientTestimonial = sample.ClientTestimonial,
            SourceText = sample.SourceText,
            TranslatedText = sample.TranslatedText,
            SourceWordCount = sample.SourceWordCount,
            Challenges = sample.Challenges,
            Approach = sample.Approach,
            DocumentUrl = sample.DocumentUrl,
            ImageUrl = sample.ImageUrl,
            IsFeatured = sample.IsFeatured,
            IsPublished = sample.IsPublished,
            DisplayOrder = sample.DisplayOrder
        };
        return Result<TranslationSampleDto>.Success(dto);
    }
}
