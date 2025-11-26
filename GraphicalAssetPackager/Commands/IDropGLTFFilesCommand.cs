
using System.Windows.Input;

namespace GraphicalAssetPackager.Commands
{
    public interface IDropGLTFFilesCommand : ICommand
    {
        event EventHandler<string[]> GLTFFilesDropped;
    }
}