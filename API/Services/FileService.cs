using System.Diagnostics;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;

namespace API.Services;

public class FileService : IFileService
{
    private readonly Cloudinary _cloudinary;
    private readonly ILogger<FileService> _logger;

    public FileService(IOptions<CloudinaryConfigurations> config, ILogger<FileService> logger)
    {
        var account = new Account(config.Value.CloudName, config.Value.ApiKey, config.Value.ApiSecret);

        _cloudinary = new Cloudinary(account) { Api = { Secure = true } };
        _logger = logger;
    }

    public Task<Result<CloudUploadResult>> UploadImage(IFormFile file)
        => Upload(file, new ImageUploadParams(), "translator-portfolio/images");

    public Task<Result<CloudUploadResult>> UploadRawFile(IFormFile file)
        => Upload(file, new RawUploadParams(), "translator-portfolio/raws");

    private async Task<Result<CloudUploadResult>> Upload(IFormFile? file, RawUploadParams uploadParams, string folder)
    {
        if (file is null || file.Length == 0)
        {
            _logger.LogWarning("Upload rejected: no file or empty file. Folder {Folder}", folder);
            return Result<CloudUploadResult>.Failure("No file found", 400);
        }

        _logger.LogInformation(
            "Uploading file. Folder {Folder}, SizeBytes {SizeBytes}, ContentType {ContentType}",
            folder, file.Length, file.ContentType);

        var stopwatch = Stopwatch.StartNew();

        try
        {
            await using var stream = file.OpenReadStream();

            uploadParams.File = new FileDescription(file.FileName, stream);
            uploadParams.Folder = folder;
            uploadParams.UseFilename = false;
            uploadParams.UniqueFilename = true;

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);

            if (uploadResult.Error != null)
            {
                _logger.LogError(
                    "Cloudinary rejected the upload. Folder {Folder}, SizeBytes {SizeBytes}, CloudinaryError {CloudinaryError}",
                    folder, file.Length, uploadResult.Error.Message);

                return Result<CloudUploadResult>.Failure("File upload failed", 400);
            }

            _logger.LogInformation(
                "File uploaded. PublicId {PublicId}, Folder {Folder}, DurationMs {DurationMs}",
                uploadResult.PublicId, folder, stopwatch.ElapsedMilliseconds);

            return Result<CloudUploadResult>.Success(
                new CloudUploadResult(uploadResult.SecureUrl.ToString(), uploadResult.PublicId));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Upload to Cloudinary threw an exception. Folder {Folder}, DurationMs {DurationMs}",
                folder, stopwatch.ElapsedMilliseconds);

            return Result<CloudUploadResult>.Failure("File upload failed", 502);
        }
    }

    public async Task<Result<string>> DeleteFile(string publicId, ResourceType resourceType = ResourceType.Image)
    {
        _logger.LogInformation(
            "Deleting file. PublicId {PublicId}, ResourceType {ResourceType}",
            publicId, resourceType);

        try
        {
            var deletionParams = new DeletionParams(publicId)
            {
                ResourceType = resourceType
            };

            var result = await _cloudinary.DestroyAsync(deletionParams);

            if (result.Error != null)
            {
                _logger.LogError(
                    "Cloudinary failed to delete the file. PublicId {PublicId}, CloudinaryError {CloudinaryError}",
                    publicId, result.Error.Message);

                return Result<string>.Failure("File deletion failed", 400);
            }

            if (result.Result != "ok")
            {
                _logger.LogWarning(
                    "File not deleted, likely missing or already deleted. PublicId {PublicId}, CloudinaryResult {CloudinaryResult}",
                    publicId, result.Result);

                return Result<string>.Failure("File not found or already deleted", 404);
            }

            _logger.LogInformation("File deleted. PublicId {PublicId}", publicId);
            return Result<string>.Success("File deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Delete from Cloudinary threw an exception. PublicId {PublicId}", publicId);
            return Result<string>.Failure("File deletion failed", 502);
        }
    }
}