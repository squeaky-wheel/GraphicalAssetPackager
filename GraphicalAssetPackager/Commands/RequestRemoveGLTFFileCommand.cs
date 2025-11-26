namespace GraphicalAssetPackager.Commands
{
    public class RequestRemoveGLTFFileCommand : IRequestRemoveGLTFFileCommand
    {
        public event EventHandler CanExecuteChanged;
        public event EventHandler<string> GLTFFileRemovalRequested;

        public bool CanExecute(object parameter)
        {
            if (parameter == null)
            {
                return false;
            }

            if (parameter is not string)
            {
                throw new ArgumentException(
                    "The parameter is not a string.",
                    nameof(parameter)
                    );
            }

            return true;
        }

        public void Execute(object parameter)
        {
            if (!CanExecute(parameter))
            {
                return;
            }

            this.GLTFFileRemovalRequested?.Invoke(this, (string)parameter);
        }
    }
}
