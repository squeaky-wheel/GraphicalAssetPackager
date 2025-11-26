using GraphicalAssetPackager.Auxiliary;
using GraphicalAssetPackager.Commands;
using static GraphicalAssetPackager.Constants.SupportedGLTFFileExtensionConstants;
using Moq;
using System.Net.Sockets;

namespace GraphicalAssetPackager.Tests.CommandsTests
{
    public class SelectGLTFFilesCommandTests
    {
        private int glTFFilesSelectedRaisedTimes;
        private string[] actualSelectedFilePaths;

        public SelectGLTFFilesCommandTests()
        {
            glTFFilesSelectedRaisedTimes = 0;
            actualSelectedFilePaths = null;
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenFileSelectorIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new SelectGLTFFilesCommand(null)
                );
        }

        [Fact]
        public void CanExecuteMustReturnFalseWhenParameterIsAbsent()
        {
            var sut = new SelectGLTFFilesCommand(Mock.Of<IFileSelector>());

            var result = sut.CanExecute(null);

            Assert.False(result);
        }

        [Theory]
        [InlineData(876)]
        [InlineData(754.0F)]
        [InlineData("Definitely not bool.")]
        [InlineData(typeof(decimal))]
        [InlineData(typeof(NetworkStream))]
        public void CanExecuteMustThrowArgExceptionWhenParameterIsNotABool(object parameter)
        {
            var sut = new SelectGLTFFilesCommand(Mock.Of<IFileSelector>());

            Assert.Throws<ArgumentException>(
                () => sut.CanExecute(parameter)
                );
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void CanExecuteMustReturnTheParameterWhenItIsABool(object expected)
        {
            var sut = new SelectGLTFFilesCommand(Mock.Of<IFileSelector>());

            var actual = sut.CanExecute(expected);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ExecuteMustNotSelectGLTFFilesWhenParameterIsAbsent()
        {
            var fileSelectorMock = new Mock<IFileSelector>();

            var sut = new SelectGLTFFilesCommand(fileSelectorMock.Object);

            sut.Execute(null);

            fileSelectorMock.Verify(fs => fs.SelectGLTFFiles(), Times.Never());
        }

        [Theory]
        [InlineData(876)]
        [InlineData(754.0F)]
        [InlineData("Definitely not a bool.")]
        [InlineData(typeof(decimal))]
        [InlineData(typeof(NetworkStream))]
        public void ExecuteMustThrowArgExceptionWhenParameterIsNotABool(object parameter)
        {
            var sut = new SelectGLTFFilesCommand(Mock.Of<IFileSelector>());

            Assert.Throws<ArgumentException>(
                () => sut.Execute(parameter)
                );
        }

        [Fact]
        public void ExecuteMustSelectGLTFFilesWhenParameterIsTrue()
        {
            var fileSelectorMock = new Mock<IFileSelector>();

            var sut = new SelectGLTFFilesCommand(fileSelectorMock.Object);

            sut.Execute(true);

            fileSelectorMock.Verify(fs => fs.SelectGLTFFiles(), Times.Once());
        }

        [Fact]
        public void ExecuteMustNotSelectGLTFFilesWhenParameterIsFalse()
        {
            var fileSelectorMock = new Mock<IFileSelector>();

            var sut = new SelectGLTFFilesCommand(fileSelectorMock.Object);

            sut.Execute(false);

            fileSelectorMock.Verify(fs => fs.SelectGLTFFiles(), Times.Never());
        }

        [Fact]
        public void ExecuteMustNotRaiseFilesSelectedWhenParameterIsFalse()
        {
            var fileSelectorMock = new Mock<IFileSelector>();

            var sut = new SelectGLTFFilesCommand(fileSelectorMock.Object);

            sut.GLTFFilesSelected += OnGLTFFilesSelected;

            try
            {
                sut.Execute(false);
                
                Assert.Equal(0, glTFFilesSelectedRaisedTimes);
            }
            finally
            {
                sut.GLTFFilesSelected -= OnGLTFFilesSelected;
            }
        }

        [Fact]
        public void ExecuteMustNotRaiseFilesSelectedWhenNoFilesGetSelectedAndParameterIsTrue()
        {
            var fileSelectorMock = new Mock<IFileSelector>();
            fileSelectorMock
                .Setup(fs => fs.SelectGLTFFiles())
                .Returns([]);

            var sut = new SelectGLTFFilesCommand(fileSelectorMock.Object);

            sut.GLTFFilesSelected += OnGLTFFilesSelected;

            try
            {
                sut.Execute(true);

                Assert.Equal(0, glTFFilesSelectedRaisedTimes);
            }
            finally
            {
                sut.GLTFFilesSelected -= OnGLTFFilesSelected;
            }
        }

        [Fact]
        public void ExecuteMustRaiseFilesSelectedAndPublishFilePathsWhenFilesGetSelectedAndParameterIsTrue()
        {
            string[] expectedPublishedFilePaths =
                [Path.Combine("Drive:", "directory", $"cube{GLTFFileExtension}"),
                Path.Combine("Drive:", "directory", $"cube{GLTFExternalBufferFileExtension}")];

            var fileSelectorMock = new Mock<IFileSelector>();
            fileSelectorMock
                .Setup(fs => fs.SelectGLTFFiles())
                .Returns(expectedPublishedFilePaths);

            var sut = new SelectGLTFFilesCommand(fileSelectorMock.Object);

            sut.GLTFFilesSelected += OnGLTFFilesSelected;

            try
            {
                sut.Execute(true);

                Assert.Equal(1, glTFFilesSelectedRaisedTimes);
                Assert.Equal(expectedPublishedFilePaths, actualSelectedFilePaths);
            }
            finally
            {
                sut.GLTFFilesSelected -= OnGLTFFilesSelected;
            }
        }

        [Fact]
        public void ExecuteMustNotThrowWhenFilesGetSelectedButNobodyListeninFilesSelectedEventAndParameterIsTrue()
        {
            var fileSelectorMock = new Mock<IFileSelector>();
            fileSelectorMock
                .Setup(fs => fs.SelectGLTFFiles())
                .Returns([Path.Combine("Drive:", "directory", $"cube{GLTFFileExtension}")]);

            var sut = new SelectGLTFFilesCommand(fileSelectorMock.Object);

            var exception = Record.Exception(() => sut.Execute(true));

            Assert.Null(exception);
        }

        private void OnGLTFFilesSelected(object sender, string[] e)
        {
            glTFFilesSelectedRaisedTimes++;
            actualSelectedFilePaths = e;
        }
    }
}
