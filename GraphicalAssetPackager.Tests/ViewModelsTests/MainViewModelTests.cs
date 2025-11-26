using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using static GraphicalAssetPackager.Constants.SupportedGLTFFileExtensionConstants;
using GraphicalAssetPackager.Commands;
using GraphicalAssetPackager.ViewModels;
using Moq;
using GraphicalAssetPackager.Resources;

namespace GraphicalAssetPackager.Tests.ViewModelsTests
{
    public class MainViewModelTests
    {
        [Fact]
        public void ConstructorMustThrowArgNullWhenSelectGLTFFilesCommandIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new MainViewModel(
                    null,
                    Mock.Of<IDropGLTFFilesCommand>(),
                    Mock.Of<IRequestRemoveGLTFFileCommand>(),
                    Mock.Of<ICreateGraphicalAssetPackageFileCommand>(),
                    Mock.Of<ICancelGraphicalAssetPackageFileCreationCommand>(),
                    Mock.Of<IObservableEnumerableUserNotifications>(),
                    Mock.Of<IUserNotifier>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenDropGLTFFilesCommandIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new MainViewModel(
                    Mock.Of<ISelectGLTFFilesCommand>(),
                    null,
                    Mock.Of<IRequestRemoveGLTFFileCommand>(),
                    Mock.Of<ICreateGraphicalAssetPackageFileCommand>(),
                    Mock.Of<ICancelGraphicalAssetPackageFileCreationCommand>(),
                    Mock.Of<IObservableEnumerableUserNotifications>(),
                    Mock.Of<IUserNotifier>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenRequestRemoveGLTFFileCommandIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new MainViewModel(
                    Mock.Of<ISelectGLTFFilesCommand>(),
                    Mock.Of<IDropGLTFFilesCommand>(),
                    null,
                    Mock.Of<ICreateGraphicalAssetPackageFileCommand>(),
                    Mock.Of<ICancelGraphicalAssetPackageFileCreationCommand>(),
                    Mock.Of<IObservableEnumerableUserNotifications>(),
                    Mock.Of<IUserNotifier>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenCreateGraphicalAssetPackageFileCommandIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new MainViewModel(
                    Mock.Of<ISelectGLTFFilesCommand>(),
                    Mock.Of<IDropGLTFFilesCommand>(),
                    Mock.Of<IRequestRemoveGLTFFileCommand>(),
                    null,
                    Mock.Of<ICancelGraphicalAssetPackageFileCreationCommand>(),
                    Mock.Of<IObservableEnumerableUserNotifications>(),
                    Mock.Of<IUserNotifier>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenCancelGraphicalAssetPackageFileCreationCommandIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new MainViewModel(
                    Mock.Of<ISelectGLTFFilesCommand>(),
                    Mock.Of<IDropGLTFFilesCommand>(),
                    Mock.Of<IRequestRemoveGLTFFileCommand>(),
                    Mock.Of<ICreateGraphicalAssetPackageFileCommand>(),
                    null,
                    Mock.Of<IObservableEnumerableUserNotifications>(),
                    Mock.Of<IUserNotifier>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenObservableEnumerableUserNotificationsIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new MainViewModel(
                    Mock.Of<ISelectGLTFFilesCommand>(),
                    Mock.Of<IDropGLTFFilesCommand>(),
                    Mock.Of<IRequestRemoveGLTFFileCommand>(),
                    Mock.Of<ICreateGraphicalAssetPackageFileCommand>(),
                    Mock.Of<ICancelGraphicalAssetPackageFileCreationCommand>(),
                    null,
                    Mock.Of<IUserNotifier>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenUserNotifierIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new MainViewModel(
                    Mock.Of<ISelectGLTFFilesCommand>(),
                    Mock.Of<IDropGLTFFilesCommand>(),
                    Mock.Of<IRequestRemoveGLTFFileCommand>(),
                    Mock.Of<ICreateGraphicalAssetPackageFileCommand>(),
                    Mock.Of<ICancelGraphicalAssetPackageFileCreationCommand>(),
                    Mock.Of<IObservableEnumerableUserNotifications>(),
                    null
                    )
                );
        }

        [Fact]
        public void SelectedGLTFFilePathsMustNotBeAbsentOnInitialisation()
        {
            var sut = GetSutFullyMocked();

            Assert.NotNull(sut.SelectedGLTFFilePaths);
        }

        [Fact]
        public void GLTFFilesSelectionMustThrowArgNullWhenArgIsAbsent()
        {
            var selectGLTFFilesCommandMock = new Mock<ISelectGLTFFilesCommand>();

            var sut = GetSutFullyMocked(
                selectGLTFFilesCommand: selectGLTFFilesCommandMock.Object
                );

            Assert.Throws<ArgumentNullException>(
                () => selectGLTFFilesCommandMock.Raise(
                    afc => afc.GLTFFilesSelected += null,
                    this, null
                    )
                );
        }

        [Fact]
        public void GLTFFilesDropMustThrowArgNullWhenArgIsAbsent()
        {
            var dropGLTFFilesCommandMock = new Mock<IDropGLTFFilesCommand>();

            var sut = GetSutFullyMocked(
                dropGLTFFilesCommand: dropGLTFFilesCommandMock.Object
                );

            Assert.Throws<ArgumentNullException>(
                () => dropGLTFFilesCommandMock.Raise(
                    afc => afc.GLTFFilesDropped += null,
                    this, null
                    )
                );
        }

        [Fact]
        public void GLTFFilesSelectionArgsMustGetAddedToSelectedGLTFFilePaths()
        {
            string[] selectionBatch =
            {
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}"),
                Path.Combine("Drive:", "directory", $"supported_file{GLTFExternalBufferFileExtension}")
            };

            var selectGLTFFilesCommandMock = new Mock<ISelectGLTFFilesCommand>();

            var sut = GetSutFullyMocked(
                selectGLTFFilesCommand: selectGLTFFilesCommandMock.Object
                );

            selectGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesSelected += null,
                this, selectionBatch
                );

            Assert.Equal(selectionBatch, sut.SelectedGLTFFilePaths);
        }

        [Fact]
        public void GLTFFilesDropArgsMustGetAddedToSelectedGLTFFilePaths()
        {
            string[] dropBatch =
            {
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}"),
                Path.Combine("Drive:", "directory", $"supported_file{GLTFExternalBufferFileExtension}")
            };

            var dropGLTFFilesCommandMock = new Mock<IDropGLTFFilesCommand>();

            var sut = GetSutFullyMocked(
                dropGLTFFilesCommand: dropGLTFFilesCommandMock.Object
                );

            dropGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesDropped += null,
                this, dropBatch
                );

            Assert.Equal(dropBatch, sut.SelectedGLTFFilePaths);
        }

