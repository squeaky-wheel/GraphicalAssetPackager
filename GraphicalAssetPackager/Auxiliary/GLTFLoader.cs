using glTFLoader;
using glTFLoader.Schema;
using System.IO.Abstractions;

namespace GraphicalAssetPackager.Auxiliary
{
    public class GLTFLoader : IGLTFLoader
    {
        private readonly IFileSystem fileSystem;

        public GLTFLoader(IFileSystem fileSystem)
        {
            this.fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
        }

        public async Task<Gltf> LoadGLTFFromFileAsync(
            string filePath,
            CancellationToken cancellationToken = default
            )
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "The file path is either absent, empty or contains only white-space.",
                    nameof(filePath)
                    );
            }

            if (!this.fileSystem.File.Exists(filePath))
            {
                throw new ArgumentException(
                    "The file does not exist.",
                    nameof(filePath)
                    );
            }

            var fileText = await this.fileSystem.File.ReadAllTextAsync(filePath, cancellationToken);
            return Interface.DeserializeModel(fileText);
        }
    }
}
