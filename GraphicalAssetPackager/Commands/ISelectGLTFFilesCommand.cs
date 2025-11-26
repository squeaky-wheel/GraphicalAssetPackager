
using System.Windows.Input;

namespace GraphicalAssetPackager.Commands
{
    public interface ISelectGLTFFilesCommand : ICommand
    {
        event EventHandler<string[]> GLTFFilesSelected;
    }
}