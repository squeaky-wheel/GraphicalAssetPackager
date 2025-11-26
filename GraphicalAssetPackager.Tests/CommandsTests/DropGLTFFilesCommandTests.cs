using static GraphicalAssetPackager.Constants.SupportedGLTFFileExtensionConstants;
using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using GraphicalAssetPackager.Commands;
using GraphicalAssetPackager.Tests.Exceptions;
using Moq;
using System.Reflection;
using System.Windows;
using GraphicalAssetPackager.Resources;

namespace GraphicalAssetPackager.Tests.CommandsTests
{
    public class DropGLTFFilesCommandTests
    {
        private int glTFFilesDroppedRaisedTimes;
        private string[] actualDroppedFilePaths;

        public DropGLTFFilesCommandTests()
        {
            glTFFilesDroppedRaisedTimes = 0;
            actualDroppedFilePaths = null;
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenUserNotifierIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new DropGLTFFilesCommand(null)
                );
        }

        [Fact]
        public void CanExecuteMustReturnFalseWhenParameterIsAbsent()
        {
            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            var result = sut.CanExecute(null);

            Assert.False(result);
        }

        [Theory]
        [InlineData(9)]
        [InlineData(485.2F)]
        [InlineData("Definitely not event args.")]
        [InlineData(typeof(UIElement))]
        [InlineData(typeof(UIElement3D))]
        public void CanExecuteMustThrowArgExceptionWhenParameterIsNotDragEventArgs(object parameter)
        {
            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            Assert.Throws<ArgumentException>(
                () => sut.CanExecute(parameter)
                );
        }

        [Fact]
        public void CanExecuteMustReturnFalseWhenParameterIsHandledDragEventArgs()
        {
            var dragEventArgs = CreateDragEventArgs(Mock.Of<IDataObject>());
            dragEventArgs.Handled = true;

            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            var result = sut.CanExecute(dragEventArgs);

            Assert.False(result);
        }

        [Fact]
        public void CanExecuteMustReturnFalseWhenParameterIsDragEventArgsWithoutData()
        {
            var dragEventArgs = CreateDragEventArgs(null);

            if (dragEventArgs.Data != null)
            {
                throw new InvalidTestSetupException(
                    $"Expected {dragEventArgs.Data} to be absent."
                    );
            }

            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            var result = sut.CanExecute(dragEventArgs);

            Assert.False(result);
        }

        [Fact]
        public void CanExecuteMustReturnFalseWhenParameterIsDragEventArgsWithDataFormatNotFileDrop()
        {
            var dataMock = new Mock<IDataObject>();
            dataMock.Setup(d => d.GetDataPresent(DataFormats.FileDrop)).Returns(false);

            var dragEventArgs = CreateDragEventArgs(dataMock.Object);

            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            var result = sut.CanExecute(dragEventArgs);

            Assert.False(result);
        }

        [Fact]
        public void CanExecuteMustReturnTrueWhenParameterIsDragEventArgsWithDataFormatFileDrop()
        {
            var dataMock = new Mock<IDataObject>();
            dataMock.Setup(d => d.GetDataPresent(DataFormats.FileDrop)).Returns(true);

            var dragEventArgs = CreateDragEventArgs(dataMock.Object);

            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            var result = sut.CanExecute(dragEventArgs);

            Assert.True(result);
        }

        [Fact]
        public void ExecuteMustNotNotifyOrRaiseFilesDroppedWhenParameterAbsent()
        {
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new DropGLTFFilesCommand(userNotifierMock.Object);

            sut.GLTFFilesDropped += OnGLTFFilesDropped;

            try
            {
                sut.Execute(null);

                userNotifierMock.Verify(un => un.NotifyError(It.IsAny<string>()),Times.Never);
                Assert.Equal(0, glTFFilesDroppedRaisedTimes);
            }
            finally
            {
                sut.GLTFFilesDropped -= OnGLTFFilesDropped;
            }
        }

        [Theory]
        [InlineData(4592)]
        [InlineData(324.113F)]
        [InlineData("Definitely not event args.")]
        [InlineData(typeof(Buffer))]
        [InlineData(typeof(BufferedStream))]
        public void ExecuteMustThrowArgExceptionWhenParameterIsNotDragEventArgs(object parameter)
        {
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new DropGLTFFilesCommand(userNotifierMock.Object);

            Assert.Throws<ArgumentException>(
                () => sut.Execute(parameter)
                );
        }

