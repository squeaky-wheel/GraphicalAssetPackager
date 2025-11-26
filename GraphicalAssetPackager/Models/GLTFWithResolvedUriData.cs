using glTFLoader.Schema;

namespace GraphicalAssetPackager.Models
{
    public class GLTFWithResolvedUriData
    {
        public GLTFWithResolvedUriData(
            Gltf glTF,
            IReadOnlyDictionary<string, byte[]> resolvedBufferData
            )
        {
            if (glTF == null)
            {
                throw new ArgumentNullException(nameof(glTF));
            }

            if (resolvedBufferData == null)
            {
                throw new ArgumentNullException(nameof(resolvedBufferData));
            }

            if (!allBufferDataReferredToInGLTFIsResolved(glTF, resolvedBufferData))
            {
                throw new ArgumentException(
                    "Not all buffer data, referred to in glTF, is resolved.",
                    nameof(resolvedBufferData)
                    );
            }

            GlTF = glTF;
            ResolvedBufferData = resolvedBufferData;
        }

        public Gltf GlTF { get; }

        /// <summary>
        /// Contains the data of all buffers in <see cref="GlTF"/>.
        /// Keys are buffer uris'. Values - buffer data.
        /// </summary>
        public IReadOnlyDictionary<string, byte[]> ResolvedBufferData { get; }

        private bool allBufferDataReferredToInGLTFIsResolved(
            Gltf glTF,
            IReadOnlyDictionary<string, byte[]> resolvedBufferData
            )
        {
            return glTF.Buffers.All(
                buffer =>
                    resolvedBufferData.ContainsKey(buffer.Uri) &&
                    resolvedBufferData[buffer.Uri].Length == buffer.ByteLength
                );
        }
    }
}
