using Microsoft.Extensions.Options;

public class PingService
{
    private readonly PingSettings _pingSettings;
    private readonly ILogger<PingService> _logger;
    public PingService(ILogger<PingService> logger,IOptions<PingSettings> pingSettings)
    {
        _logger = logger;
        _pingSettings = pingSettings.Value;
    }

    public void LogPingInterval()
    {
        _logger.LogInformation("Ping Interval : {PingInterval} seconds", _pingSettings.PingInterval);
    }

}