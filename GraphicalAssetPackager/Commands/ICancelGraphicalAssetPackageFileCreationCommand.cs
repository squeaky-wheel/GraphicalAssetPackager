
using System.ComponentModel;
using System.Windows.Input;

namespace GraphicalAssetPackager.Commands
{
    public interface ICancelGraphicalAssetPackageFileCreationCommand : ICommand, INotifyPropertyChanged
    {
        bool IsCancelling { get; }
    }
}