using System.ComponentModel;
using System.Windows.Input;

namespace GraphicalAssetPackager.Commands
{
    public interface ICreateGraphicalAssetPackageFileCommand : ICommand, INotifyPropertyChanged
    {
        bool IsCreating { get; }
    }
}