using GraphicalAssetPackager.Auxiliary;
using GraphicalAssetPackager.Tests.Exceptions;

namespace GraphicalAssetPackager.Tests.AuxiliaryTests
{
    public class CreateGraphicalAssetPackageFileCommandCancellerTests
    {
        [Fact]
        public void GetCancellationTokenMustReturnTokenWithIsCancellationRequestedFalse()
        {
            using var sut = new CreateGraphicalAssetPackageFileCommandCanceller();

            var token = sut.GetCancellationToken();

            Assert.False(token.IsCancellationRequested);
        }

        [Fact]
        public async Task CancelAsyncMustCancelTheTokenReturnedByGetToken()
        {
            using var sut = new CreateGraphicalAssetPackageFileCommandCanceller();

            var token = sut.GetCancellationToken();
            if (token.IsCancellationRequested)
            {
                throw new InvalidTestSetupException(
                    "Tokens' initial IsCancellationRequested state is true."
                    );
            }

            await sut.CancelAsync();

            Assert.True(token.IsCancellationRequested);
        }

        [Fact]
        public async Task CancelAsyncMustNotThrowIfNoTokenWasRetrievedPreviously()
        {
            using var sut = new CreateGraphicalAssetPackageFileCommandCanceller();

            var exception = await Record.ExceptionAsync(sut.CancelAsync);

            Assert.Null(exception);
        }

        [Fact]
        public void GetCancellationTokenMustReturnSameTokenWithSubsequentCall()
        {
            using var sut = new CreateGraphicalAssetPackageFileCommandCanceller();

            var expected = sut.GetCancellationToken();
            var actual = sut.GetCancellationToken();

            Assert.Equal(expected, actual);
        }

        [Fact]
        public async Task GetCancellationTokenMustReturnDifferentTokenAfterCancellation()
        {
            using var sut = new CreateGraphicalAssetPackageFileCommandCanceller();

            var tokenBeforeCancel = sut.GetCancellationToken();

            await sut.CancelAsync();

            var tokenAfterCancel = sut.GetCancellationToken();

            Assert.NotEqual(tokenBeforeCancel, tokenAfterCancel);
        }

        [Fact]
        public void GetCancellationTokenMustThrowObjDisposedAfterDisposal()
        {
            var sut = new CreateGraphicalAssetPackageFileCommandCanceller();

            sut.Dispose();

            Assert.Throws<ObjectDisposedException>(
                () => sut.GetCancellationToken()
                );
        }

        [Fact]
        public async Task CancelAsyncMustThrowObjDisposedAfterDisposal()
        {
            var sut = new CreateGraphicalAssetPackageFileCommandCanceller();

            sut.Dispose();

            await Assert.ThrowsAsync<ObjectDisposedException>(sut.CancelAsync);
        }
    }
}
