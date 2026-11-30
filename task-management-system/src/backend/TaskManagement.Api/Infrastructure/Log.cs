namespace TaskManagement.Api.Infrastructure;

internal static partial class Log
{
    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception")]
    public static partial void Unhandled(ILogger logger, Exception exception);
}
