using GraphicalAssetPackager.Commands;
using static GraphicalAssetPackager.Constants.SupportedGLTFFileExtensionConstants;
using System.IO.Pipes;
using System.Printing;

namespace GraphicalAssetPackager.Tests.CommandsTests
{
    public class RequestRemoveGLTFFileCommandTests
    {
        private int glTFFileRemovalRequestedRaisedTimes;
        private string requestedPathToRemove;

        public RequestRemoveGLTFFileCommandTests()
        {
            glTFFileRemovalRequestedRaisedTimes = 0;
            requestedPathToRemove = null;
        }

        [Fact]
        public void CanExecuteMustReturnFalseWhenParameterIsAbsent()
        {
            var sut = new RequestRemoveGLTFFileCommand();

            var result = sut.CanExecute(null);

            Assert.False(result);
        }

        [Theory]
        [InlineData(876)]
        [InlineData(754.0F)]
        [InlineData(true)]
        [InlineData(typeof(LocalPrintServer))]
        [InlineData(typeof(bool))]
        public void CanExecuteMustThrowArgExceptionWhenParameterIsNotAString(object parameter)
        {
            var sut = new RequestRemoveGLTFFileCommand();

            Assert.Throws<ArgumentException>(
                () => sut.CanExecute(parameter)
                );
        }

        [Fact]
        public void CanExecuteMustReturnTrueWhenParameterIsAString()
        {
            var sut = new RequestRemoveGLTFFileCommand();

            var parameter = Path.Combine("Drive:", "models", $"triangle{GLTFFileExtension}");
            var result = sut.CanExecute(parameter);

            Assert.True(result);
        }

        [Fact]
        public void ExecuteMustNotRaiseRemovalRequestWhenParameterIsAbsent()
        {
            var sut = new RequestRemoveGLTFFileCommand();

            sut.GLTFFileRemovalRequested += OnGLTFFileRemovalRequested;

            try
            {
                sut.Execute(null);

                Assert.Equal(0, glTFFileRemovalRequestedRaisedTimes);
            }
            finally
            {
                sut.GLTFFileRemovalRequested -= OnGLTFFileRemovalRequested;
            }
        }

        [Theory]
        [InlineData(223)]
        [InlineData(0.0F)]
        [InlineData(false)]
        [InlineData(typeof(bool))]
        [InlineData(typeof(NamedPipeServerStream))]
        public void ExecuteMustThrowArgExceptionWhenParameterIsNotAString(object parameter)
        {
            var sut = new RequestRemoveGLTFFileCommand();

            Assert.Throws<ArgumentException>(
                () => sut.Execute(parameter)
                );
        }

        [Fact]
        public void ExecuteMustRaiseRemovalRequestWhenParameterIsAString()
        {
            var expected = Path.Combine("Drive:", "models", $"sphere{GLTFFileExtension}");

            var sut = new RequestRemoveGLTFFileCommand();

            sut.GLTFFileRemovalRequested += OnGLTFFileRemovalRequested;

            try
            {
                sut.Execute(expected);

                Assert.Equal(1, glTFFileRemovalRequestedRaisedTimes);
                Assert.Equal(expected, requestedPathToRemove);
            }
            finally
            {
                sut.GLTFFileRemovalRequested -= OnGLTFFileRemovalRequested;
            }
        }


        [Fact]
        public void ExecuteMustNotThrowWhenNobodyListeningToRaiseRemovalRequestsAndParameterIsAString()
        {
            var parameter = Path.Combine("Drive:", "models", $"sphere{GLTFFileExtension}");

            var sut = new RequestRemoveGLTFFileCommand();

            var exception = Record.Exception(() => sut.Execute(parameter));

            Assert.Null(exception);
        }

        private void OnGLTFFileRemovalRequested(object sender, string e)
        {
            glTFFileRemovalRequestedRaisedTimes++;
            requestedPathToRemove = e;
        }
    }
}
