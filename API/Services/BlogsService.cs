namespace API.Services;

public class BlogsService : IBlogsService
{
    private readonly IBlogsRepository _blogsRepository;
    private readonly ILogger<BlogsService> _logger;
    private readonly IFileService _fileService;

    public BlogsService(
        IBlogsRepository blogsRepository,
        ILogger<BlogsService> logger,
        IFileService fileService)
    {
        _blogsRepository = blogsRepository;
        _logger = logger;
        _fileService = fileService;
    }

    public async Task<Result<string>> AddBlogAsync(AddBlogDto dto, CancellationToken ct)
    {
        _logger.LogInformation(
            "Adding blog. Slug {Slug}, HasImage {HasImage}", dto.Slug, dto.Image is not null);

        string? imageUrl = null;
        string? imagePublicId = null;

        if (dto.Image is not null)
        {
            var imageResult = await _fileService.UploadImage(dto.Image);

            if (!imageResult.IsSuccess)
            {
                _logger.LogWarning("Blog not added: image upload failed. Slug {Slug}", dto.Slug);
                return Result<string>.Failure(imageResult.Error!, 400);
            }

            imageUrl = imageResult.Value!.Url;
            imagePublicId = imageResult.Value.PublicId;
        }

        var newBlog = new Blog
        {
            ImageUrl = imageUrl,
            ImagePublicId = imagePublicId,
            Slug = dto.Slug,
            Title = dto.Title,
            Content = dto.Content,
            Tags = dto.Tags
        };

        try
        {
            await _blogsRepository.AddAsync(newBlog, ct);
            await _blogsRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save blog. Slug {Slug}", dto.Slug);

            if (imagePublicId is not null)
                await CleanupImageAsync(imagePublicId, "AddBlogFailed");

            return Result<string>.Failure("An error occurred while adding the blog.", 500);
        }

        _logger.LogInformation("Blog added. BlogId {BlogId}, Slug {Slug}", newBlog.Id, newBlog.Slug);
        return Result<string>.Success("Blog added successfully.");
    }

    public async Task<Result<BlogDto>> GetBlogBySlugAsync(string slug, CancellationToken ct)
    {
        _logger.LogInformation("Fetching blog. Slug {Slug}", slug);

        var blog = await _blogsRepository.GetBySlugAsync(slug, ct);

        if (blog is null)
        {
            _logger.LogWarning("Blog not found. Slug {Slug}", slug);
            return Result<BlogDto>.Failure("Blog not found", 404);
        }

        var blogDto = new BlogDto
        {
            Id = blog.Id,
            ImageUrl = blog.ImageUrl,
            Slug = blog.Slug,
            Title = blog.Title,
            Content = blog.Content,
            Tags = blog.Tags,
            CreatedAt = blog.CreatedAt
        };

        return Result<BlogDto>.Success(blogDto);
    }

    public async Task<Result<PagedList<BlogDto>>> GetAllBlogsAsync(PaginationParams p, CancellationToken ct)
    {
        _logger.LogInformation("Fetching blogs. Page {Page}, PageSize {PageSize}", p.Page, p.PageSize);

        var blogs = await _blogsRepository.GetAllAsync(p, ct);

        var dtos = new PagedList<BlogDto>
        {
            Items = blogs.Items.Select(blog => new BlogDto
            {
                Id = blog.Id,
                Content = blog.Content,
                ImageUrl = blog.ImageUrl,
                Slug = blog.Slug,
                Title = blog.Title,
                Tags = blog.Tags,
                CreatedAt = blog.CreatedAt
            }).ToList(),

            CurrentPage = blogs.CurrentPage,
            TotalCount = blogs.TotalCount,
            TotalPages = blogs.TotalPages
        };

        _logger.LogInformation(
            "Fetched {ItemCount} blogs (page {CurrentPage} of {TotalPages}, total {TotalCount})",
            dtos.Items.Count, dtos.CurrentPage, dtos.TotalPages, dtos.TotalCount);

        return Result<PagedList<BlogDto>>.Success(dtos);
    }

    public async Task<Result<string>> DeleteBlogAsync(string id, CancellationToken ct)
    {
        _logger.LogInformation("Deleting blog. BlogId {BlogId}", id);

        var blog = await _blogsRepository.GetByIdAsync(id, ct);

        if (blog is null)
        {
            _logger.LogWarning("Blog to delete not found. BlogId {BlogId}", id);
            return Result<string>.Failure("Blog not found", 404);
        }

        try
        {
            _blogsRepository.Remove(blog);
            await _blogsRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete blog. BlogId {BlogId}", id);
            return Result<string>.Failure("An error occurred while deleting the blog.", 500);
        }

        if (blog.ImagePublicId is not null)
            await CleanupImageAsync(blog.ImagePublicId, "BlogDeleted");

        _logger.LogInformation("Blog deleted. BlogId {BlogId}", id);
        return Result<string>.Success("Blog deleted successfully.");
    }

    public async Task<Result<string>> UpdateBlogAsync(UpdateBlogDto dto, CancellationToken ct)
    {
        _logger.LogInformation("Updating blog. BlogId {BlogId}, ReplacingImage {ReplacingImage}", dto.Id, dto.Image is not null);

        var blog = await _blogsRepository.GetByIdAsync(dto.Id, ct);

        if (blog is null)
        {
            _logger.LogWarning("Blog to update not found. BlogId {BlogId}", dto.Id);
            return Result<string>.Failure("Blog not found", 404);
        }

        string? oldImagePublicId = null;
        string? newImagePublicId = null;

        if (dto.Image is not null)
        {
            var uploadResult = await _fileService.UploadImage(dto.Image);

            if (!uploadResult.IsSuccess)
            {
                _logger.LogWarning("Blog not updated: image upload failed. BlogId {BlogId}", dto.Id);
                return Result<string>.Failure(uploadResult.Error!, 400);
            }

            oldImagePublicId = blog.ImagePublicId;
            newImagePublicId = uploadResult.Value!.PublicId;

            blog.ImageUrl = uploadResult.Value.Url;
            blog.ImagePublicId = newImagePublicId;
        }

        blog.Slug = dto.Slug ?? blog.Slug;
        blog.Title = dto.Title ?? blog.Title;
        blog.Content = dto.Content ?? blog.Content;
        blog.Tags = dto.Tags ?? blog.Tags;

        try
        {
            _blogsRepository.Update(blog);
            await _blogsRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update blog. BlogId {BlogId}", dto.Id);

            if (newImagePublicId is not null)
                await CleanupImageAsync(newImagePublicId, "UpdateBlogFailed");

            return Result<string>.Failure("An error occurred while updating the blog.", 500);
        }

        if (oldImagePublicId is not null)
            await CleanupImageAsync(oldImagePublicId, "ImageReplaced");

        _logger.LogInformation("Blog updated. BlogId {BlogId}", dto.Id);
        return Result<string>.Success("Blog updated successfully.");
    }

    private async Task CleanupImageAsync(string publicId, string reason)
    {
        var result = await _fileService.DeleteFile(publicId);

        if (!result.IsSuccess)
            _logger.LogWarning("Orphaned image left in cloud storage. PublicId {PublicId}, Reason {Reason}", publicId, reason);
        else
            _logger.LogInformation("Cleaned up image. PublicId {PublicId}, Reason {Reason}", publicId, reason);
    }
}