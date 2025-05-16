using Microsoft.Extensions.Logging;

namespace CompMagic.AddressSanitizer.Configuration;

internal static class DefaultLoggerFactory
{
    public static ILogger CreateConsoleLogger()
    {
        using ILoggerFactory factory = LoggerFactory.Create(builder => builder.AddConsole());
        ILogger logger = factory.CreateLogger(nameof(AddressSanitizer));
        return logger;
    }
}