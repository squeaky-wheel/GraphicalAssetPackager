using GraphicalAssetPackager.Models;

namespace GraphicalAssetPackager.Packaging
{
    public interface IPackager
    {
        byte[] PackageGraphicalAsset(GLTFWithResolvedUriData glTFWithUriData);
    }
}