using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using static GraphicalAssetPackager.Constants.GraphicalAssetPackageFileConstants;
using GraphicalAssetPackager.Models;
using System.IO;
using System.IO.Abstractions;
using GraphicalAssetPackager.Resources;

namespace GraphicalAssetPackager.Packaging
{
    public class PackageFileCreator : IPackageFileCreator
    {
        private readonly IPackager packager;
        private readonly IFileSystem fileSystem;
        private readonly IUserNotifier userNotifier;
        private readonly string graphicalAssetPackageFileOutputDirectoryPath;

        public PackageFileCreator(
            IPackager packager,
            IFileSystem fileSystem,
            IUserNotifier userNotifier,
            string graphicalAssetPackageFileOutputDirectoryPath
            )
        {
            this.packager = packager
                ?? throw new ArgumentNullException(nameof(packager));
            this.fileSystem = fileSystem
                ?? throw new ArgumentNullException(nameof(fileSystem));
            this.userNotifier = userNotifier
                ?? throw new ArgumentNullException(nameof(userNotifier));

            if (string.IsNullOrWhiteSpace(graphicalAssetPackageFileOutputDirectoryPath))
            {
                throw new ArgumentException(
                    "Graphical asset package file output directory path is either absent," +
                    " empty or consists only of white-space.",
                    nameof(graphicalAssetPackageFileOutputDirectoryPath)
                    );
            }

            this.graphicalAssetPackageFileOutputDirectoryPath =
                graphicalAssetPackageFileOutputDirectoryPath;
        }

        public async Task CreateGraphicalAssetPackageFileAsync(
            GLTFDataForPackaging glTFDataForPackaging,
            CancellationToken cancellationToken = default
            )
        {
            if (glTFDataForPackaging == null)
            {
                throw new ArgumentNullException(nameof(glTFDataForPackaging));
            }

            var packageBytes =
                this.packager.PackageGraphicalAsset(glTFDataForPackaging.GLTFWithResolvedUriData);

            this.fileSystem.Directory.CreateDirectory(this.graphicalAssetPackageFileOutputDirectoryPath);

            var graphicalAssetPackageFilePath =
                Path.Combine(
                    this.graphicalAssetPackageFileOutputDirectoryPath,
                    Path.ChangeExtension(
                        glTFDataForPackaging.GLTFFileName,
                        GraphicalAssetPackageFileExtension
                        )
                    );

            await this.fileSystem.File.WriteAllBytesAsync(
                graphicalAssetPackageFilePath,
                packageBytes,
                cancellationToken
                );

            this.userNotifier.NotifyInformation(
                UserVisibleMessages.GraphicalAssetPackageFileCreated +
                $" ({graphicalAssetPackageFilePath})"
                );
        }
    }
}
