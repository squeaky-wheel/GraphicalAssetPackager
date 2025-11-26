using GraphicalAssetPackager.Auxiliary;
using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using static GraphicalAssetPackager.Resources.UserVisibleMessages;
using Moq;
using static GraphicalAssetPackager.Constants.SupportedGLTFFileExtensionConstants;
using static GraphicalAssetPackager.Tests.Auxiliary.GetTestData;
using GraphicalAssetPackager.Tests.Auxiliary;

namespace GraphicalAssetPackager.Tests.AuxiliaryTests
{
    public class GLTFResolvingDataLoaderTests
    {
        [Fact]
        public void ConstructorMustThrowArgNullWhenGLTFLoaderIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new GLTFResolvingDataLoader(
                    null, Mock.Of<IGLTFUriDataResolver>(), Mock.Of<IUserNotifier>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenGLTFUriDataResolverIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new GLTFResolvingDataLoader(
                    Mock.Of<IGLTFLoader>(), null, Mock.Of<IUserNotifier>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenUserNotifierIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new GLTFResolvingDataLoader(
                    Mock.Of<IGLTFLoader>(), Mock.Of<IGLTFUriDataResolver>(), null
                    )
                );
        }

        [Fact]
        public async Task LoadGLTFDataForPackagingAsyncMustThrowArgNullWhenFilePathsAreAbsent()
        {
            var sut = new GLTFResolvingDataLoader(
                Mock.Of<IGLTFLoader>(), Mock.Of<IGLTFUriDataResolver>(), Mock.Of<IUserNotifier>()
                );

            await Assert.ThrowsAsync<ArgumentNullException>(
                () => sut.LoadGLTFDataForPackagingAsync(null)
                );
        }

        [Fact]
        public async Task LoadGLTFDataForPackagingAsyncMustThrowAndNotifyWhenFilePathsAreEmpty()
        {
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new GLTFResolvingDataLoader(
                Mock.Of<IGLTFLoader>(), Mock.Of<IGLTFUriDataResolver>(), userNotifierMock.Object
                );

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.LoadGLTFDataForPackagingAsync([])
                );

            userNotifierMock.Verify(
                un => un.NotifyError(
                    It.Is<string>(m => m.Contains(ListOfGLTFRelatedFilePathsEmpty))
                    ),
                Times.Once()
                );
        }

        [Fact]
        public async Task LoadGLTFDataForPackagingAsyncMustThrowAndNotifyWhenFilePathsContainUnsupportedFile()
        {
            var userNotifierMock = new Mock<IUserNotifier>();

            string[] glTFRelatedFilePaths =
            {
                Path.Combine("Drive:", "directory", $"unsupported_file.exe"),
            };

            var sut = new GLTFResolvingDataLoader(
                Mock.Of<IGLTFLoader>(), Mock.Of<IGLTFUriDataResolver>(), userNotifierMock.Object
                );

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.LoadGLTFDataForPackagingAsync(glTFRelatedFilePaths)
                );

