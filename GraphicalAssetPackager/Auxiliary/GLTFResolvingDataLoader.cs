using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using GraphicalAssetPackager.Models;
using GraphicalAssetPackager.Resources;
using static GraphicalAssetPackager.Constants.SupportedGLTFFileExtensionConstants;
using System.IO;

namespace GraphicalAssetPackager.Auxiliary
{
    public class GLTFResolvingDataLoader : IGLTFResolvingDataLoader
    {
        private readonly IGLTFLoader glTFLoader;
        private readonly IGLTFUriDataResolver glTFUriDataResolver;
        private readonly IUserNotifier userNotifier;

        public GLTFResolvingDataLoader(
            IGLTFLoader glTFLoader,
            IGLTFUriDataResolver glTFUriDataResolver,
            IUserNotifier userNotifier
            )
        {
            this.glTFLoader = glTFLoader
                ?? throw new ArgumentNullException(nameof(glTFLoader));
            this.glTFUriDataResolver = glTFUriDataResolver
                ?? throw new ArgumentNullException(nameof(glTFUriDataResolver));
            this.userNotifier = userNotifier
                ?? throw new ArgumentNullException(nameof(userNotifier));
        }

        public async Task<GLTFDataForPackaging> LoadGLTFDataForPackagingAsync(
            IReadOnlyList<string> glTFRelatedFilePaths,
            CancellationToken cancellationToken = default
            )
        {
            if (glTFRelatedFilePaths == null)
            {
                throw new ArgumentNullException(nameof(glTFRelatedFilePaths));
            }

            if (!glTFRelatedFilePaths.Any())
            {
                this.userNotifier.NotifyError(
                    UserVisibleMessages.ListOfGLTFRelatedFilePathsEmpty
                    );

                throw new ArgumentException(
                    "The list of glTF-related file paths is empty.",
                    nameof(glTFRelatedFilePaths)
                    );
            }

            var pathsOfUnsupportedFiles =
                glTFRelatedFilePaths
                .Where(fn => !AllSupportedExtensions.Contains(Path.GetExtension(fn)));

            if (pathsOfUnsupportedFiles.Any())
            {
                var countOfUnsupportedFiles = pathsOfUnsupportedFiles.Count();

                if (countOfUnsupportedFiles == 1)
                {
                    this.userNotifier.NotifyError(
                        UserVisibleMessages.ListOfGLTFRelatedFilePathsContainsUnsupportedFile +
                        Environment.NewLine +
                        pathsOfUnsupportedFiles.First()
                        );
                }

                if (countOfUnsupportedFiles > 1)
                {
                    this.userNotifier.NotifyError(
                        UserVisibleMessages.ListOfGLTFRelatedFilePathsContainsUnsupportedFiles +
                        Environment.NewLine +
                        string.Join(Environment.NewLine, pathsOfUnsupportedFiles)
                        );
                }

                throw new ArgumentException(
                    "The list of glTF-related file paths contains paths to unsupported file(s)." +
                    Environment.NewLine +
                    string.Join(Environment.NewLine, pathsOfUnsupportedFiles),
                    nameof(glTFRelatedFilePaths)
                    );
            }

            var glTFFilePaths =
                glTFRelatedFilePaths.Where(
                    fp => Path.GetExtension(fp) == GLTFFileExtension
                    );

            var glTFFileCount = glTFFilePaths.Count();
            if (glTFFileCount == 0)
            {
                this.userNotifier.NotifyError(
                    UserVisibleMessages.ListOfGLTFRelatedFilePathsContainsNoGLTFFiles
                    );

                throw new ArgumentException(
                    $"The list of glTF-related file paths contains" +
                    $" no glTF files ({GLTFFileExtension}).",
                    nameof(glTFRelatedFilePaths)
                    );
            }

            if (glTFFileCount > 1)
            {
                this.userNotifier.NotifyError(
                    UserVisibleMessages.ListOfGLTFRelatedFilePathsContainsMoreThanOneGLTFFile
                    );

                throw new ArgumentException(
                    $"The list of glTF-related file paths contains" +
                    $" more than one ({glTFFileCount})" +
                    $" glTF file ({GLTFFileExtension})." +
                    $" Only packaging of a single glTF file at a time is supported.",
                    nameof(glTFRelatedFilePaths)
                    );
            }

            var glTFFilePath = glTFFilePaths.First();

            var glTF =
                await this.glTFLoader
                .LoadGLTFFromFileAsync(
                    glTFFilePath,
                    cancellationToken
                    );

            var glTFWithResolvedData =
                await this.glTFUriDataResolver
                .ResolveAsync(
                    glTF,
                    glTFRelatedFilePaths,
                    cancellationToken
                    );

            return new GLTFDataForPackaging(
                Path.GetFileName(glTFFilePath),
                glTFWithResolvedData
                );
        }
    }
}
