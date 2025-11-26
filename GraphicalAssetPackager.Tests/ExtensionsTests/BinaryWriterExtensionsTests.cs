using GraphicalAssetPackager.Constants;
using GraphicalAssetPackager.Extensions;
using GraphicalAssetPackager.Tests.Exceptions;
using System.Text;
using static glTFLoader.Schema.Accessor;

namespace GraphicalAssetPackager.Tests.ExtensionsTests
{
    public class BinaryWriterExtensionsTests : IDisposable
    {
        private readonly MemoryStream memoryStream;
        private readonly BinaryWriter binaryWriter;
        private readonly BinaryReader binaryReader;

        public BinaryWriterExtensionsTests()
        {
            memoryStream = new MemoryStream();
            binaryWriter = new BinaryWriter(memoryStream, Encoding.Default, true);
            binaryReader = new BinaryReader(memoryStream, Encoding.Default, true);
        }

        public void Dispose()
        {
            binaryReader.Dispose();
            binaryWriter.Dispose();
            memoryStream.Dispose();
        }

        [Fact]
        public void WriteComponentTypeMustThrowArgNullWhenWriterIsAbsent()
        {
            BinaryWriter sut = null;

            Assert.Throws<ArgumentNullException>(
                () => sut.Write(ComponentTypeEnum.FLOAT, 1.0F)
                );
        }

        [Fact]
        public void WriteComponentTypeMustThrowArgExceptionWhenComponentTypeIsUndefined()
        {
            var undefinedComponentType = (ComponentTypeEnum)8;

            if (typeof(ComponentTypeEnum).IsEnumDefined(undefinedComponentType))
            {
                throw new InvalidTestSetupException(
                    $"Expected ({undefinedComponentType}) to not be" +
                    $" defined in ({nameof(ComponentTypeEnum)}). It, however, is."
                    );
            }

            var sut = binaryWriter;

            Assert.Throws<ArgumentException>(
                () => sut.Write(undefinedComponentType, 1.0F)
                );
        }

        [Theory]
        [InlineData(ComponentTypeEnum.BYTE,             float.NaN)]
        [InlineData(ComponentTypeEnum.UNSIGNED_BYTE,    float.NaN)]
        [InlineData(ComponentTypeEnum.SHORT,            float.NaN)]
        [InlineData(ComponentTypeEnum.UNSIGNED_SHORT,   float.NaN)]
        [InlineData(ComponentTypeEnum.UNSIGNED_INT,     float.NaN)]
        public void WriteComponentTypeMustThrowArgExceptionWhenComponentTypeIsIntegralValueIsNotANumber(
            ComponentTypeEnum componentType,
            float value
            )
        {
            var sut = binaryWriter;

            Assert.Throws<ArgumentException>(
                () => sut.Write(componentType, value)
                );
        }

        [Theory]
        [InlineData(-128.0F, sbyte.MinValue)]
        [InlineData(127.0F, sbyte.MaxValue)]
        [InlineData(89.0F, 89)]
        [InlineData(1.0F, 1)]
        [InlineData(22.0F, 22)]
        [InlineData(-22.0F, -22)]
        [InlineData(-63.0F, -63)]
        [InlineData(0.0F, 0)]
        public void WriteComponentTypeMustWriteValueAsSignedByteWhenRequestedAndValueWithinRange(
            float valueToWrite,
            sbyte expectedValue
            )
        {
            var sut = binaryWriter;

            sut.Write(ComponentTypeEnum.BYTE, valueToWrite);

            memoryStream.Seek(0L, SeekOrigin.Begin);
            var actualValue = binaryReader.ReadSByte();

            Assert.Equal(expectedValue, actualValue);
        }

        [Theory]
        [InlineData(-129.0F)]
        [InlineData(128.0F)]
        [InlineData(532.0F)]
        [InlineData(-1007.0F)]
        [InlineData(float.MinValue)]
        [InlineData(float.MaxValue)]
        [InlineData(float.NegativeInfinity)]
        [InlineData(float.PositiveInfinity)]
        public void WriteComponentTypeMustThrowOutOfRangeWhenTypeIsSignedByteAndValueOutsideRange(
            float valueToWrite
            )
        {
            var sut = binaryWriter;

            Assert.Throws<ArgumentOutOfRangeException>(
                () => sut.Write(ComponentTypeEnum.BYTE, valueToWrite)
                );            
        }

