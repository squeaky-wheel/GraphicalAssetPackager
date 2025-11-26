using static GraphicalAssetPackager.Constants.SupportedGLTFFileExtensionConstants;
using GraphicalAssetPackager.Resources;
using System.IO;
using System.Windows;
using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;

namespace GraphicalAssetPackager.Commands
{
    public class DropGLTFFilesCommand : IDropGLTFFilesCommand
    {
        private readonly IUserNotifier userNotifier;

        public DropGLTFFilesCommand(IUserNotifier userNotifier)
        {
            this.userNotifier = userNotifier
                ?? throw new ArgumentNullException(nameof(userNotifier));
        }

        public event EventHandler CanExecuteChanged;
        public event EventHandler<string[]> GLTFFilesDropped;

        public bool CanExecute(object parameter)
        {
            if (parameter == null)
            {
                return false;
            }

            if (parameter is not DragEventArgs)
            {
                throw new ArgumentException(
                    "The parameter is not drag-and-drop event arguments.",
                    nameof(parameter)
                    );
            }

            var dragEventArgs = (DragEventArgs)parameter;

            if (dragEventArgs.Handled)
            {
                return false;
            }

            if (dragEventArgs.Data == null)
            {
                return false;
            }

            if (!dragEventArgs.Data.GetDataPresent(DataFormats.FileDrop))
            {
                return false;
            }

            return true;
        }

        public void Execute(object parameter)
        {
            if (!CanExecute(parameter))
            {
                return;
            }

            var dragEventArgs = (DragEventArgs)parameter;
            var pathsOfDroppedFiles = (string[])dragEventArgs.Data.GetData(DataFormats.FileDrop);

            if (pathsOfDroppedFiles != null && pathsOfDroppedFiles.Any())
            {
                var pathsOfUnsupportedFiles =
                    pathsOfDroppedFiles
                    .Where(fn => !AllSupportedExtensions.Contains(Path.GetExtension(fn)));

                var countOfUnsupportedFiles = pathsOfUnsupportedFiles.Count();

                if (countOfUnsupportedFiles == 1)
                {
                    this.userNotifier.NotifyError(
                        UserVisibleMessages.DroppedUnsupportedFile +
                        Environment.NewLine +
                        pathsOfUnsupportedFiles.First()
                        );
                }
                else if (countOfUnsupportedFiles > 1)
                {
                    this.userNotifier.NotifyError(
                        UserVisibleMessages.DroppedUnsupportedFiles +
                        Environment.NewLine +
                        string.Join(Environment.NewLine, pathsOfUnsupportedFiles)
                        );
                }

                var pathsOfSupportedFiles =
                    pathsOfDroppedFiles
                    .Where(fp => AllSupportedExtensions.Contains(Path.GetExtension(fp)));

                if (pathsOfSupportedFiles.Any())
                {
                    this.GLTFFilesDropped?.Invoke(this, pathsOfSupportedFiles.ToArray());
                }

                dragEventArgs.Handled = true;
            }            
        }
    }
}
