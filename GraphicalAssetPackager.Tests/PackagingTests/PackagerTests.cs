using GraphicalAssetPackager.Auxiliary;
using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using GraphicalAssetPackager.Models;
using GraphicalAssetPackager.Packaging;
using GraphicalAssetPackager.Resources;
using Moq;
using static GraphicalAssetPackager.Tests.Auxiliary.GetTestData;

namespace GraphicalAssetPackager.Tests.PackagingTests
{
    public class PackagerTests
    {
        [Fact]
        public void ConstructorMustThrowArgNullWhenEndiannessInspectorIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new Packager(null, Mock.Of<IUserNotifier>())
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenUserNotifierIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new Packager(Mock.Of<IEndiannessInspector>(), null)
                );
        }

        [Fact]
        public void PackageGraphicalAssetMustThrowArgNullWhenGLTFWithUriDataIsAbsent()
        {
            var sut = new Packager(Mock.Of<IEndiannessInspector>(), Mock.Of<IUserNotifier>());

            Assert.Throws<ArgumentNullException>(
                () => sut.PackageGraphicalAsset(null)
                );
        }

        [Fact]
        public async Task PackageGraphicalAssetMustNotifyAndThrowPlatformNotSupportedWhenEndiannessIsNotLittle()
        {
            var endiannessInspectorMock = new Mock<IEndiannessInspector>();
            endiannessInspectorMock
                .Setup(ei => ei.IsLittleEndian())
                .Returns(false);

            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new Packager(endiannessInspectorMock.Object, userNotifierMock.Object);

            var glTFWithResolvedUriData =
                await GLTF.Cube.With.OneExternalBufferAsync().ToGLTFWithResolvedUriDataAsync();

            Assert.Throws<PlatformNotSupportedException>(
                () => sut.PackageGraphicalAsset(glTFWithResolvedUriData)
                );

            userNotifierMock
                .Verify(n => n.NotifyError(
                    UserVisibleMessages.PackagingOnNonLittleEndianPlatformUnsupported
                    ), Times.Once);
        }

        [Fact]
        public async Task PackageGraphicalAssetMustNotNotifyOrThrowPlatformNotSupportedWhenEndiannessIsLittle()
        {
            var endiannessInspectorMock = new Mock<IEndiannessInspector>();
            endiannessInspectorMock
                .Setup(ei => ei.IsLittleEndian())
                .Returns(true);

            var userNotifierMock = new Mock<IUserNotifier>();

            var glTFWithResolvedUriData =
                await GLTF.Cube.With.OneExternalBufferAsync().ToGLTFWithResolvedUriDataAsync();

            var sut = new Packager(endiannessInspectorMock.Object, userNotifierMock.Object);

            var exception = Record.Exception(
                () => sut.PackageGraphicalAsset(glTFWithResolvedUriData)
                );

            Assert.Null(exception as PlatformNotSupportedException);

            userNotifierMock
                .Verify(n => n.NotifyError(
                    UserVisibleMessages.PackagingOnNonLittleEndianPlatformUnsupported
                    ), Times.Never);
        }

        [Theory]
        [MemberData(nameof(GLTFsWithResolvedUriData))]
        public async Task PackageGraphicalAssetMustReturnAPackageWhenAskedToPackageGLTFWithResolvedUriData(
            Task<GLTFWithResolvedUriData> gLTFWithResolvedUriDataTask
            )
        {
            var endiannessInspectorMock = new Mock<IEndiannessInspector>();
            endiannessInspectorMock
                .Setup(ei => ei.IsLittleEndian())
                .Returns(true);

            var userNotifierMock = new Mock<IUserNotifier>();

            var glTFWithResolvedUriData = await gLTFWithResolvedUriDataTask;

            var sut = new Packager(endiannessInspectorMock.Object, userNotifierMock.Object);

            var package = sut.PackageGraphicalAsset(glTFWithResolvedUriData);

            Assert.NotNull(package);
        }

        public static IEnumerable<object[]> GLTFsWithResolvedUriData()
        {
            yield return new object[] { GLTF.Cube.With.OneExternalBufferAsync().ToGLTFWithResolvedUriDataAsync() };
            yield return new object[] { GLTF.Cube.With.DuplicateExternalBufferAsync().ToGLTFWithResolvedUriDataAsync() };
            yield return new object[] { GLTF.Triangle.With.OneExternalBufferAsync().ToGLTFWithResolvedUriDataAsync() };
        }
    }
}
