using glTFLoader.Schema;

namespace GraphicalAssetPackager.Auxiliary
{
    public interface IGLTFLoader
    {
        Task<Gltf> LoadGLTFFromFileAsync(
            string filePath,
            CancellationToken cancellationToken = default
            );
    }
}