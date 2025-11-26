using glTFLoader.Schema;
using GraphicalAssetPackager.Models;
using GraphicalAssetPackager.Tests.Auxiliary;

namespace GraphicalAssetPackager.Tests.ModelsTests
{
    public class GLTFWithResolvedUriDataTests
    {
        [Fact]
        public void ConstructorThrowsArgNullExceptionWhenGLTFIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new GLTFWithResolvedUriData(null, new Dictionary<string, byte[]>())
                );
        }

        [Fact]
        public void ConstructorThrowsArgNullExceptionWhenResolvedBufferDataIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new GLTFWithResolvedUriData(new Gltf(), null)
                );
        }

        [Fact]
        public async Task ConstructorThrowsArgExceptionWhenBufferDataIsNotResolved()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneExternalBufferAsync();

            Assert.Throws<ArgumentException>(
                () => new GLTFWithResolvedUriData(glTFData.GlTF, new Dictionary<string, byte[]>())
                );
        }

        [Fact]
        public async Task ConstructorThrowsArgExceptionWhenBufferDataIsPartiallyResolved()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.DuplicateExternalBufferAsync();
            var bufferFileName01 = glTFData.ExternalBufferInformationCollection[0].Name;
            var bufferFileData01 = glTFData.ExternalBufferInformationCollection[0].Data;

            var resolvedData = new Dictionary<string, byte[]>()
            {
                { bufferFileName01, bufferFileData01 }
            };

            Assert.Throws<ArgumentException>(
                () => new GLTFWithResolvedUriData(glTFData.GlTF, resolvedData)
                );
        }

        [Fact]
        public async Task ConstructorThrowsArgExceptionWhenResolvedBufferDataLengthIsGreaterThanDeclared()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneExternalBufferExceedingDeclaredLengthAsync();
            var bufferFileName = glTFData.ExternalBufferInformationCollection[0].Name;
            var bufferFileData = glTFData.ExternalBufferInformationCollection[0].Data;

            var resolvedData = new Dictionary<string, byte[]>()
            {
                { bufferFileName, bufferFileData }
            };

            Assert.Throws<ArgumentException>(
                () => new GLTFWithResolvedUriData(glTFData.GlTF, resolvedData)
                );
        }

        [Fact]
        public async Task ConstructorThrowsArgExceptionWhenResolvedBufferDataLengthIsLessThanDeclared()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneExternalBufferSubceedingDeclaredLengthAsync();
            var bufferFileName = glTFData.ExternalBufferInformationCollection[0].Name;
            var bufferFileData = glTFData.ExternalBufferInformationCollection[0].Data;

            var resolvedData = new Dictionary<string, byte[]>()
            {
                { bufferFileName, bufferFileData }
            };

            Assert.Throws<ArgumentException>(
                () => new GLTFWithResolvedUriData(glTFData.GlTF, resolvedData)
                );
        }

        [Fact]
        public async Task ConstructorDoesNotThrowWhenBufferDataIsResolved()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneExternalBufferAsync();
            var bufferFileName = glTFData.ExternalBufferInformationCollection[0].Name;
            var bufferFileData = glTFData.ExternalBufferInformationCollection[0].Data;

            var resolvedData = new Dictionary<string, byte[]>()
            {
                { bufferFileName, bufferFileData }
            };

            var exception =
                Record.Exception(() => new GLTFWithResolvedUriData(glTFData.GlTF, resolvedData));

            Assert.Null(exception);
        }
    }
}
