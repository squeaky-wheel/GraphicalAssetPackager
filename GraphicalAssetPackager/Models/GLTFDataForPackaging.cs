using GraphicalAssetPackager.Constants;
using System.IO;

namespace GraphicalAssetPackager.Models
{
    public class GLTFDataForPackaging
    {
        public GLTFDataForPackaging(
            string glTFFileName,
            GLTFWithResolvedUriData glTFWithResolvedUriData
            )
        {
            if (glTFFileName == null)
            {
                throw new ArgumentNullException(nameof(glTFFileName));
            }

            var glTFFileExtension = Path.GetExtension(glTFFileName);

            if (glTFFileExtension != SupportedGLTFFileExtensionConstants.GLTFFileExtension)
            {
                throw new ArgumentException(
                    $"The glTF file name has an invalid ({glTFFileExtension}) extension.",
                    nameof(glTFFileName)
                    );
            }

            GLTFFileName = glTFFileName;

            GLTFWithResolvedUriData = glTFWithResolvedUriData
                ?? throw new ArgumentNullException(nameof(glTFWithResolvedUriData));
        }

        public string GLTFFileName { get; }
        public GLTFWithResolvedUriData GLTFWithResolvedUriData { get; }
    }
}
