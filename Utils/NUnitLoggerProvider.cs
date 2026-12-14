using Microsoft.Extensions.Logging;
using NUnit.Framework;

namespace PlaywrightTests.Utils;

public sealed class NUnitLoggerProvider : ILoggerProvider
{
    public ILogger CreateLogger(string categoryName)
        => new NUnitLogger(categoryName);

    public void Dispose()
    {
    }

    private sealed class NUnitLogger : ILogger
    {
        private readonly string _categoryName;

        public NUnitLogger(string categoryName)
        {
            _categoryName = categoryName;
        }

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
            => null;

        public bool IsEnabled(LogLevel logLevel)
            => logLevel != LogLevel.None;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            var message = formatter(state, exception);

            var level = logLevel switch
            {
                LogLevel.Trace => "trce",
                LogLevel.Debug => "dbug",
                LogLevel.Information => "info",
                LogLevel.Warning => "warn",
                LogLevel.Error => "fail",
                LogLevel.Critical => "crit",
                _ => logLevel.ToString()
            };

            var logMessage =
                $"{DateTime.Now:HH:mm:ss.fff} " +
                $"{level}: {_categoryName}[{eventId.Id}] " +
                $"{message}";

            if (exception is not null)
            {
                logMessage +=
                    Environment.NewLine + exception;
            }

            TestContext.Progress.WriteLine(logMessage);
        }
    }
}