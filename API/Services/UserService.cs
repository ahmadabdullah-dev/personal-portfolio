using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace API.Services;

public class UserService : IUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IHttpContextAccessor httpContextAccessor,
        UserManager<IdentityUser> userManager,
        ILogger<UserService> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
        _logger = logger;
    }

    public string? GetCurrentUserId()
    {
        return _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    public string? GetCurrentUserRole()
    {
        return _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Role);
    }

    public async Task<Result<UserDTO>> CurrentUserAsync()
    {
        var userId = GetCurrentUserId();
        var role = GetCurrentUserRole();

        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(role))
        {
            _logger.LogWarning("Current user lookup failed: no authenticated user. HasUserId {HasUserId}, HasRole {HasRole}",
                !string.IsNullOrEmpty(userId), !string.IsNullOrEmpty(role));

            return Result<UserDTO>.Failure("You must be logged in to perform this action.", 401);
        }

        _logger.LogDebug("Fetching current user. UserId {UserId}", userId);

        IdentityUser? user;
        try
        {
            user = await _userManager.FindByIdAsync(userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load current user. UserId {UserId}", userId);
            return Result<UserDTO>.Failure("An error occurred while loading your account.", 500);
        }

        if (user is null)
        {
            _logger.LogWarning("Authenticated user not found in the database. UserId {UserId}, Role {Role}", userId, role);

            return Result<UserDTO>.Failure("We couldn't find your account. It may have been removed or deactivated.", 404);
        }

        return Result<UserDTO>.Success(new UserDTO(user.Email!, role));
    }
}