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