using System.ComponentModel.DataAnnotations;

namespace API.Dtos;
public class AddTranslationSampleDto
{
    [Required]
    public required string TranslationId { get; set; }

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
    public string TranslationId { get; set; } = null!;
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