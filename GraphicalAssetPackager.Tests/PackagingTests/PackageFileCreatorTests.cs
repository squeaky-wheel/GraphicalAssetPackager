using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using static GraphicalAssetPackager.Constants.GraphicalAssetPackageFileConstants;
using GraphicalAssetPackager.Packaging;
using Moq;
using System.IO.Abstractions;
using static GraphicalAssetPackager.Tests.Auxiliary.GetTestData;
using GraphicalAssetPackager.Models;
using GraphicalAssetPackager.Resources;

namespace GraphicalAssetPackager.Tests.PackagingTests
{
    public class PackageFileCreatorTests
    {
        [Fact]
        public void ConstructorMustThrowArgNullWhenPackagerIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new PackageFileCreator(
                    null,
                    Mock.Of<IFileSystem>(),
                    Mock.Of<IUserNotifier>(),
                    GraphicalAssetPackageFileOutputDirectoryPath
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenFileSystemIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new PackageFileCreator(
                    Mock.Of<IPackager>(),
                    null,
                    Mock.Of<IUserNotifier>(),
                    GraphicalAssetPackageFileOutputDirectoryPath
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenUserNotifierIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new PackageFileCreator(
                    Mock.Of<IPackager>(),
                    Mock.Of<IFileSystem>(),
                    null,
                    GraphicalAssetPackageFileOutputDirectoryPath
                    )
                );
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("     ")]
        public void ConstructorMustThrowArgExceptionWhenGraphicalAssetPackageFileOutputDirPathIsAbsent(string path)
        {
            Assert.Throws<ArgumentException>(
                () => new PackageFileCreator(
                    Mock.Of<IPackager>(),
                    Mock.Of<IFileSystem>(),
                    Mock.Of<IUserNotifier>(),
                    path
                    )
                );
        }

        [Fact]
        public async Task CreateGraphicalAssetPackageFileAsyncMustThrowArgNullWhenPackagingDataIsAbsent()
        {
            var sut = new PackageFileCreator(
                Mock.Of<IPackager>(), Mock.Of<IFileSystem>(), Mock.Of<IUserNotifier>(),
                GraphicalAssetPackageFileOutputDirectoryPath
                );

            await Assert.ThrowsAsync<ArgumentNullException>(
                () => sut.CreateGraphicalAssetPackageFileAsync(null)
                );
        }

        [Fact]
        public async Task CreateGraphicalAssetPackageFileAsyncMustPackageGraphicalAssetFromGLTFWithResolvedData()
        {
            var glTFTestData = await GLTF.Cube.With.OneExternalBufferAsync();
            var glTFWithResolvedUriData = glTFTestData.ToGLTFWithResolvedUriData();
            var packagingData =
                new GLTFDataForPackaging(
                    glTFTestData.GlTFFileName,
                    glTFWithResolvedUriData
                    );

            var packagerMock = new Mock<IPackager>();

            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.Directory).Returns(Mock.Of<IDirectory>());
            fileSystemMock.Setup(fs => fs.File).Returns(Mock.Of<IFile>());

            var sut = new PackageFileCreator(
                packagerMock.Object, fileSystemMock.Object, Mock.Of<IUserNotifier>(),
                GraphicalAssetPackageFileOutputDirectoryPath
                );

            await sut.CreateGraphicalAssetPackageFileAsync(packagingData);

            packagerMock.Verify(
                p => p.PackageGraphicalAsset(glTFWithResolvedUriData),
                Times.Once
                );
        }

        [Fact]
        public async Task CreateGraphicalAssetPackageFileAsyncMustCreateOutputDirectory()
        {
            var glTFTestData = await GLTF.Cube.With.OneExternalBufferAsync();
            var glTFWithResolvedUriData = glTFTestData.ToGLTFWithResolvedUriData();
            var packagingData =
                new GLTFDataForPackaging(
                    glTFTestData.GlTFFileName,
                    glTFWithResolvedUriData
                    );

            var packagerMock = new Mock<IPackager>();

            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.Directory).Returns(Mock.Of<IDirectory>());
            fileSystemMock.Setup(fs => fs.File).Returns(Mock.Of<IFile>());

