using GraphicalAssetPackager.Auxiliary;
using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using GraphicalAssetPackager.Packaging;
using GraphicalAssetPackager.Resources;
using System.ComponentModel;

namespace GraphicalAssetPackager.Commands
{
    public class CreateGraphicalAssetPackageFileCommand : ICreateGraphicalAssetPackageFileCommand
    {
        private readonly ICreateGraphicalAssetPackageFileCommandCanceller commandCanceller;
        private readonly IGLTFResolvingDataLoader glTFResolvingDataLoader;
        private readonly IPackageFileCreator packageFileCreator;
        private readonly IUserNotifier userNotifier;
        private readonly ILogger logger;
        private bool isCreating;

        public CreateGraphicalAssetPackageFileCommand(
            ICreateGraphicalAssetPackageFileCommandCanceller commandCanceller,
            IGLTFResolvingDataLoader glTFResolvingDataLoader,
            IPackageFileCreator packageFileCreator,
            IUserNotifier userNotifier,
            ILogger logger
            )
        {
            this.commandCanceller = commandCanceller
                ?? throw new ArgumentNullException(nameof(commandCanceller));
            this.glTFResolvingDataLoader = glTFResolvingDataLoader
                ?? throw new ArgumentNullException(nameof(glTFResolvingDataLoader));
            this.packageFileCreator = packageFileCreator
                ?? throw new ArgumentNullException(nameof(packageFileCreator));
            this.userNotifier = userNotifier
                ?? throw new ArgumentNullException(nameof(userNotifier));
            this.logger = logger
                ?? throw new ArgumentNullException(nameof(logger));
        }

        public event EventHandler CanExecuteChanged;
        public event PropertyChangedEventHandler PropertyChanged;

        public bool IsCreating {
            get
            {
                return this.isCreating;
            }
            private set
            {
                this.isCreating = value;
                PropertyChanged?.Invoke(
                    this, new PropertyChangedEventArgs(nameof(IsCreating))
                    );
            }
        }

        public bool CanExecute(object parameter)
        {
            if (parameter == null)
            {
                return false;
            }

            if (parameter is not IReadOnlyList<string>)
            {
                throw new ArgumentException(
                    "The parameter is not a read-only list of string.",
                    nameof(parameter)
                    );
            }

            if (IsCreating)
            {
                return false;
            }

            return true;
        }

        public async void Execute(object parameter)
        {
            if (!CanExecute(parameter))
            {
                return;
            }
            
            IsCreating = true;

            try
            {
                var cancellationToken = this.commandCanceller.GetCancellationToken();

                var glTFDataForPackaging =
                    await this.glTFResolvingDataLoader
                    .LoadGLTFDataForPackagingAsync(
                        parameter as IReadOnlyList<string>,
                        cancellationToken
                        );

                await this.packageFileCreator.CreateGraphicalAssetPackageFileAsync(
                    glTFDataForPackaging,
                    cancellationToken
                    );
            }
            catch (OperationCanceledException)
            {
                this.userNotifier.NotifyInformation(
                    UserVisibleMessages.GraphicalAssetPackageFileCreationCancelled
                    );
            }
            catch (Exception exception)
            {
                this.userNotifier.NotifyError(
                    UserVisibleMessages.GraphicalAssetPackageFileCreationFailed
                    );

                await this.logger.LogExceptionAsync(exception);
            }
            finally
            {
                IsCreating = false;
            }
        }
    }
}
