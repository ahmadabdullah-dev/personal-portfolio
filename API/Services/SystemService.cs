namespace API.Services;

public class SystemService : ISystemService
{
    private readonly ISystemRepository _systemRepository;
    private readonly ILogger<SystemService> _logger;

    public SystemService(ISystemRepository systemRepository, ILogger<SystemService> logger)
    {
        _systemRepository = systemRepository;
        _logger = logger;
    }

    public async Task<bool> IsDbConnectedAsync(CancellationToken ct = default)
    {
        try
        {
            var isConnected = await _systemRepository.IsDbConnectedAsync(ct);

            if (isConnected)
                _logger.LogDebug("Database connectivity check passed");
            else
                _logger.LogWarning("Database connectivity check failed: database is unreachable");

            return isConnected;
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Database connectivity check was cancelled");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database connectivity check threw an exception");
            return false;
        }
    }
}