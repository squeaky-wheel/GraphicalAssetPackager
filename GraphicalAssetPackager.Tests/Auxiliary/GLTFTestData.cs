using glTFLoader.Schema;

namespace GraphicalAssetPackager.Tests.Auxiliary
{
    public class GLTFTestData
    {
        public GLTFTestData(
            string glTFFileName,
            Gltf glTF,
            params GLTFExternalBufferInformation[] externalBufferInformationCollection
            )
        {
            if (string.IsNullOrWhiteSpace(glTFFileName))
            {
                throw new ArgumentException(
                    "The glTF file name is either absent, empty or contains only white-space.",
                    nameof(glTFFileName)
                    );
            }

            GlTFFileName = glTFFileName;
            GlTF = glTF ?? throw new ArgumentNullException(nameof(glTF));
            ExternalBufferInformationCollection = externalBufferInformationCollection;
        }

        public string GlTFFileName { get; }
        public Gltf GlTF { get; }
        public GLTFExternalBufferInformation[] ExternalBufferInformationCollection { get; }

    }
}
