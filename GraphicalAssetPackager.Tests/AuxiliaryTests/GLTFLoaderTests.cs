using GraphicalAssetPackager.Auxiliary;
using GraphicalAssetPackager.Tests.Auxiliary;
using Moq;
using System.IO.Abstractions;

namespace GraphicalAssetPackager.Tests.AuxiliaryTests
{
    public class GLTFLoaderTests
    {
        [Fact]
        public void ConstructorMustThrowArgNullExceptionWhenFileSystemIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new GLTFLoader(null)
                );
        }

        [Fact]
        public async Task LoadGLTFFromFileAsyncMustThrowArgExceptionWhenFilePathIsAbsent()
        {
            var sut = new GLTFLoader(Mock.Of<IFileSystem>());

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.LoadGLTFFromFileAsync(null)
                );
        }

        [Fact]
        public async Task LoadGLTFFromFileAsyncMustThrowArgExceptionWhenFilePathIsEmpty()
        {
            var sut = new GLTFLoader(Mock.Of<IFileSystem>());

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.LoadGLTFFromFileAsync(string.Empty)
                );
        }

        [Fact]
        public async Task LoadGLTFFromFileAsyncMustThrowArgExceptionWhenFilePathIsWhiteSpace()
        {
            var sut = new GLTFLoader(Mock.Of<IFileSystem>());

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.LoadGLTFFromFileAsync("  ")
                );
        }

        [Fact]
        public async Task LoadGLTFFromFileAsyncMustThrowArgExceptionWhenFileDoesNotExist()
        {
            var pathToNonExistentFile = Path.Combine("Drive:", "Dir", "NonExistentFile.extension");

            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock
                .Setup(fs => fs.File.Exists(pathToNonExistentFile))
                .Returns(false);

            var sut = new GLTFLoader(fileSystemMock.Object);

            await Assert.ThrowsAsync<ArgumentException>(
                () => sut.LoadGLTFFromFileAsync(pathToNonExistentFile)
                );
        }

        [Fact]
        public async Task LoadGLTFFromFileAsyncMustReturnGLTFWhenFileExistsAndContainsGLTFStructure()
        {
            var pathToExistingFile = Path.Combine("Drive:", "Dir", "ExistingFile.extension");
            var existingFileContents = await GetTestData.GLTF.Cube.AnyGLTFAsStringAsync();

            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock
                .Setup(fs => fs.File.Exists(pathToExistingFile))
                .Returns(true);
            fileSystemMock
                .Setup(fs => fs.File.ReadAllTextAsync(pathToExistingFile, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingFileContents);

            var sut = new GLTFLoader(fileSystemMock.Object);

            var glTF = await sut.LoadGLTFFromFileAsync(pathToExistingFile);

            Assert.NotNull(glTF);
        }

        [Fact]
        public async Task LoadGLTFFromFileAsyncMustPassCancellationTokenToFileReadingMethod()
        {
            var pathToExistingFile = Path.Combine("Drive:", "Dir", "ExistingFile.extension");
            var existingFileContents = await GetTestData.GLTF.Cube.AnyGLTFAsStringAsync();

            using var tokenSource = new CancellationTokenSource();
            var cancellationToken = tokenSource.Token;

            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock
                .Setup(fs => fs.File.Exists(pathToExistingFile))
                .Returns(true);
            fileSystemMock
                .Setup(fs => fs.File.ReadAllTextAsync(pathToExistingFile, cancellationToken))
                .ReturnsAsync(existingFileContents);

            var sut = new GLTFLoader(fileSystemMock.Object);

            await sut.LoadGLTFFromFileAsync(pathToExistingFile, cancellationToken);

            fileSystemMock.Verify(
                fs => fs.File.ReadAllTextAsync(pathToExistingFile, cancellationToken),
                Times.Once
                );
        }

        [Fact]
        public void LoadGLTFFromFileAsyncMustThrowWhenFileExistsAndContainsNonJSONData()
        {
            var pathToExistingFile = Path.Combine("Drive:", "Dir", "ExistingFile.extension");
            var existingFileContents = "Non-JSON data";

            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock
                .Setup(fs => fs.File.Exists(pathToExistingFile))
                .Returns(true);
            fileSystemMock
                .Setup(fs => fs.File.ReadAllTextAsync(pathToExistingFile, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingFileContents);

            var sut = new GLTFLoader(fileSystemMock.Object);

            Assert.ThrowsAnyAsync<Exception>(
                () => sut.LoadGLTFFromFileAsync(pathToExistingFile)
                );
        }
    }
}
