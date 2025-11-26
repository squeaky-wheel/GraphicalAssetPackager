using GraphicalAssetPackager.Models;

namespace GraphicalAssetPackager.Auxiliary
{
    public interface IGLTFResolvingDataLoader
    {
        Task<GLTFDataForPackaging> LoadGLTFDataForPackagingAsync(
            IReadOnlyList<string> glTFRelatedFilePaths,
            CancellationToken cancellationToken = default
            );
    }
}