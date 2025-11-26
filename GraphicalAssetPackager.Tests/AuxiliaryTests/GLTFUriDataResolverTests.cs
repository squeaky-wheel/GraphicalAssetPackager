using glTFLoader.Schema;
using GraphicalAssetPackager.Auxiliary;
using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using GraphicalAssetPackager.Resources;
using GraphicalAssetPackager.Tests.Auxiliary;
using Moq;
using System.IO.Abstractions;

namespace GraphicalAssetPackager.Tests.AuxiliaryTests
{
    public class GLTFUriDataResolverTests
    {
        [Fact]
        public void ConstructorMustThrowArgNullExceptionWhenUserNotifierIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new GLTFUriDataResolver(null, Mock.Of<IFileSystem>())
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullExceptionWhenFileSystemIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new GLTFUriDataResolver(Mock.Of<IUserNotifier>(), null)
                );
        }

        [Fact]
        public async Task ResolveAsyncMustThrowArgNullExceptionWhenGLTFIsAbsent()
        {
            var sut = new GLTFUriDataResolver(Mock.Of<IUserNotifier>(), Mock.Of<IFileSystem>());

            await Assert.ThrowsAsync<ArgumentNullException>(
                () => sut.ResolveAsync(null, new List<string>())
                );
        }

        [Fact]
        public async Task ResolveAsyncMustThrowArgNullExceptionWhenFilePathsAreAbsent()
        {
            var sut = new GLTFUriDataResolver(Mock.Of<IUserNotifier>(), Mock.Of<IFileSystem>());

            await Assert.ThrowsAsync<ArgumentNullException>(
                () => sut.ResolveAsync(new Gltf(), null)
                );
        }

        [Fact]
        public async Task ResolveAsyncMustNotifyAndThrowNotImplementedWhenGLTFContainsDataUriBuffer()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneDataUriBufferAsync();

            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new GLTFUriDataResolver(userNotifierMock.Object, Mock.Of<IFileSystem>());

            await Assert.ThrowsAsync<NotImplementedException>(
                () => sut.ResolveAsync(glTFData.GlTF, Array.Empty<string>())
                );

            userNotifierMock
                .Verify(n => n.NotifyError(UserVisibleMessages.DataUrlUnsupportedMessage), Times.Once);
        }

        [Fact]
        public async Task ResolveAsyncMustNotifyAndThrowNotImplementedWhenGLTFContainsDataUriAndBinaryFileBuffers()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneExternalOneDataUriBuffersAsync();
            var bufferFilePath = glTFData.ExternalBufferInformationCollection[0].Path;
            var bufferFileData = glTFData.ExternalBufferInformationCollection[0].Data;

            var userNotifierMock = new Mock<IUserNotifier>();
            var fileSystemMock = new Mock<IFileSystem>();

            MockFileExistsAndReturnsData(fileSystemMock, bufferFilePath, bufferFileData);

            var sut = new GLTFUriDataResolver(userNotifierMock.Object, fileSystemMock.Object);

            await Assert.ThrowsAsync<NotImplementedException>(
                () => sut.ResolveAsync(glTFData.GlTF, [bufferFilePath])
                );

            userNotifierMock
                .Verify(n => n.NotifyError(UserVisibleMessages.DataUrlUnsupportedMessage), Times.Once);
        }

        [Fact]
        public async Task ResolveAsyncMustNotifyAndThrowArgExceptionWhenGLTFContainsFileBufferButNoPathSupplied()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneExternalBufferAsync();
            var bufferFileName = glTFData.ExternalBufferInformationCollection[0].Name;
            var bufferFilePath = glTFData.ExternalBufferInformationCollection[0].Path;
            var bufferFileData = glTFData.ExternalBufferInformationCollection[0].Data;

            var userNotifierMock = new Mock<IUserNotifier>();
            var fileSystemMock = new Mock<IFileSystem>();

            MockFileExistsAndReturnsData(fileSystemMock, bufferFilePath, bufferFileData);

            var sut = new GLTFUriDataResolver(userNotifierMock.Object, fileSystemMock.Object);

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.ResolveAsync(glTFData.GlTF, Array.Empty<string>() /* Path not provided. */)
                );

            userNotifierMock
                .Verify(n => n.NotifyError(
                    It.Is<string>(
                        s => s.Contains(UserVisibleMessages.BufferDataFilePathNotFoundMessage)
                            && s.Contains(bufferFileName)
                        )
                    ), Times.Once);
        }

        [Fact]
        public async Task ResolveAsyncMustNotifyAndThrowArgExceptionWhenGLTFContainsFileBuffersWithAndWithoutPathSupplied()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.DuplicateExternalBufferAsync();
            var suppliedBufferFilePath = glTFData.ExternalBufferInformationCollection[0].Path;
            var suppliedBufferFileData = glTFData.ExternalBufferInformationCollection[0].Data;
            var unsuppliedBufferFileName = glTFData.ExternalBufferInformationCollection[1].Name;
            var unsuppliedBufferFilePath = glTFData.ExternalBufferInformationCollection[1].Path;
            var unsuppliedBufferFileData = glTFData.ExternalBufferInformationCollection[1].Data;

            var userNotifierMock = new Mock<IUserNotifier>();
            var fileSystemMock = new Mock<IFileSystem>();

            MockFileExistsAndReturnsData(fileSystemMock, suppliedBufferFilePath, suppliedBufferFileData);
            MockFileExistsAndReturnsData(fileSystemMock, unsuppliedBufferFilePath, unsuppliedBufferFileData);

            var sut = new GLTFUriDataResolver(userNotifierMock.Object, fileSystemMock.Object);

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.ResolveAsync(glTFData.GlTF, [suppliedBufferFilePath /* unsupplied path is excluded. */]) 
                );

            userNotifierMock
                .Verify(n => n.NotifyError(
                    It.Is<string>(
                        s => s.Contains(UserVisibleMessages.BufferDataFilePathNotFoundMessage)
                            && s.Contains(unsuppliedBufferFileName)
                        )
                    ), Times.Once);
        }

        [Fact]
        public async Task ResolveAsyncMustNotifyAndThrowArgExceptionWhenGLTFContainsNonExistentFileBuffer()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneExternalBufferAsync();
            var bufferFilePath = glTFData.ExternalBufferInformationCollection[0].Path;
            var bufferFileData = glTFData.ExternalBufferInformationCollection[0].Data;

            var userNotifierMock = new Mock<IUserNotifier>();
            var fileSystemMock = new Mock<IFileSystem>();

            MockFileDoesNotExist(fileSystemMock, bufferFilePath);

            var sut = new GLTFUriDataResolver(userNotifierMock.Object, fileSystemMock.Object);

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.ResolveAsync(glTFData.GlTF, [bufferFilePath])
                );

            userNotifierMock
                .Verify(n => n.NotifyError(
                    It.Is<string>(
                        s => s.Contains(UserVisibleMessages.BufferDataFileDoesNotExist)
                            && s.Contains(bufferFilePath)
                        )
                    ), Times.Once);
        }

        [Fact]
        public async Task ResolveAsyncMustNotifyAndThrowArgExceptionWhenGLTFContainsExistentAndNonExistentFileBuffers()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.DuplicateExternalBufferAsync();
            var existentBufferPath = glTFData.ExternalBufferInformationCollection[0].Path;
            var existentBufferData = glTFData.ExternalBufferInformationCollection[0].Data;
            var nonExistentBufferPath = glTFData.ExternalBufferInformationCollection[1].Path;

            var userNotifierMock = new Mock<IUserNotifier>();
            var fileSystemMock = new Mock<IFileSystem>();

            MockFileExistsAndReturnsData(fileSystemMock, existentBufferPath, existentBufferData);
            MockFileDoesNotExist(fileSystemMock, nonExistentBufferPath);

            var sut = new GLTFUriDataResolver(userNotifierMock.Object, fileSystemMock.Object);

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.ResolveAsync(
                    glTFData.GlTF, [existentBufferPath, nonExistentBufferPath]
                    )
                );

            userNotifierMock
                .Verify(n => n.NotifyError(
                    It.Is<string>(
                        s => s.Contains(UserVisibleMessages.BufferDataFileDoesNotExist)
                            && s.Contains(nonExistentBufferPath)
                        )
                    ), Times.Once);
        }

        [Fact]
        public async Task ResolveAsyncMustNotifyAndThrowArgExceptionWhenBufferLengthExceedsDeclaredLength()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneExternalBufferExceedingDeclaredLengthAsync();
            var bufferFileName = glTFData.ExternalBufferInformationCollection[0].Name;
            var bufferFilePath = glTFData.ExternalBufferInformationCollection[0].Path;
            var bufferFileData = glTFData.ExternalBufferInformationCollection[0].Data;

            var userNotifierMock = new Mock<IUserNotifier>();
            var fileSystemMock = new Mock<IFileSystem>();

            MockFileExistsAndReturnsData(fileSystemMock, bufferFilePath, bufferFileData);

            var sut = new GLTFUriDataResolver(userNotifierMock.Object, fileSystemMock.Object);

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.ResolveAsync(glTFData.GlTF, [bufferFilePath])
                );

            userNotifierMock
                .Verify(n => n.NotifyError(
                    It.Is<string>(
                        s => s.Contains(UserVisibleMessages.DeclaredAndReadBufferDataLengthMismatch)
                            && s.Contains(bufferFilePath)
                            && s.Contains(bufferFileData.Length.ToString())
                            && s.Contains(
                                glTFData.GlTF.Buffers.First(b => b.Uri == bufferFileName).ByteLength.ToString()
                                )
                        )
                    ), Times.Once);
        }

        [Fact]
        public async Task ResolveAsyncMustNotifyAndThrowArgExceptionWhenBufferLengthSubceedsDeclaredLength()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneExternalBufferSubceedingDeclaredLengthAsync();
            var bufferFileName = glTFData.ExternalBufferInformationCollection[0].Name;
            var bufferFilePath = glTFData.ExternalBufferInformationCollection[0].Path;
            var bufferFileData = glTFData.ExternalBufferInformationCollection[0].Data;

            var userNotifierMock = new Mock<IUserNotifier>();
            var fileSystemMock = new Mock<IFileSystem>();

            MockFileExistsAndReturnsData(fileSystemMock, bufferFilePath, bufferFileData);

            var sut = new GLTFUriDataResolver(userNotifierMock.Object, fileSystemMock.Object);

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.ResolveAsync(glTFData.GlTF, [bufferFilePath])
                );

            userNotifierMock
                .Verify(n => n.NotifyError(
                    It.Is<string>(
                        s => s.Contains(UserVisibleMessages.DeclaredAndReadBufferDataLengthMismatch)
                            && s.Contains(bufferFilePath)
                            && s.Contains(bufferFileData.Length.ToString())
                            && s.Contains(
                                glTFData.GlTF.Buffers.First(b => b.Uri == bufferFileName).ByteLength.ToString()
                                )
                        )
                    ), Times.Once);
        }

        [Fact]
        public async Task ResolveAsyncMustReturnGLTFWithResolvedUriDataWhenGLTFContainsExistentFileBuffer()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneExternalBufferAsync();
            var bufferFileName = glTFData.ExternalBufferInformationCollection[0].Name;
            var bufferFilePath = glTFData.ExternalBufferInformationCollection[0].Path;
            var bufferFileData = glTFData.ExternalBufferInformationCollection[0].Data;

            var userNotifierMock = new Mock<IUserNotifier>();
            var fileSystemMock = new Mock<IFileSystem>();

            MockFileExistsAndReturnsData(fileSystemMock, bufferFilePath, bufferFileData);

            var sut = new GLTFUriDataResolver(userNotifierMock.Object, fileSystemMock.Object);

            var gLTFWithResolvedUriData = await sut.ResolveAsync(glTFData.GlTF, [bufferFilePath]);
            var resolvedBufferFileData = gLTFWithResolvedUriData.ResolvedBufferData[bufferFileName];

            Assert.Equal(bufferFileData, resolvedBufferFileData);
        }

        [Fact]
        public async Task ResolveAsyncMustPassCancellationTokenToFileReadingMethod()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneExternalBufferAsync();
            var bufferFilePath = glTFData.ExternalBufferInformationCollection[0].Path;
            var bufferFileData = glTFData.ExternalBufferInformationCollection[0].Data;

            var fileSystemMock = new Mock<IFileSystem>();

            using var cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = cancellationTokenSource.Token;

            MockFileExistsAndReturnsData(fileSystemMock, bufferFilePath, bufferFileData, cancellationToken);

            var sut = new GLTFUriDataResolver(Mock.Of<IUserNotifier>(), fileSystemMock.Object);

            await sut.ResolveAsync(glTFData.GlTF, [bufferFilePath], cancellationToken);

            fileSystemMock.Verify(
                fs => fs.File.ReadAllBytesAsync(bufferFilePath, cancellationToken),
                Times.Once
                );
        }

        [Fact]
        public async Task ResolveAsyncMustReturnGLTFWithResolvedUriDataWhenGLTFContainsMultipleExistentFileBuffers()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.DuplicateExternalBufferAsync();
            var bufferFileName01 = glTFData.ExternalBufferInformationCollection[0].Name;
            var bufferFilePath01 = glTFData.ExternalBufferInformationCollection[0].Path;
            var bufferFileData01 = glTFData.ExternalBufferInformationCollection[0].Data;
            var bufferFileName02 = glTFData.ExternalBufferInformationCollection[1].Name;
            var bufferFilePath02 = glTFData.ExternalBufferInformationCollection[1].Path;
            var bufferFileData02 = glTFData.ExternalBufferInformationCollection[1].Data;

            var userNotifierMock = new Mock<IUserNotifier>();
            var fileSystemMock = new Mock<IFileSystem>();

            MockFileExistsAndReturnsData(fileSystemMock, bufferFilePath01, bufferFileData01);
            MockFileExistsAndReturnsData(fileSystemMock, bufferFilePath02, bufferFileData02);

            var sut = new GLTFUriDataResolver(userNotifierMock.Object, fileSystemMock.Object);

            var gLTFWithResolvedUriData =
                await sut.ResolveAsync(glTFData.GlTF, [bufferFilePath01, bufferFilePath02]);

            var resolvedBufferFileData01 = gLTFWithResolvedUriData.ResolvedBufferData[bufferFileName01];
            var resolvedBufferFileData02 = gLTFWithResolvedUriData.ResolvedBufferData[bufferFileName02];

            Assert.Equal(bufferFileData01, resolvedBufferFileData01);
            Assert.Equal(bufferFileData02, resolvedBufferFileData02);
        }

        private static void MockFileExistsAndReturnsData(
            Mock<IFileSystem> fileSystemMock,
            string filePath,
            byte[] data,
            CancellationToken cancellationToken = default
            )
        {
            fileSystemMock
                .Setup(fs => fs.File.Exists(filePath))
                .Returns(true);
            fileSystemMock
                .Setup(fs => fs.File.ReadAllBytesAsync(filePath, cancellationToken))
                .ReturnsAsync(data);
        }

        private static void MockFileDoesNotExist(
            Mock<IFileSystem> fileSystemMock,
            string filePath
            )
        {
            fileSystemMock
                .Setup(fs => fs.File.Exists(filePath))
                .Returns(false);
        }
    }
}