        [Theory]
        [InlineData(0.0F, byte.MinValue)]
        [InlineData(255.0F, byte.MaxValue)]
        [InlineData(16.0F, 16)]
        [InlineData(37.0F, 37)]
        [InlineData(144.0F, 144)]
        [InlineData(191.0F, 191)]
        [InlineData(231.0F, 231)]
        public void WriteComponentTypeMustWriteValueAsUnsignedByteWhenRequestedAndValueWithinRange(
            float valueToWrite,
            byte expectedValue
            )
        {
            var sut = binaryWriter;

            sut.Write(ComponentTypeEnum.UNSIGNED_BYTE, valueToWrite);

            memoryStream.Seek(0L, SeekOrigin.Begin);
            var actualValue = binaryReader.ReadByte();

            Assert.Equal(expectedValue, actualValue);
        }

        [Theory]
        [InlineData(-1.0F)]
        [InlineData(256.0F)]
        [InlineData(-29.0F)]
        [InlineData(532.0F)]
        [InlineData(1007.0F)]
        [InlineData(-1009.0F)]
        [InlineData(float.MinValue)]
        [InlineData(float.MaxValue)]
        [InlineData(float.NegativeInfinity)]
        [InlineData(float.PositiveInfinity)]
        public void WriteComponentTypeMustThrowOutOfRangeWhenTypeIsUnsignedByteAndValueOutsideRange(
            float valueToWrite
            )
        {
            var sut = binaryWriter;

            Assert.Throws<ArgumentOutOfRangeException>(
                () => sut.Write(ComponentTypeEnum.UNSIGNED_BYTE, valueToWrite)
                );
        }

        [Theory]
        [InlineData(-32768.0F, short.MinValue)]
        [InlineData(32767.0F, short.MaxValue)]
        [InlineData(0.0F, 0)]
        [InlineData(1.0F, 1)]
        [InlineData(-8654.0F, -8654)]
        [InlineData(19912.0F, 19912)]
        public void WriteComponentTypeMustWriteValueAsSignedShortWhenRequestedAndValueWithinRange(
            float valueToWrite,
            short expectedValue
            )
        {
            var sut = binaryWriter;

            sut.Write(ComponentTypeEnum.SHORT, valueToWrite);

            memoryStream.Seek(0L, SeekOrigin.Begin);
            var actualValue = binaryReader.ReadInt16();

            Assert.Equal(expectedValue, actualValue);
        }

        [Theory]
        [InlineData(-32769.0F)]
        [InlineData(32768.0F)]
        [InlineData(-57000.0F)]
        [InlineData(978567.0F)]
        [InlineData(float.MinValue)]
        [InlineData(float.MaxValue)]
        [InlineData(float.NegativeInfinity)]
        [InlineData(float.PositiveInfinity)]
        public void WriteComponentTypeMustThrowOutOfRangeWhenTypeIsSignedShortAndValueOutsideRange(
            float valueToWrite
            )
        {
            var sut = binaryWriter;

            Assert.Throws<ArgumentOutOfRangeException>(
                () => sut.Write(ComponentTypeEnum.SHORT, valueToWrite)
                );
        }

        [Theory]
        [InlineData(0.0F, ushort.MinValue)]
        [InlineData(65535.0F, ushort.MaxValue)]
        [InlineData(1.0F, 1)]
        [InlineData(654.0F, 654)]
        [InlineData(38994.0F, 38994)]
        [InlineData(44204.0F, 44204)]
        public void WriteComponentTypeMustWriteValueAsUnsignedShortWhenRequestedAndValueWithinRange(
            float valueToWrite,
            ushort expectedValue
            )
        {
            var sut = binaryWriter;

            sut.Write(ComponentTypeEnum.UNSIGNED_SHORT, valueToWrite);

            memoryStream.Seek(0L, SeekOrigin.Begin);
            var actualValue = binaryReader.ReadUInt16();

            Assert.Equal(expectedValue, actualValue);
        }

