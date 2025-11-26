using static GraphicalAssetPackager.Auxiliary.GLTFAccessorComponentByteSizeResolver;
using GraphicalAssetPackager.Tests.Exceptions;
using static glTFLoader.Schema.Accessor;


namespace GraphicalAssetPackager.Tests.AuxiliaryTests
{
    public class GLTFAccessorComponentByteSizeResolverTests
    {
        [Theory]
        [InlineData(ComponentTypeEnum.BYTE,             1)]
        [InlineData(ComponentTypeEnum.UNSIGNED_BYTE,    1)]
        [InlineData(ComponentTypeEnum.SHORT,            2)]
        [InlineData(ComponentTypeEnum.UNSIGNED_SHORT,   2)]
        [InlineData(ComponentTypeEnum.UNSIGNED_INT,     4)]
        [InlineData(ComponentTypeEnum.FLOAT,            4)]
        public void SizeOfComponentTypeMustReturnSizeOfGLTFComponentsInBytesAsDeclaredInGLTFSpecification(
            ComponentTypeEnum componentType, int expectedSize
            )
        {
            var actualSize = SizeOfComponentType(componentType);

            Assert.Equal(expectedSize, actualSize);
        }

        [Fact]
        public void SizeOfComponentTypeMustThrowArgExceptionWhenResolvingTheSizeOfUndefinedComponentType()
        {
            var undefinedComponentType = (ComponentTypeEnum)8;

            if (typeof(ComponentTypeEnum).IsEnumDefined(undefinedComponentType))
            {
                throw new InvalidTestSetupException(
                    $"Expected ({undefinedComponentType}) to not be" +
                    $" defined in ({nameof(ComponentTypeEnum)}). It, however, is."
                    );
            }

            Assert.Throws<ArgumentException>(
                () => SizeOfComponentType(undefinedComponentType)                
                );
        }

        [Fact]
        public void SizeOfComponentTypeMustNotThrowWhenResolvingTheSizeOfAllDefinedComponentTypes()
        {
            var allDefinedComponentTypes =
                    ((ComponentTypeEnum[])typeof(ComponentTypeEnum).GetEnumValues())
                    .ToList();

            var exception =
                Record.Exception(
                    () => allDefinedComponentTypes.ForEach(
                        type => SizeOfComponentType(type)
                        )
                    );

            Assert.Null(exception);
        }
    }
}