        [Fact]
        public void ExecuteMustNotNotifyOrRaiseFilesDroppedWhenParameterIsHandledDragEventArgsWithSupportedFiles()
        {
            var supportedFilePath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var supportedFilePath02 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFExternalBufferFileExtension}");

            var dataObject = CreateDropDataObjectRetuningFilePaths(supportedFilePath01, supportedFilePath02);
            var dragEventArgs = CreateDragEventArgs(dataObject);
            dragEventArgs.Handled = true;

            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new DropGLTFFilesCommand(userNotifierMock.Object);

            sut.GLTFFilesDropped += OnGLTFFilesDropped;

            try
            {
                sut.Execute(dragEventArgs);

                userNotifierMock.Verify(un => un.NotifyError(It.IsAny<string>()), Times.Never);
                Assert.Equal(0, glTFFilesDroppedRaisedTimes);
            }
            finally
            {
                sut.GLTFFilesDropped -= OnGLTFFilesDropped;
            }
        }

        [Fact]
        public void ExecuteMustNotNotifyOrRaiseFilesDroppedOrSetHandledTrueWhenParameterIsDragEventArgsWithoutData()
        {
            var dragEventArgs = CreateDragEventArgs(null);

            if (dragEventArgs.Data != null)
            {
                throw new InvalidTestSetupException(
                    $"Expected {dragEventArgs.Data} to be absent."
                    );
            }

            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new DropGLTFFilesCommand(userNotifierMock.Object);

            sut.GLTFFilesDropped += OnGLTFFilesDropped;

            try
            {
                sut.Execute(dragEventArgs);

                userNotifierMock.Verify(un => un.NotifyError(It.IsAny<string>()), Times.Never);
                Assert.Equal(0, glTFFilesDroppedRaisedTimes);
                Assert.False(dragEventArgs.Handled);
            }
            finally
            {
                sut.GLTFFilesDropped -= OnGLTFFilesDropped;
            }
        }

        [Fact]
        public void ExecuteMustNotNotifyOrRaiseFilesDroppedOrSetHandledTrueWhenParameterIsDragEventArgsWithDataFormatNotFileDrop()
        {
            var dataMock = new Mock<IDataObject>();
            dataMock.Setup(d => d.GetDataPresent(DataFormats.FileDrop)).Returns(false);

            var dragEventArgs = CreateDragEventArgs(dataMock.Object);

            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new DropGLTFFilesCommand(userNotifierMock.Object);

            sut.GLTFFilesDropped += OnGLTFFilesDropped;

            try
            {
                sut.Execute(dragEventArgs);

                userNotifierMock.Verify(un => un.NotifyError(It.IsAny<string>()), Times.Never);
                Assert.Equal(0, glTFFilesDroppedRaisedTimes);
                Assert.False(dragEventArgs.Handled);
            }
            finally
            {
                sut.GLTFFilesDropped -= OnGLTFFilesDropped;
            }
        }

        [Fact]
        public void ExecuteMustNotifyAndNotRaiseFilesDroppedWhenParameterIsDragEventArgsWithUnsupportedFile()
        {
            var unsupportedFilePath =
                Path.Combine("Drive:", "directory", $"supported_file.exe");

            var dataObject = CreateDropDataObjectRetuningFilePaths(unsupportedFilePath);
            var dragEventArgs = CreateDragEventArgs(dataObject);

            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new DropGLTFFilesCommand(userNotifierMock.Object);

            sut.GLTFFilesDropped += OnGLTFFilesDropped;

            try
            {
                sut.Execute(dragEventArgs);

                userNotifierMock.Verify(
                    un => un.NotifyError(
                        It.Is<string>(
                            s => s.Contains(UserVisibleMessages.DroppedUnsupportedFile)
                            && s.Contains(unsupportedFilePath)
                            )
                        ),
                    Times.Once
                    );

                Assert.Equal(0, glTFFilesDroppedRaisedTimes);
            }
            finally
            {
                sut.GLTFFilesDropped -= OnGLTFFilesDropped;
            }
        }

        [Fact]
        public void ExecuteMustSetDragEventArgsHandledTrueWhenParameterIsDragEventArgsWithUnsupportedFile()
        {
            var unsupportedFilePath =
                Path.Combine("Drive:", "directory", $"supported_file.exe");

            var dataObject = CreateDropDataObjectRetuningFilePaths(unsupportedFilePath);
            var dragEventArgs = CreateDragEventArgs(dataObject);

            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            sut.Execute(dragEventArgs);

            Assert.True(dragEventArgs.Handled);
        }

        [Fact]
        public void ExecuteMustNotifyAndNotRaiseFilesDroppedWhenParameterIsDragEventArgsWithUnsupportedFiles()
        {
            var unsupportedFilePath01 =
                Path.Combine("Drive:", "directory", $"supported_file.exe");
            var unsupportedFilePath02 =
                Path.Combine("Drive:", "directory", $"supported_file.txt");

            var dataObject = CreateDropDataObjectRetuningFilePaths(unsupportedFilePath01, unsupportedFilePath02);
            var dragEventArgs = CreateDragEventArgs(dataObject);

            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new DropGLTFFilesCommand(userNotifierMock.Object);

            sut.GLTFFilesDropped += OnGLTFFilesDropped;

            try
            {
                sut.Execute(dragEventArgs);

                userNotifierMock.Verify(
                    un => un.NotifyError(
                        It.Is<string>(
                            s => s.Contains(UserVisibleMessages.DroppedUnsupportedFiles)
                            && s.Contains(unsupportedFilePath01)
                            && s.Contains(unsupportedFilePath02)
                            )
                        ),
                    Times.Once
                    );

                Assert.Equal(0, glTFFilesDroppedRaisedTimes);
            }
            finally
            {
                sut.GLTFFilesDropped -= OnGLTFFilesDropped;
            }
        }

        [Fact]
        public void ExecuteMustSetDragEventArgsHandledTrueWhenParameterIsDragEventArgsWithUnsupportedFiles()
        {
            var unsupportedFilePath01 =
                Path.Combine("Drive:", "directory", $"supported_file.exe");
            var unsupportedFilePath02 =
                Path.Combine("Drive:", "directory", $"supported_file.txt");

            var dataObject = CreateDropDataObjectRetuningFilePaths(unsupportedFilePath01, unsupportedFilePath02);
            var dragEventArgs = CreateDragEventArgs(dataObject);

            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            sut.Execute(dragEventArgs);

            Assert.True(dragEventArgs.Handled);
        }

        [Fact]
        public void ExecuteMustRaiseFilesDroppedWhenParameterIsDragEventArgsWithSupportedFile()
        {
            var supportedFilePath =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");

            var dataObject = CreateDropDataObjectRetuningFilePaths(supportedFilePath);
            var dragEventArgs = CreateDragEventArgs(dataObject);

            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            sut.GLTFFilesDropped += OnGLTFFilesDropped;

            try
            {
                sut.Execute(dragEventArgs);

                var expectedDroppedFilePaths = new[] { supportedFilePath };

                Assert.Equal(1, glTFFilesDroppedRaisedTimes);
                Assert.Equal(expectedDroppedFilePaths, actualDroppedFilePaths);
            }
            finally
            {
                sut.GLTFFilesDropped -= OnGLTFFilesDropped;
            }
        }

        [Fact]
        public void ExecuteMustSetDragEventArgsHandledTrueWhenParameterIsDragEventArgsWithSupportedFile()
        {
            var supportedFilePath =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");

            var dataObject = CreateDropDataObjectRetuningFilePaths(supportedFilePath);
            var dragEventArgs = CreateDragEventArgs(dataObject);
            if (dragEventArgs.Handled)
            {
                throw new InvalidTestSetupException(
                    $"Expected {dragEventArgs.Handled} to be false."
                    );
            }

            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            sut.Execute(dragEventArgs);

            Assert.True(dragEventArgs.Handled);
        }


        [Fact]
        public void ExecuteMustRaiseFilesDroppedWhenParameterIsDragEventArgsWithSupportedFiles()
        {
            var supportedFilePath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var supportedFilePath02 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFExternalBufferFileExtension}");

            var dataObject = CreateDropDataObjectRetuningFilePaths(supportedFilePath01, supportedFilePath02);
            var dragEventArgs = CreateDragEventArgs(dataObject);

            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            sut.GLTFFilesDropped += OnGLTFFilesDropped;

            try
            {
                sut.Execute(dragEventArgs);

                var expectedDroppedFilePaths = new[] {supportedFilePath01, supportedFilePath02};

                Assert.Equal(1, glTFFilesDroppedRaisedTimes);
                Assert.Equal(expectedDroppedFilePaths, actualDroppedFilePaths);
            }
            finally
            {
                sut.GLTFFilesDropped -= OnGLTFFilesDropped;
            }
        }

        [Fact]
        public void ExecuteMustSetDragEventArgsHandledTrueWhenParameterIsDragEventArgsWithSupportedFiles()
        {
            var supportedFilePath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var supportedFilePath02 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFExternalBufferFileExtension}");

            var dataObject = CreateDropDataObjectRetuningFilePaths(supportedFilePath01, supportedFilePath02);
            var dragEventArgs = CreateDragEventArgs(dataObject);
            if (dragEventArgs.Handled)
            {
                throw new InvalidTestSetupException(
                    $"Expected {dragEventArgs.Handled} to be false."
                    );
            }

            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            sut.Execute(dragEventArgs);

            Assert.True(dragEventArgs.Handled);
        }

        [Fact]
        public void ExecuteMustRaiseFilesDroppedAndNotifyWhenParameterIsDragEventArgsWithSupportedAndNotFiles()
        {
            var supportedFilePath =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var unsupportedFilePath01 =
                Path.Combine("Drive:", "directory", $"supported_file.exe");
            var unsupportedFilePath02 =
                Path.Combine("Drive:", "directory", $"supported_file.txt");

            var dataObject =
                CreateDropDataObjectRetuningFilePaths(
                    supportedFilePath, unsupportedFilePath01, unsupportedFilePath02
                    );
            var dragEventArgs = CreateDragEventArgs(dataObject);

            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new DropGLTFFilesCommand(userNotifierMock.Object);

            sut.GLTFFilesDropped += OnGLTFFilesDropped;

            try
            {
                sut.Execute(dragEventArgs);

                var expectedDroppedFilePaths = new[] { supportedFilePath };

                Assert.Equal(1, glTFFilesDroppedRaisedTimes);
                Assert.Equal(expectedDroppedFilePaths, actualDroppedFilePaths);

                userNotifierMock.Verify(
                    un => un.NotifyError(
                        It.Is<string>(
                            s => s.Contains(UserVisibleMessages.DroppedUnsupportedFiles)
                            && s.Contains(unsupportedFilePath01)
                            && s.Contains(unsupportedFilePath02)
                            )
                        ),
                    Times.Once
                    );
            }
            finally
            {
                sut.GLTFFilesDropped -= OnGLTFFilesDropped;
            }
        }

        [Fact]
        public void ExecuteMustSetDragEventArgsHandledTrueWhenParameterIsDragEventArgsWithSupportedAndNotFiles()
        {
            var supportedFilePath =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var unsupportedFilePath01 =
                Path.Combine("Drive:", "directory", $"supported_file.exe");
            var unsupportedFilePath02 =
                Path.Combine("Drive:", "directory", $"supported_file.txt");

            var dataObject =
                CreateDropDataObjectRetuningFilePaths(
                    supportedFilePath, unsupportedFilePath01, unsupportedFilePath02
                    );
            var dragEventArgs = CreateDragEventArgs(dataObject);
            if (dragEventArgs.Handled)
            {
                throw new InvalidTestSetupException(
                    $"Expected {dragEventArgs.Handled} to be false."
                    );
            }

            var sut = new DropGLTFFilesCommand(Mock.Of<IUserNotifier>());

            sut.Execute(dragEventArgs);

            Assert.True(dragEventArgs.Handled);
        }

        private void OnGLTFFilesDropped(object sender, string[] e)
        {
            glTFFilesDroppedRaisedTimes++;
            actualDroppedFilePaths = e;
        }

        private IDataObject CreateDropDataObjectRetuningFilePaths(params string[] filePaths)
        {
            var dataMock = new Mock<IDataObject>();
            dataMock.Setup(d => d.GetDataPresent(DataFormats.FileDrop)).Returns(true);
            dataMock.Setup(d => d.GetData(DataFormats.FileDrop)).Returns(filePaths);

            return dataMock.Object;
        }

        private DragEventArgs CreateDragEventArgs(IDataObject dataObject)
        {
            var dragEventArgsConstructorInformation =
                typeof(DragEventArgs)
                .GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance)
                .Single();

            var dragEventArgsConstructorArguments =
                new object[]
                {
                    dataObject,
                    DragDropKeyStates.LeftMouseButton,
                    DragDropEffects.Copy,
                    new DependencyObject(),
                    new Point()
                };

            var dragEventArgs =
                (DragEventArgs)dragEventArgsConstructorInformation
                .Invoke(dragEventArgsConstructorArguments);

            var routedEventConstructorInformation =
                typeof(RoutedEvent)
                .GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance)
                .Single();


            var routedEventConstructorArguments =
                new object[]
                {
                    "Routed Event Name",
                    RoutingStrategy.Bubble,
                    null,
                    null
                };

            dragEventArgs.RoutedEvent =
                (RoutedEvent)routedEventConstructorInformation
                .Invoke(routedEventConstructorArguments);

            return dragEventArgs;
        }
    }
}
