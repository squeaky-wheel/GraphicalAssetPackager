namespace GraphicalAssetPackager.Auxiliary
{
    public class CreateGraphicalAssetPackageFileCommandCanceller :
        IDisposable, ICreateGraphicalAssetPackageFileCommandCanceller
    {
        private bool isDisposed = false;
        private CancellationTokenSource cancellationTokenSource;

        public CancellationToken GetCancellationToken()
        {
            if (this.isDisposed)
            {
                throw new ObjectDisposedException(
                    nameof(CreateGraphicalAssetPackageFileCommandCanceller)
                    );
            }

            this.cancellationTokenSource ??= new CancellationTokenSource();
            return this.cancellationTokenSource.Token;
        }

        public async Task CancelAsync()
        {
            if (this.isDisposed)
            {
                throw new ObjectDisposedException(
                    nameof(CreateGraphicalAssetPackageFileCommandCanceller)
                    );
            }

            if (cancellationTokenSource != null)
            {
                await this.cancellationTokenSource.CancelAsync();

                DisposeOfTokenSource();
            }
        }

        public void Dispose()
        {
            if (cancellationTokenSource != null)
            {
                DisposeOfTokenSource();
            }

            this.isDisposed = true;
        }

        private void DisposeOfTokenSource()
        {
            this.cancellationTokenSource.Dispose();
            this.cancellationTokenSource = null;
        }
    }
}
