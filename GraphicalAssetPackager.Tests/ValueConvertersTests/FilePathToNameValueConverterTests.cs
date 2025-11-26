using static GraphicalAssetPackager.Constants.SupportedGLTFFileExtensionConstants;
using GraphicalAssetPackager.ValueConverters;

namespace GraphicalAssetPackager.Tests.ValueConvertersTests
{
    public class FilePathToNameValueConverterTests
    {
        [Fact]
        public void ConvertMustThrowArgNullWhenValueIsAbsent()
        {
            var sut = new FilePathToNameValueConverter();

            Assert.Throws<ArgumentNullException>(
                () => sut.Convert(null, null, null, null)
                );
        }

        [Theory]
        [InlineData(1007)]
        [InlineData(754.0F)]
        [InlineData(true)]
        [InlineData(typeof(string))]
        [InlineData(typeof(File))]
        public void ConvertMustThrowArgExceptionWhenValueIsNotString(object value)
        {
            var sut = new FilePathToNameValueConverter();

            Assert.Throws<ArgumentException>(
                () => sut.Convert(value, null, null, null)
                );
        }

        [Theory]
        [InlineData("text_file.txt")]
        [InlineData("executable_file.exe")]
        [InlineData($"cube{GLTFFileExtension}")]
        [InlineData($"cube{GLTFExternalBufferFileExtension}")]
        [InlineData("file_name.extension")]
        public void ConvertMustReturnFileNameWhenValueIsFilePath(string fileName)
        {
            var sut = new FilePathToNameValueConverter();

            var filePath = Path.Combine("Drive:", "directory", fileName);

            var expected = fileName;

            var actual = sut.Convert(filePath, null, null, null);

            Assert.Equal(expected, actual);
        }
    }
}
