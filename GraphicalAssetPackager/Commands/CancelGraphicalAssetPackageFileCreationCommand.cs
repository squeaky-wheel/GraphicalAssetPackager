using GraphicalAssetPackager.Auxiliary;
using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using GraphicalAssetPackager.Resources;
using System.ComponentModel;

namespace GraphicalAssetPackager.Commands
{
    public class CancelGraphicalAssetPackageFileCreationCommand : ICancelGraphicalAssetPackageFileCreationCommand
    {
        private readonly ICreateGraphicalAssetPackageFileCommandCanceller canceller;
        private readonly IUserNotifier userNotifier;
        private bool isCancelling;

        public CancelGraphicalAssetPackageFileCreationCommand(
            ICreateGraphicalAssetPackageFileCommandCanceller canceller,
            IUserNotifier userNotifier
            )
        {
            this.canceller =
                canceller ?? throw new ArgumentNullException(nameof(canceller));
            this.userNotifier = userNotifier
                ?? throw new ArgumentNullException(nameof(userNotifier));
        }

        public event EventHandler CanExecuteChanged;
        public event PropertyChangedEventHandler PropertyChanged;

        public bool IsCancelling
        {
            get
            {
                return this.isCancelling;
            }
            private set
            {
                this.isCancelling = value;
                PropertyChanged?.Invoke(
                    this, new PropertyChangedEventArgs(nameof(IsCancelling))
                    );
            }
        }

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

            if (IsCancelling)
            {
                return false;
            }

            return (bool)parameter;
        }

        public async void Execute(object parameter)
        {
            if (!CanExecute(parameter))
            {
                return;
            }

            IsCancelling = true;

            this.userNotifier.NotifyInformation(
                UserVisibleMessages.RequestingGraphicalAssetPackageFileCreationCancellation
                );

            await this.canceller.CancelAsync();

            IsCancelling = false;
        }
    }
}
