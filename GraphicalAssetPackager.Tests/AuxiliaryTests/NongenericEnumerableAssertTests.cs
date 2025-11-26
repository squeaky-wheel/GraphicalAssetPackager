using GraphicalAssetPackager.Tests.Auxiliary;

namespace GraphicalAssetPackager.Tests.AuxiliaryTests
{
    public class NongenericEnumerableAssertTests
    {
        [Fact]
        public void EqualMustNotThrowWhenCollectionsHaveEquivalentElementsThroughout()
        {
            var collection1 = new byte[1, 2, 3, 4];
            var collection2 = new byte[1, 2, 3, 4];

            var exception = Record.Exception(
                () => NongenericEnumerableAssert.Equal(collection1, collection2)
                );

            Assert.Null(exception);
        }

        [Fact]
        public void EqualMustThrowWhenCollectionsHaveEquivalentElementCountButDifferentValues()
        {
            var collection1 = new byte[] { 1, 2, 3, 4 };
            var collection2 = new byte[] { 98, 43, 12, 11 };

            var exception = Assert.Throws<Exception>(
                () => NongenericEnumerableAssert.Equal(collection1, collection2)
                );

            Assert.Contains("[0]", exception.Message);
            Assert.Contains("[1]", exception.Message);
            Assert.Contains("[2]", exception.Message);
            Assert.Contains("[3]", exception.Message);
        }

        [Fact]
        public void EqualMustThrowWhenCollectionsHaveEquivalentElementCountButPartiallyDifferentValues()
        {
            var collection1 = new byte[] { 1, 2, 3, 4 };
            var collection2 = new byte[] { 1, 43, 3, 11 };

            var exception = Assert.Throws<Exception>(
                () => NongenericEnumerableAssert.Equal(collection1, collection2)
                );

            Assert.DoesNotContain("[0]", exception.Message);
            Assert.Contains("[1]", exception.Message);
            Assert.DoesNotContain("[2]", exception.Message);
            Assert.Contains("[3]", exception.Message);
        }

        [Fact]
        public void EqualMustThrowWhenCollectionsHaveDifferentElementCountButPositionallyValuesMatch()
        {
            var collection1 = new byte[] { 1, 2, 3, 4, 5 };
            var collection2 = new byte[] { 1, 2, 3, 4 };

            var exception = Assert.Throws<Exception>(
                () => NongenericEnumerableAssert.Equal(collection1, collection2)
                );

            Assert.DoesNotContain("[0]", exception.Message);
            Assert.DoesNotContain("[1]", exception.Message);
            Assert.DoesNotContain("[2]", exception.Message);
            Assert.DoesNotContain("[3]", exception.Message);
            Assert.Contains("[4]", exception.Message);
        }
    }
}