        [Theory]
        [InlineData(-1.0F)]
        [InlineData(65536.0F)]
        [InlineData(77000.0F)]
        [InlineData(978567.0F)]
        [InlineData(float.MinValue)]
        [InlineData(float.MaxValue)]
        [InlineData(float.NegativeInfinity)]
        [InlineData(float.PositiveInfinity)]
        public void WriteComponentTypeMustThrowOutOfRangeWhenTypeIsUnsignedShortAndValueOutsideRange(
            float valueToWrite
            )
        {
            var sut = binaryWriter;

            Assert.Throws<ArgumentOutOfRangeException>(
                () => sut.Write(ComponentTypeEnum.UNSIGNED_SHORT, valueToWrite)
                );
        }

        [Theory]
        [InlineData(0.0F, uint.MinValue)]
        [InlineData(1.0F, 1)]
        [InlineData(13804.0F, 13804)]
        [InlineData(16777210.0F, 16777210)]
        [InlineData(16777211.0F, 16777211)]
        [InlineData(16777212.0F, 16777212)]
        [InlineData(16777213.0F, 16777213)]
        [InlineData(16777214.0F, 16777214)]
        [InlineData(FloatConstants.GreatestPreciseNoncollidingIntegerInContiguousRangeFromZero, 16777215)]        
        public void WriteComponentTypeMustWriteValueAsUnsignedIntWhenRequestedAndValueWithinRange(
            float valueToWrite,
            uint expectedValue
            )
        {
            var sut = binaryWriter;
            
            sut.Write(ComponentTypeEnum.UNSIGNED_INT, valueToWrite);

            memoryStream.Seek(0L, SeekOrigin.Begin);
            var actualValue = binaryReader.ReadUInt32();

            Assert.Equal(expectedValue, actualValue);
        }

        [Theory]
        [InlineData(-1.0F)]
        [InlineData(FloatConstants.GreatestPreciseNoncollidingIntegerInContiguousRangeFromZero + 1.0F)]
        [InlineData(16777218.0F)]
        [InlineData(194384031.0F)]
        [InlineData(313384339.0F)]
        [InlineData(4294967294.0F)]
        [InlineData(6757535321.0F)]
        [InlineData(912389438401.0F)]
        [InlineData(float.MinValue)]
        [InlineData(float.MaxValue)]
        [InlineData(float.NegativeInfinity)]
        [InlineData(float.PositiveInfinity)]
        public void WriteComponentTypeMustThrowOutOfRangeWhenTypeIsUnsignedIntAndValueOutsideRange(
            float valueToWrite
            )
        {
            var sut = binaryWriter;

            Assert.Throws<ArgumentOutOfRangeException>(
                () => sut.Write(ComponentTypeEnum.UNSIGNED_INT, valueToWrite)
                );
        }

        [Theory]
        [InlineData(0.0F)]
        [InlineData(1.0F)]
        [InlineData(-1.0F)]
        [InlineData(1007.0F)]
        [InlineData(8493.0F)]
        [InlineData(-9932478.0F)]
        [InlineData(float.MinValue)]
        [InlineData(float.MaxValue)]
        public void WriteComponentTypeMustWriteValueAsFloatWhenRequested(
            float expectedValue
            )
        {
            var sut = binaryWriter;

            sut.Write(ComponentTypeEnum.FLOAT, expectedValue);

            memoryStream.Seek(0L, SeekOrigin.Begin);
            var actualValue = binaryReader.ReadSingle();

            Assert.Equal(expectedValue, actualValue);
        }

        [Theory]
        [InlineData(float.NaN)]
        [InlineData(float.NegativeInfinity)]
        [InlineData(float.PositiveInfinity)]
        public void WriteComponentTypeMustThrowArgExceptionWhenTypeIsFloatAndValueProhibitedByGLTF(
            float value
            )
        {
            var sut = binaryWriter;

            Assert.Throws<ArgumentException>(
                () => sut.Write(ComponentTypeEnum.FLOAT, value)
                );
        }
    }
}