        [Fact]
        public void GLTFFilesSelectionMustNotifyAndNotGetArgsAddedToSelectedGLTFFilePathsWhenArgIsDuplicate()
        {
            var distinctPath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var distinctPath02 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFExternalBufferFileExtension}");
            string[] selectionBatch01 = [distinctPath01, distinctPath02];

            var duplicatePath =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            string[] selectionBatch02 = [duplicatePath];

            var selectGLTFFilesCommandMock = new Mock<ISelectGLTFFilesCommand>();
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = GetSutFullyMocked(
                selectGLTFFilesCommand: selectGLTFFilesCommandMock.Object,
                userNotifier: userNotifierMock.Object
                );

            selectGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesSelected += null,
                this, selectionBatch01
                );

            selectGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesSelected += null,
                this, selectionBatch02
                );

            Assert.Equal(selectionBatch01, sut.SelectedGLTFFilePaths);

            userNotifierMock.Verify(
                un => un.NotifyError(
                    It.Is<string>(
                        s => s.Contains(UserVisibleMessages.RequestedAdditionOfAlreadyAddedGLTFFile)
                        && s.Contains(duplicatePath)
                        )
                    )
                );
        }

        [Fact]
        public void GLTFFilesDropMustNotifyAndNotGetArgsAddedToSelectedGLTFFilePathsWhenArgIsDuplicate()
        {
            var distinctPath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var distinctPath02 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFExternalBufferFileExtension}");
            string[] dropBatch01 = [distinctPath01, distinctPath02];

            var duplicatePath =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            string[] dropBatch02 = [duplicatePath];

            var dropGLTFFilesCommandMock = new Mock<IDropGLTFFilesCommand>();
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = GetSutFullyMocked(
                dropGLTFFilesCommand: dropGLTFFilesCommandMock.Object,
                userNotifier: userNotifierMock.Object
                );

            dropGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesDropped += null,
                this, dropBatch01
                );

            dropGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesDropped += null,
                this, dropBatch02
                );

            Assert.Equal(dropBatch01, sut.SelectedGLTFFilePaths);

            userNotifierMock.Verify(
                un => un.NotifyError(
                    It.Is<string>(
                        s => s.Contains(UserVisibleMessages.RequestedAdditionOfAlreadyAddedGLTFFile)
                        && s.Contains(duplicatePath)
                        )
                    )
                );
        }

        [Fact]
        public void GLTFFilesSelectionMustNotifyAndNotGetArgsAddedToSelectedGLTFFilePathsWhenArgsAreDuplicates()
        {
            var distinctPath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var distinctPath02 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFExternalBufferFileExtension}");
            string[] selectionBatch01 = [distinctPath01, distinctPath02];

            var duplicatePath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var duplicatePath02 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFExternalBufferFileExtension}");
            string[] selectionBatch02 = [duplicatePath01, duplicatePath02];

            var selectGLTFFilesCommandMock = new Mock<ISelectGLTFFilesCommand>();
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = GetSutFullyMocked(
                selectGLTFFilesCommand: selectGLTFFilesCommandMock.Object,
                userNotifier: userNotifierMock.Object
                );

            selectGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesSelected += null,
                this, selectionBatch01
                );

            selectGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesSelected += null,
                this, selectionBatch02
                );

            Assert.Equal(selectionBatch01, sut.SelectedGLTFFilePaths);

            userNotifierMock.Verify(
                un => un.NotifyError(
                    It.Is<string>(
                        s => s.Contains(UserVisibleMessages.RequestedAdditionOfAlreadyAddedGLTFFiles)
                        && s.Contains(duplicatePath01)
                        && s.Contains(duplicatePath02)
                        )
                    )
                );
        }

        [Fact]
        public void GLTFFilesDropMustNotifyAndNotGetArgsAddedToSelectedGLTFFilePathsWhenArgsAreDuplicates()
        {
            var distinctPath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var distinctPath02 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFExternalBufferFileExtension}");
            string[] dropBatch01 = [distinctPath01, distinctPath02];

            var duplicatePath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var duplicatePath02 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFExternalBufferFileExtension}");
            string[] dropBatch02 = [duplicatePath01, duplicatePath02];

            var dropGLTFFilesCommandMock = new Mock<IDropGLTFFilesCommand>();
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = GetSutFullyMocked(
                dropGLTFFilesCommand: dropGLTFFilesCommandMock.Object,
                userNotifier: userNotifierMock.Object
                );

            dropGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesDropped += null,
                this, dropBatch01
                );

            dropGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesDropped += null,
                this, dropBatch02
                );

            Assert.Equal(dropBatch01, sut.SelectedGLTFFilePaths);

            userNotifierMock.Verify(
                un => un.NotifyError(
                    It.Is<string>(
                        s => s.Contains(UserVisibleMessages.RequestedAdditionOfAlreadyAddedGLTFFiles)
                        && s.Contains(duplicatePath01)
                        && s.Contains(duplicatePath02)
                        )
                    )
                );
        }

        [Fact]
        public void GLTFFilesSelectionMustNotifyAndRejectDuplicateButGetDistinctArgAddedToSelectedGLTFFilePaths()
        {
            var distinctPath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var distinctPath02 =
                Path.Combine("Drive:", "directory", $"supported_file_01{GLTFExternalBufferFileExtension}");
            string[] selectionBatch01 = [distinctPath01, distinctPath02];

            var distinctPath03 =
                Path.Combine("Drive:", "directory", $"supported_file_02{GLTFExternalBufferFileExtension}");
            var duplicatePath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            string[] selectionBatch02 = [distinctPath03, duplicatePath01];
            string[] expectedSelectedPaths = [distinctPath01, distinctPath02, distinctPath03];

            var selectGLTFFilesCommandMock = new Mock<ISelectGLTFFilesCommand>();
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = GetSutFullyMocked(
                selectGLTFFilesCommand: selectGLTFFilesCommandMock.Object,
                userNotifier: userNotifierMock.Object
                );

            selectGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesSelected += null,
                this, selectionBatch01
                );

            selectGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesSelected += null,
                this, selectionBatch02
                );

            Assert.Equal(expectedSelectedPaths, sut.SelectedGLTFFilePaths);

            userNotifierMock.Verify(
                un => un.NotifyError(
                    It.Is<string>(
                        s => s.Contains(UserVisibleMessages.RequestedAdditionOfAlreadyAddedGLTFFile)
                        && s.Contains(duplicatePath01)
                        )
                    )
                );
        }

        [Fact]
        public void GLTFFilesDropMustNotifyAndRejectDuplicateButGetDistinctArgAddedToSelectedGLTFFilePaths()
        {
            var distinctPath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var distinctPath02 =
                Path.Combine("Drive:", "directory", $"supported_file_01{GLTFExternalBufferFileExtension}");
            string[] dropBatch01 = [distinctPath01, distinctPath02];

            var distinctPath03 =
                Path.Combine("Drive:", "directory", $"supported_file_02{GLTFExternalBufferFileExtension}");
            var duplicatePath01 =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            string[] dropBatch02 = [distinctPath03, duplicatePath01];
            string[] expectedSelectedPaths = [distinctPath01, distinctPath02, distinctPath03];

            var dropGLTFFilesCommandMock = new Mock<IDropGLTFFilesCommand>();
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = GetSutFullyMocked(
                dropGLTFFilesCommand: dropGLTFFilesCommandMock.Object,
                userNotifier: userNotifierMock.Object
                );

            dropGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesDropped += null,
                this, dropBatch01
                );

            dropGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesDropped += null,
                this, dropBatch02
                );

            Assert.Equal(expectedSelectedPaths, sut.SelectedGLTFFilePaths);

            userNotifierMock.Verify(
                un => un.NotifyError(
                    It.Is<string>(
                        s => s.Contains(UserVisibleMessages.RequestedAdditionOfAlreadyAddedGLTFFile)
                        && s.Contains(duplicatePath01)
                        )
                    )
                );
        }

        [Fact]
        public void GLTFFileRemovalRequestedMustThrowArgNullWhenArgIsAbsent()
        {
            var requestRemoveGLTFFileCommandMock = new Mock<IRequestRemoveGLTFFileCommand>();

            var sut = GetSutFullyMocked(
                requestRemoveGLTFFileCommand: requestRemoveGLTFFileCommandMock.Object
                );

            Assert.Throws<ArgumentNullException>(
                () => requestRemoveGLTFFileCommandMock.Raise(
                    rrf => rrf.GLTFFileRemovalRequested += null,
                    this, null
                    )
                );
        }

        [Fact]
        public void GLTFFileRemovalRequestedMustThrowArgExceptionWhenArgIsNotOnSelectedList()
        {
            var pathToRequestRemovalOf =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");

            var requestRemoveGLTFFileCommandMock = new Mock<IRequestRemoveGLTFFileCommand>();

            var sut = GetSutFullyMocked(
                requestRemoveGLTFFileCommand: requestRemoveGLTFFileCommandMock.Object
                );

            Assert.Throws<ArgumentException>(
                () => requestRemoveGLTFFileCommandMock.Raise(
                    rrf => rrf.GLTFFileRemovalRequested += null,
                    this, pathToRequestRemovalOf
                    )
                );
        }

        [Fact]
        public void GLTFFileRemovalRequestedMustRemoveArgFromSelectedList()
        {
            var pathToAdd =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFFileExtension}");
            var pathToAddThenRemove =
                Path.Combine("Drive:", "directory", $"supported_file{GLTFExternalBufferFileExtension}");
            string[] pathsToAdd = [pathToAdd, pathToAddThenRemove];
            string[] expectedPathsAfterRemoval = [pathToAdd];

            var selectGLTFFilesCommandMock = new Mock<ISelectGLTFFilesCommand>();
            var requestRemoveGLTFFileCommandMock = new Mock<IRequestRemoveGLTFFileCommand>();

            var sut = GetSutFullyMocked(
                selectGLTFFilesCommand: selectGLTFFilesCommandMock.Object,
                requestRemoveGLTFFileCommand: requestRemoveGLTFFileCommandMock.Object
                );

            selectGLTFFilesCommandMock.Raise(
                afc => afc.GLTFFilesSelected += null,
                this, pathsToAdd
                );

            requestRemoveGLTFFileCommandMock.Raise(
                rrf => rrf.GLTFFileRemovalRequested += null,
                this, pathToAddThenRemove
                );

            Assert.Equal(expectedPathsAfterRemoval, sut.SelectedGLTFFilePaths);
        }

        private static MainViewModel GetSutFullyMocked(
            ISelectGLTFFilesCommand selectGLTFFilesCommand = null,
            IDropGLTFFilesCommand dropGLTFFilesCommand = null,
            IRequestRemoveGLTFFileCommand requestRemoveGLTFFileCommand = null,
            ICreateGraphicalAssetPackageFileCommand createGraphicalAssetPackageFileCommand = null,
            ICancelGraphicalAssetPackageFileCreationCommand cancelGraphicalAssetPackageFileCreationCommand = null,
            IObservableEnumerableUserNotifications userNotifications = null,
            IUserNotifier userNotifier = null
            )
        {
            return new MainViewModel(
                selectGLTFFilesCommand ?? Mock.Of<ISelectGLTFFilesCommand>(),
                dropGLTFFilesCommand ?? Mock.Of<IDropGLTFFilesCommand>(),
                requestRemoveGLTFFileCommand ?? Mock.Of<IRequestRemoveGLTFFileCommand>(),
                createGraphicalAssetPackageFileCommand ?? Mock.Of<ICreateGraphicalAssetPackageFileCommand>(),
                cancelGraphicalAssetPackageFileCreationCommand ?? Mock.Of<ICancelGraphicalAssetPackageFileCreationCommand>(),
                userNotifications ?? Mock.Of<IObservableEnumerableUserNotifications>(),
                userNotifier ?? Mock.Of<IUserNotifier>()
                );
        }
    }
}
