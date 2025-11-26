using GraphicalAssetPackager.Models;

namespace GraphicalAssetPackager.Packaging
{
    public interface IPackageFileCreator
    {
        Task CreateGraphicalAssetPackageFileAsync(
            GLTFDataForPackaging glTFDataForPackaging,
            CancellationToken cancellationToken = default
            );
    }
}