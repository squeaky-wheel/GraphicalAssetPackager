using glTFLoader.Schema;
using GraphicalAssetPackager.Models;

namespace GraphicalAssetPackager.Auxiliary
{
    public interface IGLTFUriDataResolver
    {
        Task<GLTFWithResolvedUriData> ResolveAsync(
            Gltf glTF,
            IReadOnlyList<string> glTFRelatedFilePaths,
            CancellationToken cancellationToken = default
            );
    }
}