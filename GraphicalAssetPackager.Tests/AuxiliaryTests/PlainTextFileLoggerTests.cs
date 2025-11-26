using GraphicalAssetPackager.Auxiliary;
using static GraphicalAssetPackager.Constants.LoggerConstants;
using GraphicalAssetPackager.Resources;
using Moq;
using System.IO.Abstractions;

namespace GraphicalAssetPackager.Tests.AuxiliaryTests
{
    public class PlainTextFileLoggerTests
    {
        [Fact]
        public void ConstructorMustThrowArgNullWhenFileSystemIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new PlainTextFileLogger(null, Mock.Of<IDateTimeProvider>(), LogFilePath)
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenDateTimeProviderIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new PlainTextFileLogger(Mock.Of<IFileSystem>(), null, LogFilePath)
                );
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("     ")]
        [InlineData("   ")]
        public void ConstructorMustThrowArgExceptionWhenLogFilePathIsAbsentOrEmptyOrWhitespace(
            string logFilePath
            )
        {
            Assert.Throws<ArgumentException>(
                () => new PlainTextFileLogger(
                    Mock.Of<IFileSystem>(), Mock.Of<IDateTimeProvider>(), logFilePath
                    )
                );
        }

        [Fact]
        public async Task LogExceptionAsyncMustLogAttemptToLogAbsentExceptionWithUTCTimestamp()
        {
            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.File).Returns(Mock.Of<IFile>());
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            var logFilePath = Path.Combine("Disk:", "directory", "absent_exception_log.txt");

            dateTimeProviderMock
                .Setup(dtp => dtp.GetCurrentTimeUTC())
                .Returns(new DateTime(2000, 08, 27, 07, 15, 59, DateTimeKind.Utc));

            var sut =
                new PlainTextFileLogger(fileSystemMock.Object, dateTimeProviderMock.Object, logFilePath);

            await sut.LogExceptionAsync(null);

            fileSystemMock
                .Verify(fs =>fs.File.AppendAllTextAsync(
                    logFilePath,
                    It.Is<string>(
                        s => s.Contains(LogMessages.RquestToLogNullException) &&
                        s.Contains($"[2000-08-27 07:15:59Z]") &&
                        s.Contains($"[{LogMessages.SeverityException}]")
                        ),
                    It.IsAny<CancellationToken>()
                    ), Times.Once);
        }

        [Fact]
        public async Task LogExceptionAsyncMusPassCancellationTokenToAppendTextWhenExceptionIsAbsent()
        {
            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.File).Returns(Mock.Of<IFile>());
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            var logFilePath = Path.Combine("Disk:", "directory", "absent_exception_log.txt");

            dateTimeProviderMock
                .Setup(dtp => dtp.GetCurrentTimeUTC())
                .Returns(new DateTime(2000, 08, 27, 07, 15, 59, DateTimeKind.Utc));

            var sut =
                new PlainTextFileLogger(fileSystemMock.Object, dateTimeProviderMock.Object, logFilePath);

            using var cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = cancellationTokenSource.Token;

            await sut.LogExceptionAsync(null, cancellationToken);

            fileSystemMock
                .Verify(fs => fs.File.AppendAllTextAsync(
                    logFilePath,
                    It.Is<string>(
                        s => s.Contains(LogMessages.RquestToLogNullException) &&
                        s.Contains($"[2000-08-27 07:15:59Z]") &&
                        s.Contains($"[{LogMessages.SeverityException}]")
                        ),
                    cancellationToken
                    ), Times.Once);
        }

        [Fact]
        public async Task LogExceptionAsyncMustLogExceptionWithUTCTimestamp()
        {
            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.File).Returns(Mock.Of<IFile>());
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            var logFilePath = Path.Combine("Disk:", "directory", "exception_log.txt");

            dateTimeProviderMock
                .Setup(dtp => dtp.GetCurrentTimeUTC())
                .Returns(new DateTime(2010, 02, 14, 02, 44, 30, DateTimeKind.Utc));

            var sut =
                new PlainTextFileLogger(fileSystemMock.Object, dateTimeProviderMock.Object, logFilePath);

            var exceptionToLog = new Exception("Exception message describing the problem.");

            await sut.LogExceptionAsync(exceptionToLog);

            fileSystemMock
                .Verify(fs => fs.File.AppendAllTextAsync(
                    logFilePath,
                    It.Is<string>(
                        s => s.Contains(exceptionToLog.ToString()) &&
                        s.Contains($"[2010-02-14 02:44:30Z]") &&
                        s.Contains($"[{LogMessages.SeverityException}]")
                        ),
                    It.IsAny<CancellationToken>()
                    ), Times.Once);
        }

        [Fact]
        public async Task LogExceptionAsyncMustPassCancellationTokenToAppendTextWhenLoggingException()
        {
            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.File).Returns(Mock.Of<IFile>());
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            var logFilePath = Path.Combine("Disk:", "directory", "exception_log.txt");

            dateTimeProviderMock
                .Setup(dtp => dtp.GetCurrentTimeUTC())
                .Returns(new DateTime(2010, 02, 14, 02, 44, 30, DateTimeKind.Utc));

            var sut =
                new PlainTextFileLogger(fileSystemMock.Object, dateTimeProviderMock.Object, logFilePath);

            using var cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = cancellationTokenSource.Token;

            var exceptionToLog = new Exception("Exception message describing the problem.");

            await sut.LogExceptionAsync(exceptionToLog, cancellationToken);

            fileSystemMock
                .Verify(fs => fs.File.AppendAllTextAsync(
                    logFilePath,
                    It.Is<string>(
                        s => s.Contains(exceptionToLog.ToString()) &&
                        s.Contains($"[2010-02-14 02:44:30Z]") &&
                        s.Contains($"[{LogMessages.SeverityException}]")
                        ),
                    cancellationToken
                    ), Times.Once);
        }
    }
}
