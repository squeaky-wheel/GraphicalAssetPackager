using GraphicalAssetPackager.Constants;

namespace GraphicalAssetPackager.Tests.ConstantsTests
{
    public class SupportedGLTFFileExtensionConstantsTests
    {
        [Theory]
        [InlineData(SupportedGLTFFileExtensionConstants.GLTFFileExtension)]
        [InlineData(SupportedGLTFFileExtensionConstants.GLTFExternalBufferFileExtension)]
        public void AllSupportedExtensionsMustContainSupportedGLTFExtensions(string extension)
        {
            var doesContain = SupportedGLTFFileExtensionConstants
                .AllSupportedExtensions
                .Contains(extension);

            Assert.True(doesContain);
        }

        [Fact]
        public void AllSupportedExtensionsMustNotContainUnsupportedGLTFExtension()
        {
            const string UnsupportedGLTFExtension = ".glb";

            var doesContain = SupportedGLTFFileExtensionConstants
                .AllSupportedExtensions
                .Contains(UnsupportedGLTFExtension);

            Assert.False(doesContain);
        }

        [Theory]
        [InlineData(".txt")]
        [InlineData(".jpeg")]
        [InlineData(".bmp")]
        [InlineData(".png")]
        public void AllSupportedExtensionsMustNotContainNonGLTFExtensions(string extension)
        {
            var doesContain = SupportedGLTFFileExtensionConstants
                .AllSupportedExtensions
                .Contains(extension);

            Assert.False(doesContain);
        }
    }
}
