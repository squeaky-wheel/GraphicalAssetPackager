
using System.Windows.Input;

namespace GraphicalAssetPackager.Commands
{
    public interface IRequestRemoveGLTFFileCommand : ICommand
    {
        event EventHandler<string> GLTFFileRemovalRequested;
    }
}