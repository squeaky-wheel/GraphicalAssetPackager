using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using GraphicalAssetPackager.Commands;
using GraphicalAssetPackager.Resources;
using System.Collections.ObjectModel;

namespace GraphicalAssetPackager.ViewModels
{
    public class MainViewModel : IDisposable
    {
        private readonly IUserNotifier userNotifier;

        public MainViewModel(
            ISelectGLTFFilesCommand selectGLTFFilesCommand,
            IDropGLTFFilesCommand dropGLTFFilesCommand,
            IRequestRemoveGLTFFileCommand requestRemoveGLTFFileCommand,
            ICreateGraphicalAssetPackageFileCommand createGraphicalAssetPackageFileCommand,
            ICancelGraphicalAssetPackageFileCreationCommand cancelGraphicalAssetPackageFileCreationCommand,
            IObservableEnumerableUserNotifications userNotifications,
            IUserNotifier userNotifier
            )
        {
            SelectGLTFFilesCommand = selectGLTFFilesCommand
                ?? throw new ArgumentNullException(nameof(selectGLTFFilesCommand));
            DropGLTFFilesCommand = dropGLTFFilesCommand
                ?? throw new ArgumentNullException(nameof(dropGLTFFilesCommand));
            RequestRemoveGLTFFileCommand = requestRemoveGLTFFileCommand
                ?? throw new ArgumentNullException(nameof(requestRemoveGLTFFileCommand));
            CreateGraphicalAssetPackageFileCommand = createGraphicalAssetPackageFileCommand
                ?? throw new ArgumentNullException(nameof(createGraphicalAssetPackageFileCommand));
            CancelGraphicalAssetPackageFileCreationCommand = cancelGraphicalAssetPackageFileCreationCommand
                ?? throw new ArgumentNullException(nameof(cancelGraphicalAssetPackageFileCreationCommand));
            UserNotifications = userNotifications
                ?? throw new ArgumentNullException(nameof(userNotifications));
            this.userNotifier = userNotifier
                ?? throw new ArgumentNullException(nameof(userNotifier));

            SelectGLTFFilesCommand.GLTFFilesSelected +=
                OnGLTFFilesAdditionRequested;
            DropGLTFFilesCommand.GLTFFilesDropped +=
                OnGLTFFilesAdditionRequested;
            RequestRemoveGLTFFileCommand.GLTFFileRemovalRequested +=
                OnGLTFFileRemovalRequested;
        }

        public ISelectGLTFFilesCommand SelectGLTFFilesCommand { get; }
        public IDropGLTFFilesCommand DropGLTFFilesCommand { get; }
        public IRequestRemoveGLTFFileCommand RequestRemoveGLTFFileCommand { get; }
        public ICreateGraphicalAssetPackageFileCommand CreateGraphicalAssetPackageFileCommand { get; }
        public ICancelGraphicalAssetPackageFileCreationCommand CancelGraphicalAssetPackageFileCreationCommand { get; }
        public IObservableEnumerableUserNotifications UserNotifications { get; }
        public ObservableCollection<string> SelectedGLTFFilePaths { get; } = [];

        private void OnGLTFFilesAdditionRequested(object sender, string[] selectedFilePaths)
        {
            if (selectedFilePaths == null)
            {
                throw new ArgumentNullException(nameof(selectedFilePaths));
            }

            var selectedFilePathsAlreadyOnTheList = new List<string>(selectedFilePaths.Length);

            foreach (var glTFFilePath in selectedFilePaths)
            {
                /* Not expecting more than 5-8 files.   */
                /* No need for a hashset.               */
                /* List is faster in this case.         */
                if (SelectedGLTFFilePaths.Contains(glTFFilePath))
                {
                    selectedFilePathsAlreadyOnTheList.Add(glTFFilePath);
                    continue;
                }

                SelectedGLTFFilePaths.Add(glTFFilePath);
            }

            if (selectedFilePathsAlreadyOnTheList.Count == 1)
            {
                this.userNotifier.NotifyError(
                    UserVisibleMessages.RequestedAdditionOfAlreadyAddedGLTFFile +
                    Environment.NewLine +
                    selectedFilePathsAlreadyOnTheList.First()
                    );

            }
            else if (selectedFilePathsAlreadyOnTheList.Count > 1)
            {
                this.userNotifier.NotifyError(
                    UserVisibleMessages.RequestedAdditionOfAlreadyAddedGLTFFiles +
                    Environment.NewLine +
                    string.Join(Environment.NewLine, selectedFilePathsAlreadyOnTheList)
                    );
            }
        }

        private void OnGLTFFileRemovalRequested(object sender, string filePathToRemove)
        {
            if (filePathToRemove == null)
            {
                throw new ArgumentNullException(nameof(filePathToRemove));
            }

            if (!SelectedGLTFFilePaths.Remove(filePathToRemove))
            {
                throw new ArgumentException(
                    "Requested to remove a glTF file not on the selected file list.",
                    nameof(filePathToRemove)
                    );
            }
        }

        public void Dispose()
        {
            SelectGLTFFilesCommand.GLTFFilesSelected -=
                OnGLTFFilesAdditionRequested;
            DropGLTFFilesCommand.GLTFFilesDropped -=
                OnGLTFFilesAdditionRequested;
            RequestRemoveGLTFFileCommand.GLTFFileRemovalRequested -=
                OnGLTFFileRemovalRequested;
        }
    }
}