            userNotifierMock.Verify(
                un => un.NotifyError(
                    It.Is<string>(
                        m => m.Contains(ListOfGLTFRelatedFilePathsContainsUnsupportedFile)
                        && m.Contains(Path.GetFileName(glTFRelatedFilePaths[0]))
                        )
                    ),
                Times.Once()
                );
        }

        [Fact]
        public async Task LoadGLTFDataForPackagingAsyncMustThrowAndNotifyWhenFilePathsContainUnsupportedFiles()
        {
            var userNotifierMock = new Mock<IUserNotifier>();

            string[] glTFRelatedFilePaths =
            {
                Path.Combine("Drive:", "directory", $"unsupported_file.exe"),
                Path.Combine("Drive:", "directory", $"unsupported_file.txt")
            };

            var sut = new GLTFResolvingDataLoader(
                Mock.Of<IGLTFLoader>(), Mock.Of<IGLTFUriDataResolver>(), userNotifierMock.Object
                );

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.LoadGLTFDataForPackagingAsync(glTFRelatedFilePaths)
                );

            userNotifierMock.Verify(
                un => un.NotifyError(
                    It.Is<string>(
                        m =>m.Contains(ListOfGLTFRelatedFilePathsContainsUnsupportedFiles)
                        && m.Contains(Path.GetFileName(glTFRelatedFilePaths[0]))
                        && m.Contains(Path.GetFileName(glTFRelatedFilePaths[1]))
                        )
                    ),
                Times.Once()
                );
        }

        [Fact]
        public async Task LoadGLTFDataForPackagingAsyncMustThrowAndNotifyWhenFilePathsContainSupportedAndUnsupportedFiles()
        {
            var userNotifierMock = new Mock<IUserNotifier>();

            const string UnsupportedFileName01 = "unsupported_file.exe";
            const string UnsupportedFileName02 = "unsupported_file.txt";
            const string SupportedFileName01 = $"supported_file{GLTFFileExtension}";
            const string SupportedFileName02 = $"supported_file{GLTFExternalBufferFileExtension}";

            string[] glTFRelatedFilePaths =
            {
                Path.Combine("Drive:", "directory", UnsupportedFileName01),
                Path.Combine("Drive:", "directory", SupportedFileName01),
                Path.Combine("Drive:", "directory", UnsupportedFileName02),
                Path.Combine("Drive:", "directory", SupportedFileName02)
            };

            var sut = new GLTFResolvingDataLoader(
                Mock.Of<IGLTFLoader>(), Mock.Of<IGLTFUriDataResolver>(), userNotifierMock.Object
                );

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.LoadGLTFDataForPackagingAsync(glTFRelatedFilePaths)
                );

            userNotifierMock.Verify(
                un => un.NotifyError(
                    It.Is<string>(
                        m => m.Contains(ListOfGLTFRelatedFilePathsContainsUnsupportedFiles)
                        && m.Contains(UnsupportedFileName01)
                        && m.Contains(UnsupportedFileName02)
                        && !m.Contains(SupportedFileName01)
                        && !m.Contains(SupportedFileName02)
                        )
                    ),
                Times.Once()
                );
        }

        [Fact]
        public async Task LoadGLTFDataForPackagingAsyncMustThrowAndNotifyWhenFilePathsContainNoGLTFFile()
        {
            var userNotifierMock = new Mock<IUserNotifier>();

            string[] glTFRelatedFilePaths =
            {
                Path.Combine("Drive:", "directory", $"cube01{GLTFExternalBufferFileExtension}"),
                Path.Combine("Drive:", "directory", $"cube02{GLTFExternalBufferFileExtension}")
            };

            var sut = new GLTFResolvingDataLoader(
                Mock.Of<IGLTFLoader>(), Mock.Of<IGLTFUriDataResolver>(), userNotifierMock.Object
                );

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.LoadGLTFDataForPackagingAsync(glTFRelatedFilePaths)
                );

            userNotifierMock.Verify(
                un => un.NotifyError(
                    It.Is<string>(
                        m => m.Contains(ListOfGLTFRelatedFilePathsContainsNoGLTFFiles)
                        )
                    ),
                Times.Once()
                );
        }

        [Fact]
        public async Task LoadGLTFDataForPackagingAsyncMustThrowAndNotifyWhenFilePathsContainMoreThaOneGLTFFile()
        {
            var userNotifierMock = new Mock<IUserNotifier>();

            string[] glTFRelatedFilePaths =
            {
                Path.Combine("Drive:", "directory", $"cube{GLTFFileExtension}"),
                Path.Combine("Drive:", "directory", $"sphere{GLTFFileExtension}"),
                Path.Combine("Drive:", "directory", $"cube{GLTFExternalBufferFileExtension}")
            };

            var sut = new GLTFResolvingDataLoader(
                Mock.Of<IGLTFLoader>(), Mock.Of<IGLTFUriDataResolver>(), userNotifierMock.Object
                );

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.LoadGLTFDataForPackagingAsync(glTFRelatedFilePaths)
                );

            userNotifierMock.Verify(
                un => un.NotifyError(
                    It.Is<string>(
                        m => m.Contains(ListOfGLTFRelatedFilePathsContainsMoreThanOneGLTFFile)
                        )
                    ),
                Times.Once()
                );
        }

        [Fact]
        public async Task LoadGLTFDataForPackagingAsyncMustLoadGLTFFromFilePointedByTheGLTFFilePath()
        {
            var testDataWithGLTFToLoad = await GLTF.Cube.With.OneExternalBufferAsync();
            var glTFWithResolvedUriData = testDataWithGLTFToLoad.ToGLTFWithResolvedUriData();

            var glTFFilePath = Path.Combine("Drive:", "directory", testDataWithGLTFToLoad.GlTFFileName);
            var glTFRelatedFilePaths = new List<string> { glTFFilePath };
            foreach (var externalBufferInformation in testDataWithGLTFToLoad.ExternalBufferInformationCollection)
            {
                glTFRelatedFilePaths.Add(Path.Combine("Drive:", "directory", externalBufferInformation.Name));
            }

            var glTFLoaderMock = new Mock<IGLTFLoader>();
            glTFLoaderMock.Setup(
                l => l.LoadGLTFFromFileAsync(glTFFilePath, It.IsAny<CancellationToken>())
                ).ReturnsAsync(testDataWithGLTFToLoad.GlTF);

            var glTFUriDataResolverMock = new Mock<IGLTFUriDataResolver>();
            glTFUriDataResolverMock.Setup(
                l => l.ResolveAsync(testDataWithGLTFToLoad.GlTF, glTFRelatedFilePaths, It.IsAny<CancellationToken>())
                ).ReturnsAsync(glTFWithResolvedUriData);

            var sut = new GLTFResolvingDataLoader(
                glTFLoaderMock.Object, glTFUriDataResolverMock.Object, Mock.Of<IUserNotifier>()
                );

            await sut.LoadGLTFDataForPackagingAsync(glTFRelatedFilePaths);

            glTFLoaderMock.Verify(
                l => l.LoadGLTFFromFileAsync(glTFFilePath, It.IsAny<CancellationToken>()),
                Times.Once()
                );
        }

        [Fact]
        public async Task LoadGLTFDataForPackagingAsyncMustPassCancellationTokenToLoadGLTFFromFileAsync()
        {
            var testDataWithGLTFToLoad = await GLTF.Cube.With.OneExternalBufferAsync();
            var glTFWithResolvedUriData = testDataWithGLTFToLoad.ToGLTFWithResolvedUriData();

            var glTFFilePath = Path.Combine("Drive:", "directory", testDataWithGLTFToLoad.GlTFFileName);
            var glTFRelatedFilePaths = new List<string> { glTFFilePath };
            foreach (var externalBufferInformation in testDataWithGLTFToLoad.ExternalBufferInformationCollection)
            {
                glTFRelatedFilePaths.Add(Path.Combine("Drive:", "directory", externalBufferInformation.Name));
            }

            using var cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = cancellationTokenSource.Token;

            var glTFLoaderMock = new Mock<IGLTFLoader>();
            glTFLoaderMock.Setup(
                l => l.LoadGLTFFromFileAsync(glTFFilePath, cancellationToken)
                ).ReturnsAsync(testDataWithGLTFToLoad.GlTF);

            var glTFUriDataResolverMock = new Mock<IGLTFUriDataResolver>();
            glTFUriDataResolverMock.Setup(
                l => l.ResolveAsync(testDataWithGLTFToLoad.GlTF, glTFRelatedFilePaths, It.IsAny<CancellationToken>())
                ).ReturnsAsync(glTFWithResolvedUriData);

            var sut = new GLTFResolvingDataLoader(
                glTFLoaderMock.Object, glTFUriDataResolverMock.Object, Mock.Of<IUserNotifier>()
                );

            await sut.LoadGLTFDataForPackagingAsync(glTFRelatedFilePaths, cancellationToken);

            glTFLoaderMock.Verify(
                l => l.LoadGLTFFromFileAsync(glTFFilePath, cancellationToken),
                Times.Once()
                );
        }

        [Fact]
        public async Task LoadGLTFDataForPackagingAsyncMustResolveGLTFDataFromLoadedGLTFAndGLTFRelatedFilePaths()
        {
            var testDataWithGLTFToLoad = await GLTF.Cube.With.OneExternalBufferAsync();
            var glTFWithResolvedUriData = testDataWithGLTFToLoad.ToGLTFWithResolvedUriData();

            var glTFFilePath = Path.Combine("Drive:", "directory", testDataWithGLTFToLoad.GlTFFileName);
            var glTFRelatedFilePaths = new List<string> { glTFFilePath };
            foreach (var externalBufferInformation in testDataWithGLTFToLoad.ExternalBufferInformationCollection)
            {
                glTFRelatedFilePaths.Add(Path.Combine("Drive:", "directory", externalBufferInformation.Name));
            }

            var glTFLoaderMock = new Mock<IGLTFLoader>();
            glTFLoaderMock.Setup(
                l => l.LoadGLTFFromFileAsync(glTFFilePath, It.IsAny<CancellationToken>())
                ).ReturnsAsync(testDataWithGLTFToLoad.GlTF);

            var glTFUriDataResolverMock = new Mock<IGLTFUriDataResolver>();
            glTFUriDataResolverMock.Setup(
                l => l.ResolveAsync(testDataWithGLTFToLoad.GlTF, glTFRelatedFilePaths, It.IsAny<CancellationToken>())
                ).ReturnsAsync(glTFWithResolvedUriData);

            var sut = new GLTFResolvingDataLoader(
                glTFLoaderMock.Object, glTFUriDataResolverMock.Object, Mock.Of<IUserNotifier>()
                );

            await sut.LoadGLTFDataForPackagingAsync(glTFRelatedFilePaths);

            glTFUriDataResolverMock.Verify(
                l => l.ResolveAsync(testDataWithGLTFToLoad.GlTF, glTFRelatedFilePaths, It.IsAny<CancellationToken>()),
                Times.Once()
                );
        }

        [Fact]
        public async Task LoadGLTFDataForPackagingAsyncMustPassCancellationTokenToResolveAsync()
        {
            var testDataWithGLTFToLoad = await GLTF.Cube.With.OneExternalBufferAsync();
            var glTFWithResolvedUriData = testDataWithGLTFToLoad.ToGLTFWithResolvedUriData();

            var glTFFilePath = Path.Combine("Drive:", "directory", testDataWithGLTFToLoad.GlTFFileName);
            var glTFRelatedFilePaths = new List<string> { glTFFilePath };
            foreach (var externalBufferInformation in testDataWithGLTFToLoad.ExternalBufferInformationCollection)
            {
                glTFRelatedFilePaths.Add(Path.Combine("Drive:", "directory", externalBufferInformation.Name));
            }

            using var cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = cancellationTokenSource.Token;

            var glTFLoaderMock = new Mock<IGLTFLoader>();
            glTFLoaderMock.Setup(
                l => l.LoadGLTFFromFileAsync(glTFFilePath, It.IsAny<CancellationToken>())
                ).ReturnsAsync(testDataWithGLTFToLoad.GlTF);

            var glTFUriDataResolverMock = new Mock<IGLTFUriDataResolver>();
            glTFUriDataResolverMock.Setup(
                l => l.ResolveAsync(testDataWithGLTFToLoad.GlTF, glTFRelatedFilePaths, cancellationToken)
                ).ReturnsAsync(glTFWithResolvedUriData);

            var sut = new GLTFResolvingDataLoader(
                glTFLoaderMock.Object, glTFUriDataResolverMock.Object, Mock.Of<IUserNotifier>()
                );

            await sut.LoadGLTFDataForPackagingAsync(glTFRelatedFilePaths, cancellationToken);

            glTFUriDataResolverMock.Verify(
                l => l.ResolveAsync(testDataWithGLTFToLoad.GlTF, glTFRelatedFilePaths, cancellationToken),
                Times.Once()
                );
        }

        [Fact]
        public async Task LoadGLTFDataForPackagingAsyncMustReturnPackagingDataWithGLTFFileNameAndResolvedData()
        {
            var testDataWithGLTFToLoad = await GLTF.Cube.With.OneExternalBufferAsync();
            var glTFWithResolvedUriData = testDataWithGLTFToLoad.ToGLTFWithResolvedUriData();

            var glTFFilePath = Path.Combine("Drive:", "directory", testDataWithGLTFToLoad.GlTFFileName);
            var glTFRelatedFilePaths = new List<string> { glTFFilePath };
            foreach (var externalBufferInformation in testDataWithGLTFToLoad.ExternalBufferInformationCollection)
            {
                glTFRelatedFilePaths.Add(Path.Combine("Drive:", "directory", externalBufferInformation.Name));
            }

            var glTFLoaderMock = new Mock<IGLTFLoader>();
            glTFLoaderMock.Setup(
                l => l.LoadGLTFFromFileAsync(glTFFilePath, It.IsAny<CancellationToken>())
                ).ReturnsAsync(testDataWithGLTFToLoad.GlTF);

            var glTFUriDataResolverMock = new Mock<IGLTFUriDataResolver>();
            glTFUriDataResolverMock.Setup(
                l => l.ResolveAsync(testDataWithGLTFToLoad.GlTF, glTFRelatedFilePaths, It.IsAny<CancellationToken>())
                ).ReturnsAsync(glTFWithResolvedUriData);

            var sut = new GLTFResolvingDataLoader(
                glTFLoaderMock.Object, glTFUriDataResolverMock.Object, Mock.Of<IUserNotifier>()
                );

            var packagingData = await sut.LoadGLTFDataForPackagingAsync(glTFRelatedFilePaths);

            Assert.Equal(testDataWithGLTFToLoad.GlTFFileName, packagingData.GLTFFileName);
            Assert.Same(glTFWithResolvedUriData, packagingData.GLTFWithResolvedUriData);
        }
    }
}
