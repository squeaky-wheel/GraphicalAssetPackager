using Autofac;
using GraphicalAssetPackager.Auxiliary;
using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using GraphicalAssetPackager.Commands;
using GraphicalAssetPackager.Constants;
using GraphicalAssetPackager.Packaging;
using GraphicalAssetPackager.Resources;
using GraphicalAssetPackager.ViewModels;
using GraphicalAssetPackager.Views;
using System.IO.Abstractions;
using System.Windows;

namespace GraphicalAssetPackager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IContainer container;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var containerBuilder = new ContainerBuilder();

            containerBuilder
                .RegisterType<DateTimeProvider>()
                .As<IDateTimeProvider>();

            containerBuilder
                .RegisterType<EndiannessInspector>()
                .As<IEndiannessInspector>();

            containerBuilder
                .RegisterType<FileSystem>()
                .As<IFileSystem>();

            containerBuilder
                .Register(c => new PlainTextFileLogger(
                    c.Resolve<IFileSystem>(),
                    c.Resolve<IDateTimeProvider>(),
                    LoggerConstants.LogFilePath
                    ))
                .As<ILogger>();

            containerBuilder
                .Register(c => new UserNotificationQueue(
                    UserNotificationConstants.UserNotificationQueueCapacity
                    ))
                .As<IObservableEnumerableUserNotifications>()
                .As<IUserNotifier>()
                .SingleInstance();

            containerBuilder
                .RegisterType<OpenFileDialogFileSelector>()
                .As<IFileSelector>();

            containerBuilder
                .RegisterType<CreateGraphicalAssetPackageFileCommandCanceller>()
                .As<ICreateGraphicalAssetPackageFileCommandCanceller>()
                .SingleInstance();

            containerBuilder
                .RegisterType<GLTFLoader>()
                .As<IGLTFLoader>();

            containerBuilder
                .RegisterType<GLTFUriDataResolver>()
                .As<IGLTFUriDataResolver>();

            containerBuilder
                .RegisterType<GLTFResolvingDataLoader>()
                .As<IGLTFResolvingDataLoader>();

            containerBuilder
                .RegisterType<Packager>()
                .As<IPackager>();

            containerBuilder
                .Register(c => new PackageFileCreator(
                    c.Resolve<IPackager>(),
                    c.Resolve<IFileSystem>(),
                    c.Resolve<IUserNotifier>(),
                    GraphicalAssetPackageFileConstants.GraphicalAssetPackageFileOutputDirectoryPath
                    ))
                .As<IPackageFileCreator>();

            containerBuilder
                .RegisterType<SelectGLTFFilesCommand>()
                .As<ISelectGLTFFilesCommand>();

            containerBuilder
                .RegisterType<DropGLTFFilesCommand>()
                .As<IDropGLTFFilesCommand>();

            containerBuilder
                .RegisterType<RequestRemoveGLTFFileCommand>()
                .As<IRequestRemoveGLTFFileCommand>();

            containerBuilder
                .RegisterType<CreateGraphicalAssetPackageFileCommand>()
                .As<ICreateGraphicalAssetPackageFileCommand>();

            containerBuilder
                .RegisterType<CancelGraphicalAssetPackageFileCreationCommand>()
                .As<ICancelGraphicalAssetPackageFileCreationCommand>();

            containerBuilder
                .RegisterType<MainViewModel>()
                .AsSelf();

            containerBuilder
                .RegisterType<MainWindow>()
                .AsSelf();

            this.container = containerBuilder.Build();

            this.container.Resolve<IUserNotifier>()
                .NotifyInformation(
                UserVisibleMessages.TheProgramPackagesGLTFFiles +
                Environment.NewLine +
                UserVisibleMessages.ToAddFilesDragDropOrUseButton +
                Environment.NewLine +
                UserVisibleMessages.SupportedFileFormats
                );

            this.container.Resolve<MainWindow>().Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            this.container?.Dispose();

            base.OnExit(e);
        }
    }
}