            var sut = new PackageFileCreator(
                packagerMock.Object, fileSystemMock.Object, Mock.Of<IUserNotifier>(),
                GraphicalAssetPackageFileOutputDirectoryPath
                );

            await sut.CreateGraphicalAssetPackageFileAsync(packagingData);

            fileSystemMock.Verify(
                fs => fs.Directory.CreateDirectory(GraphicalAssetPackageFileOutputDirectoryPath),
                Times.Once
                );
        }

        [Fact]
        public async Task CreateGraphicalAssetPackageFileAsyncMustWritePackageToAFileInOutputDirUnderSameNameAsGLTFFile()
        {
            var glTFTestData = await GLTF.Cube.With.OneExternalBufferAsync();
            var glTFWithResolvedUriData = glTFTestData.ToGLTFWithResolvedUriData();
            var packagingData =
                new GLTFDataForPackaging(
                    glTFTestData.GlTFFileName,
                    glTFWithResolvedUriData
                    );

            var expectedFileWritePath =
                Path.Combine(
                    GraphicalAssetPackageFileOutputDirectoryPath,
                    Path.ChangeExtension(glTFTestData.GlTFFileName, GraphicalAssetPackageFileExtension)
                    );

            byte[] packageBytes = [0xFF, 0x8A, 0xFF];
            var packagerMock = new Mock<IPackager>();
            packagerMock.Setup(
                p => p.PackageGraphicalAsset(glTFWithResolvedUriData)
                ).Returns(packageBytes);

            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.Directory).Returns(Mock.Of<IDirectory>());
            fileSystemMock.Setup(fs => fs.File).Returns(Mock.Of<IFile>());

            var sut = new PackageFileCreator(
                packagerMock.Object, fileSystemMock.Object, Mock.Of<IUserNotifier>(),
                GraphicalAssetPackageFileOutputDirectoryPath
                );

            await sut.CreateGraphicalAssetPackageFileAsync(packagingData);

            fileSystemMock.Verify(
                fs => fs.File.WriteAllBytesAsync(
                    expectedFileWritePath, packageBytes, It.IsAny<CancellationToken>()
                    ),
                Times.Once
                );
        }

        [Fact]
        public async Task CreateGraphicalAssetPackageFileAsyncMustNotifyAboutPackageCreationIfPackageFileWrittenTo()
        {
            var glTFTestData = await GLTF.Cube.With.OneExternalBufferAsync();
            var glTFWithResolvedUriData = glTFTestData.ToGLTFWithResolvedUriData();
            var packagingData =
                new GLTFDataForPackaging(
                    glTFTestData.GlTFFileName,
                    glTFWithResolvedUriData
                    );

            var expectedFileWritePath =
                Path.Combine(
                    GraphicalAssetPackageFileOutputDirectoryPath,
                    Path.ChangeExtension(glTFTestData.GlTFFileName, GraphicalAssetPackageFileExtension)
                    );

            byte[] packageBytes = [0xFF, 0x8A, 0xFF];
            var packagerMock = new Mock<IPackager>();
            packagerMock.Setup(
                p => p.PackageGraphicalAsset(glTFWithResolvedUriData)
                ).Returns(packageBytes);

            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.Directory).Returns(Mock.Of<IDirectory>());
            fileSystemMock.Setup(fs => fs.File).Returns(Mock.Of<IFile>());

            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new PackageFileCreator(
                packagerMock.Object, fileSystemMock.Object, userNotifierMock.Object,
                GraphicalAssetPackageFileOutputDirectoryPath
                );

            await sut.CreateGraphicalAssetPackageFileAsync(packagingData);

            fileSystemMock.Verify(
                fs => fs.File.WriteAllBytesAsync(
                    expectedFileWritePath, packageBytes, It.IsAny<CancellationToken>()
                    ),
                Times.Once
                );

            userNotifierMock.Verify(
                un => un.NotifyInformation(
                    It.Is<string>(
                        m => m.Contains(UserVisibleMessages.GraphicalAssetPackageFileCreated)
                        && m.Contains(expectedFileWritePath)
                        )
                    ),
                Times.Once
                );
        }

        [Fact]
        public async Task CreateGraphicalAssetPackageFileAsyncMusPassCancellationTokenToFileWritingMethod()
        {
            var glTFTestData = await GLTF.Cube.With.OneExternalBufferAsync();
            var glTFWithResolvedUriData = glTFTestData.ToGLTFWithResolvedUriData();
            var packagingData =
                new GLTFDataForPackaging(
                    glTFTestData.GlTFFileName,
                    glTFWithResolvedUriData
                    );

            var expectedFileWritePath =
                Path.Combine(
                    GraphicalAssetPackageFileOutputDirectoryPath,
                    Path.ChangeExtension(glTFTestData.GlTFFileName, GraphicalAssetPackageFileExtension)
                    );

            byte[] packageBytes = [0xFF, 0x8A, 0xFF];
            var packagerMock = new Mock<IPackager>();
            packagerMock.Setup(
                p => p.PackageGraphicalAsset(glTFWithResolvedUriData)
                ).Returns(packageBytes);

            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.Directory).Returns(Mock.Of<IDirectory>());
            fileSystemMock.Setup(fs => fs.File).Returns(Mock.Of<IFile>());

            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new PackageFileCreator(
                packagerMock.Object, fileSystemMock.Object, userNotifierMock.Object,
                GraphicalAssetPackageFileOutputDirectoryPath
                );

            using var cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = cancellationTokenSource.Token;

            await sut.CreateGraphicalAssetPackageFileAsync(packagingData, cancellationToken);

            fileSystemMock.Verify(
                fs => fs.File.WriteAllBytesAsync(
                    expectedFileWritePath, packageBytes, cancellationToken
                    ),
                Times.Once
                );
        }

        [Fact]
        public async Task CreateGraphicalAssetPackageFileAsyncMustNotNotifyAboutPackageCreationWhenPackageWritingThrows()
        {
            var glTFTestData = await GLTF.Cube.With.OneExternalBufferAsync();
            var glTFWithResolvedUriData = glTFTestData.ToGLTFWithResolvedUriData();
            var packagingData =
                new GLTFDataForPackaging(
                    glTFTestData.GlTFFileName,
                    glTFWithResolvedUriData
                    );

            var expectedFileWritePath =
                Path.Combine(
                    GraphicalAssetPackageFileOutputDirectoryPath,
                    Path.ChangeExtension(glTFTestData.GlTFFileName, GraphicalAssetPackageFileExtension)
                    );

            byte[] packageBytes = [0xFF, 0x8A, 0xFF];
            var packagerMock = new Mock<IPackager>();
            packagerMock.Setup(
                p => p.PackageGraphicalAsset(glTFWithResolvedUriData)
                ).Returns(packageBytes);

            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.Directory).Returns(Mock.Of<IDirectory>());
            var fileMock = new Mock<IFile>();
            fileMock.Setup(
                f => f.WriteAllBytesAsync(
                    expectedFileWritePath, packageBytes, It.IsAny<CancellationToken>()
                    )
                ).Throws(() => new Exception("Bad things happened while writing the file."));
            fileSystemMock.Setup(fs => fs.File).Returns(fileMock.Object);

            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new PackageFileCreator(
                packagerMock.Object, fileSystemMock.Object, userNotifierMock.Object,
                GraphicalAssetPackageFileOutputDirectoryPath
                );

            await Assert.ThrowsAsync<Exception>(
                () => sut.CreateGraphicalAssetPackageFileAsync(packagingData)
                );

            userNotifierMock.Verify(
                un => un.NotifyInformation(
                    It.Is<string>(
                        m => m.Contains(UserVisibleMessages.GraphicalAssetPackageFileCreated)
                        && m.Contains(expectedFileWritePath)
                        )
                    ),
                Times.Never
                );
        }
    }
}
