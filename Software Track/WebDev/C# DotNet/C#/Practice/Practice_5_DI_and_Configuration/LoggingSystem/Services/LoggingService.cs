using Microsoft.Extensions.Options;

public class LoggingService
{
    private readonly LoggingSettings _loggingSettings;
    private readonly ILogger<LoggingService> _logger;

    public LoggingService(IOptions<LoggingSettings> options, ILogger<LoggingService> logger)
    {
        _logger = logger;
        _loggingSettings = options.Value;
    }

    public void LogApplicationStartup()
    {
        if(!_loggingSettings.EnableLogging) return;

        _logger.LogInformation("Application Name : {ApplicationName}\nLogging Enabled : {EnableLogging}\nApplication Started Successfully", _loggingSettings.ApplicationName, _loggingSettings.EnableLogging);
    
        _logger.LogWarning("Memory usage is high.");

        _logger.LogError("Database connection failed.");

    
    }
}