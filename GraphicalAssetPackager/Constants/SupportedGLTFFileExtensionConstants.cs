using System.Collections.Immutable;

namespace GraphicalAssetPackager.Constants
{
    public static class SupportedGLTFFileExtensionConstants
    {
        public static ImmutableHashSet<string> AllSupportedExtensions =
            typeof(SupportedGLTFFileExtensionConstants)
            .GetFields()
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue())
            .ToImmutableHashSet();

        public const string GLTFFileExtension = ".gltf";
        public const string GLTFExternalBufferFileExtension = ".bin";
    }
}
