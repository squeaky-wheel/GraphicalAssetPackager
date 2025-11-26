using GraphicalAssetPackager.Auxiliary;

namespace GraphicalAssetPackager.Commands
{
    public class SelectGLTFFilesCommand : ISelectGLTFFilesCommand
    {
        private readonly IFileSelector fileSelector;

        public SelectGLTFFilesCommand(IFileSelector fileSelector)
        {
            this.fileSelector = fileSelector
                ?? throw new ArgumentNullException(nameof(fileSelector));
        }

        public event EventHandler CanExecuteChanged;
        public event EventHandler<string[]> GLTFFilesSelected;

        public bool CanExecute(object parameter)
        {
            if (parameter == null)
            {
                return false;
            }

            if (parameter is not bool)
            {
                throw new ArgumentException(
                    "The parameter is not a bool.",
                    nameof(parameter)
                    );
            }

            return (bool)parameter;
        }

        public void Execute(object parameter)
        {
            if (!CanExecute(parameter))
            {
                return;
            }

            var selectedFiles = this.fileSelector.SelectGLTFFiles();

            if (selectedFiles != null && selectedFiles.Any())
            {
                this.GLTFFilesSelected?.Invoke(this, selectedFiles);
            }
        }
    }
}
