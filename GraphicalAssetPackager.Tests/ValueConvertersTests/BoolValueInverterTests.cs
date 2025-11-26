using GraphicalAssetPackager.ValueConverters;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;

namespace GraphicalAssetPackager.Tests.ValueConvertersTests
{
    public class BoolValueInverterTests
    {
        [Fact]
        public void ConvertMustThrowArgNullWhenValueIsAbsent()
        {
            var sut = new BoolValueInverter();

            Assert.Throws<ArgumentNullException>(
                () => sut.Convert(null, null, null, null)
                );
        }

        [Theory]
        [InlineData(4935)]
        [InlineData(33.0F)]
        [InlineData(typeof(SocketClient))]
        [InlineData(typeof(SocketServer))]
        [InlineData("Definitely not bool.")]
        public void ConvertMustThrowArgExceptionWhenValueIsNotBool(object value)
        {
            var sut = new BoolValueInverter();

            Assert.Throws<ArgumentException>(
                () => sut.Convert(value, null, null, null)
                );
        }

        [Theory]
        [InlineData(true, false)]
        [InlineData(false, true)]
        public void ConvertMustReturnInvertedBoolValue(bool toInvert, bool expected)
        {
            var sut = new BoolValueInverter();

            var actual = sut.Convert(toInvert, null, null, null);

            Assert.Equal(expected, actual);
        }
    }
}
