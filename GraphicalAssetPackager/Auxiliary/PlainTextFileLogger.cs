using static GraphicalAssetPackager.Constants.LoggerConstants;
using GraphicalAssetPackager.Resources;
using System.IO.Abstractions;

namespace GraphicalAssetPackager.Auxiliary
{
    public class PlainTextFileLogger : ILogger
    {
        private readonly IFileSystem fileSystem;
        private readonly IDateTimeProvider dateTimeProvider;
        private readonly string logFilePath;

        public PlainTextFileLogger(
            IFileSystem fileSystem,
            IDateTimeProvider dateTimeProvider,
            string logFilePath
            )
        {
            this.fileSystem = fileSystem
                ?? throw new ArgumentNullException(nameof(fileSystem));
            this.dateTimeProvider = dateTimeProvider
                ?? throw new ArgumentNullException(nameof(dateTimeProvider));

            if (string.IsNullOrWhiteSpace(logFilePath))
            {
                throw new ArgumentException(
                    "Log file path is either absent, empty or consists only of white-space.",
                    nameof(logFilePath)
                    );
            }

            this.logFilePath = logFilePath;
        }

        public async Task LogExceptionAsync(
            Exception exception,
            CancellationToken cancellationToken = default
            )
        {
            if (exception == null)
            {
                await this.fileSystem.File.AppendAllTextAsync(
                    this.logFilePath,
                    $"[{this.dateTimeProvider.GetCurrentTimeUTC().ToString(DateTimeFormatString)}]" +
                    $" [{LogMessages.SeverityException}]" +
                    $" {LogMessages.RquestToLogNullException} ({Environment.StackTrace})" +
                    $"{Environment.NewLine}",
                    cancellationToken
                    );

                return;
            }

            await this.fileSystem.File.AppendAllTextAsync(
                this.logFilePath,
                $"[{this.dateTimeProvider.GetCurrentTimeUTC().ToString(DateTimeFormatString)}]" +
                $" [{LogMessages.SeverityException}] {exception.ToString()}" +
                $"{Environment.NewLine}",
                cancellationToken
                );
        }
    }
}
