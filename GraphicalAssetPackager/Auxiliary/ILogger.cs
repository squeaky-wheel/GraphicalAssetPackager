
namespace GraphicalAssetPackager.Auxiliary
{
    public interface ILogger
    {
        Task LogExceptionAsync(
            Exception exception,
            CancellationToken cancellationToken = default
            );
    }
}