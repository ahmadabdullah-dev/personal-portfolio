using System.ComponentModel.DataAnnotations;

namespace API.Dtos;

public class AddTranslationDto
{
    public IFormFile? Image { get; set; }
    public required string Language { get; set; }
    public string? LanguageCode { get; set; }
    public required string SourceLanguage { get; set; }
    public string? Slug { get; set; }
    public string? Tagline { get; set; }
    public string? Description { get; set; }
    public decimal? PricePerWord { get; set; }
    public string? Currency { get; set; } 
    public string? PriceNote { get; set; }
    public bool IsPublished { get; set; } = true;
    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
}
public class TranslationDto
{
    public string? Id { get; set; }
    public string? Language { get; set; }
    public string? LanguageCode { get; set; }
    public required string SourceLanguage { get; set; }
    public string? Slug { get; set; }
    public string? Tagline { get; set; }
    public string? Description { get; set; }
    public decimal? PricePerWord { get; set; }
    public string? Currency { get; set; }
    public string? PriceNote { get; set; }
    public bool IsPublished { get; set; } = true;
    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
    public string? ImageUrl { get; set; }
}


public class UpdateTranslationDto
{
    public required string Id { get; set; }
    public IFormFile? Image { get; set; }
    public string? Language { get; set; }
    public string? LanguageCode { get; set; }
    public string? SourceLanguage { get; set; }
    public string? Slug { get; set; }
    public string? Tagline { get; set; }
    public string? Description { get; set; }
    public decimal? PricePerWord { get; set; }
    public string? Currency { get; set; }
    public string? PriceNote { get; set; }
    public bool IsPublished { get; set; } 
    public bool? IsFeatured { get; set; }
    public int? DisplayOrder { get; set; }
}

public class AddTranslationSampleDto
{
    [Required]
    [StringLength(200)]
    public required string Title { get; set; }

    [StringLength(200)]
    public string? Slug { get; set; }

    [StringLength(1000)]
    public string? Summary { get; set; }

    [StringLength(200)]
    public string? Client { get; set; }
    public bool IsClientConfidential { get; set; }

    [StringLength(100)]
    public string? Industry { get; set; }

    [StringLength(100)]
    public string? ContentType { get; set; }

    public DateOnly? CompletedOn { get; set; }

    [StringLength(2000)]
    public string? ClientTestimonial { get; set; }
    public string? SourceText { get; set; }
    public string? TranslatedText { get; set; }

    [Range(0, int.MaxValue)]
    public int? SourceWordCount { get; set; }
    public string? Challenges { get; set; }
    public string? Approach { get; set; }
    public IFormFile? Document { get; set; }
    public IFormFile? Image { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPublished { get; set; } = true;

    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; set; }
}
public class TranslationSampleDto
{
    public string Id { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string? Slug { get; set; }
    public string? Summary { get; set; }
    public string? Client { get; set; }
    public bool IsClientConfidential { get; set; }
    public string? Industry { get; set; }
    public string? ContentType { get; set; }
    public DateOnly? CompletedOn { get; set; }
    public string? ClientTestimonial { get; set; }
    public string? SourceText { get; set; }
    public string? TranslatedText { get; set; }
    public int? SourceWordCount { get; set; }
    public string? Challenges { get; set; }
    public string? Approach { get; set; }
    public string? DocumentUrl { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }
    public IFormFile? Document { get; set; }
    public IFormFile? Image { get; set; }
}
public class UpdateTranslationSampleDto
{
    public required string Id { get; set; }
    public string? Title { get; set; } 
    public string? Slug { get; set; }
    public string? Summary { get; set; }
    public string? Client { get; set; }
    public bool IsClientConfidential { get; set; }
    public string? Industry { get; set; }
    public string? ContentType { get; set; }
    public DateOnly? CompletedOn { get; set; }
    public string? ClientTestimonial { get; set; }
    public string? SourceText { get; set; }
    public string? TranslatedText { get; set; }
    public int? SourceWordCount { get; set; }
    public string? Challenges { get; set; }
    public string? Approach { get; set; }
    public string? DocumentUrl { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }
    public IFormFile? Document { get; set; }
    public IFormFile? Image { get; set; }
}