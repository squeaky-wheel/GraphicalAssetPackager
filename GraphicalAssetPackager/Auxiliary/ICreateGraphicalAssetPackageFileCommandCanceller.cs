
namespace GraphicalAssetPackager.Auxiliary
{
    public interface ICreateGraphicalAssetPackageFileCommandCanceller
    {
        CancellationToken GetCancellationToken();
        Task CancelAsync();
    }
}