namespace GraphicalAssetPackager.Tests.Auxiliary
{
    public class GLTFExternalBufferInformation
    {
        public GLTFExternalBufferInformation(
            string name,
            string path,
            byte[] data
            )
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Path = path ?? throw new ArgumentNullException(nameof(path));
            Data = data ?? throw new ArgumentNullException(nameof(data));
        }

        public string Name { get; }
        public string Path { get; }
        public byte[] Data { get; }
    }
}
