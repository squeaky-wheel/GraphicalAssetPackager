using static GraphicalAssetPackager.Constants.SupportedGLTFFileExtensionConstants;
using GraphicalAssetPackager.Models;
using GraphicalAssetPackager.Tests.Auxiliary;

namespace GraphicalAssetPackager.Tests.ModelsTests
{
    public class GLTFDataForPackagingTests
    {
        [Fact]
        public async Task ConstructorThrowsArgNullWhenGLTFFileNameIsAbsent(
            )
        {
            var glTFWithResolvedUriData = await GetGLTFWithResolvedUriDataAsync();

            Assert.Throws<ArgumentNullException>(
                () => new GLTFDataForPackaging(null, glTFWithResolvedUriData)
                );
        }

        [Theory]
        [InlineData("cube.txt")]
        [InlineData("cube.png")]
        [InlineData("cube.bin")]
        [InlineData("cube.glb")]
        [InlineData("cube")]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ConstructorThrowsArgExceptionWhenGLTFFileNameDoesNotHaveGLTFExtension(string fileName)
        {
            var glTFWithResolvedUriData = await GetGLTFWithResolvedUriDataAsync();

            Assert.Throws<ArgumentException>(
                () => new GLTFDataForPackaging(fileName, glTFWithResolvedUriData)
                );
        }

        [Fact]
        public void ConstructorThrowsArgNullWhenGLTFWithResolvedUriDataIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new GLTFDataForPackaging($"cube{GLTFFileExtension}", null)
                );
        }

        [Fact]
        public async Task ConstructorDoesNotThrowWhenGLTFFileNameHasTheGLTFExtension()
        {
            var glTFWithResolvedUriData = await GetGLTFWithResolvedUriDataAsync();

            var exception = Record.Exception(
                () => new GLTFDataForPackaging($"cube{GLTFFileExtension}", glTFWithResolvedUriData)
                );

            Assert.Null(exception);
        }

        private async Task<GLTFWithResolvedUriData> GetGLTFWithResolvedUriDataAsync()
        {
            var glTFData = await GetTestData.GLTF.Cube.With.OneExternalBufferAsync();
            var bufferFileName = glTFData.ExternalBufferInformationCollection[0].Name;            
            var bufferFileData = glTFData.ExternalBufferInformationCollection[0].Data;

            var resolvedData = new Dictionary<string, byte[]>()
            {
                { bufferFileName, bufferFileData }
            };

            return new GLTFWithResolvedUriData(glTFData.GlTF, resolvedData);
        }
    }
}
