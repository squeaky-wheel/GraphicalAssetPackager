using GraphicalAssetPackager.Auxiliary;
using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using GraphicalAssetPackager.Commands;
using GraphicalAssetPackager.Resources;
using GraphicalAssetPackager.Tests.Auxiliary;
using GraphicalAssetPackager.Tests.Exceptions;
using Moq;
using System.ComponentModel;
using System.Windows.Media;

namespace GraphicalAssetPackager.Tests.CommandsTests
{
    public class CancelGraphicalAssetPackageFileCreationCommandTests : AsyncVoidCommandTests
    {
        private Queue<PropertyChangedEventArgs> raisedPropertyChangedArgs = [];

        public override void Dispose()
        {
            this.raisedPropertyChangedArgs.Clear();

            base.Dispose();
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenCancellerIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new CancelGraphicalAssetPackageFileCreationCommand(
                    null, Mock.Of<IUserNotifier>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenUserNotifierIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new CancelGraphicalAssetPackageFileCreationCommand(
                    Mock.Of<ICreateGraphicalAssetPackageFileCommandCanceller>(), null
                    )
                );
        }

        [Fact]
        public void CanExecuteMustReturnFalseWhenParameterIsAbsent()
        {
            var sut = new CancelGraphicalAssetPackageFileCreationCommand(
                Mock.Of<ICreateGraphicalAssetPackageFileCommandCanceller>(),
                Mock.Of<IUserNotifier>()
                );

            var result = sut.CanExecute(null);

            Assert.False(result);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(488.0F)]
        [InlineData("Not a bool.")]
        [InlineData(typeof(char))]
        [InlineData(typeof(MemoryStream))]
        public void CanExecuteMustThrowArgExceptionWhenParameterIsNotABool(object parameter)
        {
            var sut = new CancelGraphicalAssetPackageFileCreationCommand(
                Mock.Of<ICreateGraphicalAssetPackageFileCommandCanceller>(),
                Mock.Of<IUserNotifier>()
                );

            Assert.Throws<ArgumentException>(
                () => sut.CanExecute(parameter)
                );
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void CanExecuteMustReturnTheParameterWhenItIsABool(object expected)
        {
            var sut = new CancelGraphicalAssetPackageFileCreationCommand(
                Mock.Of<ICreateGraphicalAssetPackageFileCommandCanceller>(),
                Mock.Of<IUserNotifier>()
                );

            var actual = sut.CanExecute(expected);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void CanExecuteMustReturnFalseWhenParameterIsTrueAndIsCancellingIsTrue()
        {
            using var fenceForPackageCreatorToWaitOn = new ManualResetEventSlim(false);
            using var fenceForPackageCreatorToSignalWhenStartingToWait = new ManualResetEventSlim(false);

            var canceller =
                new FencedCanceller(
                    fenceForPackageCreatorToWaitOn,
                    fenceForPackageCreatorToSignalWhenStartingToWait
                    );

            var sut = new CancelGraphicalAssetPackageFileCreationCommand(
                canceller,
                Mock.Of<IUserNotifier>()
                );

            sut.Execute(true);

            fenceForPackageCreatorToSignalWhenStartingToWait.Wait();

            if (!sut.IsCancelling)
            {
                throw new InvalidTestSetupException(
                    $"Expected {nameof(sut.IsCancelling)} to be true." +
                    $" But it turned out to be false."
                    );
            }

            var result = sut.CanExecute(true);

            Assert.False(result);

            fenceForPackageCreatorToWaitOn.Set();
        }

        [Fact]
        public void ExecuteMustNotCancelOrNotifyWhenParameterIsAbsent()
        {
            var cancellerMock = new Mock<ICreateGraphicalAssetPackageFileCommandCanceller>();
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new CancelGraphicalAssetPackageFileCreationCommand(
                cancellerMock.Object,
                userNotifierMock.Object
                );

            CallExecuteOnAsyncVoidTestContext(sut, null);

            cancellerMock.Verify(c => c.CancelAsync(), Times.Never);
            userNotifierMock.Verify(c => c.NotifyInformation(It.IsAny<string>()), Times.Never);
        }

        [Theory]
        [InlineData(98)]
        [InlineData(11.11F)]
        [InlineData("Not a bool.")]
        [InlineData(typeof(BitmapCache))]
        public void ExecuteMustThrowArgExceptionWhenParameterIsNotABool(object parameter)
        {
            var sut = new CancelGraphicalAssetPackageFileCreationCommand(
                Mock.Of<ICreateGraphicalAssetPackageFileCommandCanceller>(),
                Mock.Of<IUserNotifier>()
                );

            CallExecuteOnAsyncVoidTestContext(sut, parameter, assertNoExceptionThrown: false);

            Assert.IsType<ArgumentException>(latestExceptionThrowOnAsyncVoidExecuteContext);
        }

        [Fact]
        public void ExecuteMustCancelAndNotifyWhenParameterIsTrue()
        {
            var cancellerMock = new Mock<ICreateGraphicalAssetPackageFileCommandCanceller>();
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new CancelGraphicalAssetPackageFileCreationCommand(
                cancellerMock.Object,
                userNotifierMock.Object
                );

            CallExecuteOnAsyncVoidTestContext(sut, true);

            cancellerMock.Verify(c => c.CancelAsync(), Times.Once);
            userNotifierMock.Verify(
                c => c.NotifyInformation(
                    UserVisibleMessages.RequestingGraphicalAssetPackageFileCreationCancellation),
                Times.Once
                );
        }

        [Fact]
        public void ExecuteMustSetIsCancellingToTrueWhileExecuting()
        {
            using var fenceForPackageCreatorToWaitOn = new ManualResetEventSlim(false);
            using var fenceForPackageCreatorToSignalWhenStartingToWait = new ManualResetEventSlim(false);

            var canceller =
                new FencedCanceller(
                    fenceForPackageCreatorToWaitOn,
                    fenceForPackageCreatorToSignalWhenStartingToWait
                    );

            var sut = new CancelGraphicalAssetPackageFileCreationCommand(
                canceller,
                Mock.Of<IUserNotifier>()
                );

            sut.Execute(true);

            fenceForPackageCreatorToSignalWhenStartingToWait.Wait();

            Assert.True(sut.IsCancelling);

            fenceForPackageCreatorToWaitOn.Set();
        }

        [Fact]
        public void ExecuteMustRaiseIsCancellingPropertyChangedWhileExecutingAndSettingItToTrue()
        {
            using var fenceForPackageCreatorToWaitOn = new ManualResetEventSlim(false);
            using var fenceForPackageCreatorToSignalWhenStartingToWait = new ManualResetEventSlim(false);

            var canceller =
                new FencedCanceller(
                    fenceForPackageCreatorToWaitOn,
                    fenceForPackageCreatorToSignalWhenStartingToWait
                    );

            var sut = new CancelGraphicalAssetPackageFileCreationCommand(
                canceller,
                Mock.Of<IUserNotifier>()
                );

            sut.PropertyChanged += OnPropertyChanged;

            try
            {
                sut.Execute(true);
                fenceForPackageCreatorToSignalWhenStartingToWait.Wait();

                if (!sut.IsCancelling)
                {
                    throw new InvalidTestSetupException(
                        $"Expected {nameof(sut.IsCancelling)} to be true." +
                        $" But it turned out to be false."
                        );
                }

                Assert.Single(this.raisedPropertyChangedArgs);

                var expected = nameof(sut.IsCancelling);
                var actual = this.raisedPropertyChangedArgs.Dequeue().PropertyName;
                Assert.Equal(expected, actual);

                fenceForPackageCreatorToWaitOn.Set();
            }
            finally
            {
                sut.PropertyChanged -= OnPropertyChanged;
            }
        }

        [Fact]
        public void ExecuteAfterFinishingMustResultInIsCancellingBeingSetToFalse()
        {
            var cancellerMock = new Mock<ICreateGraphicalAssetPackageFileCommandCanceller>();
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new CancelGraphicalAssetPackageFileCreationCommand(
                cancellerMock.Object,
                userNotifierMock.Object
                );

            sut.PropertyChanged += OnPropertyChanged;

            try
            {
                CallExecuteOnAsyncVoidTestContext(sut, true);

                Assert.False(sut.IsCancelling);

                Assert.Equal(2, raisedPropertyChangedArgs.Count);
                Assert.Equal(nameof(sut.IsCancelling), raisedPropertyChangedArgs.Dequeue().PropertyName);
                Assert.Equal(nameof(sut.IsCancelling), raisedPropertyChangedArgs.Dequeue().PropertyName);
            }
            finally
            {
                sut.PropertyChanged -= OnPropertyChanged;
            }
        }

        [Fact]
        public void ExecuteMustNotCancelOrNotifyWhenParameterIsFale()
        {
            var cancellerMock = new Mock<ICreateGraphicalAssetPackageFileCommandCanceller>();
            var userNotifierMock = new Mock<IUserNotifier>();

            var sut = new CancelGraphicalAssetPackageFileCreationCommand(
                cancellerMock.Object,
                userNotifierMock.Object
                );

            CallExecuteOnAsyncVoidTestContext(sut, false);

            cancellerMock.Verify(c => c.CancelAsync(), Times.Never);
            userNotifierMock.Verify(c => c.NotifyInformation(It.IsAny<string>()), Times.Never);
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            this.raisedPropertyChangedArgs.Enqueue(e);
        }

        private class FencedCanceller : ICreateGraphicalAssetPackageFileCommandCanceller
        {
            private readonly ManualResetEventSlim fenceToWaitOn;
            private readonly ManualResetEventSlim fenceToSignalWhenStartingToWait;

            public FencedCanceller(
                ManualResetEventSlim fenceToWaitOn,
                ManualResetEventSlim fenceToSignalWhenStartingToWait
                )
            {
                this.fenceToWaitOn = fenceToWaitOn;
                this.fenceToSignalWhenStartingToWait = fenceToSignalWhenStartingToWait;
            }

            public async Task CancelAsync()
            {
                await Task.Run(() => {
                    fenceToSignalWhenStartingToWait.Set();
                    try
                    {
                        fenceToWaitOn.Wait();
                    }
                    catch (ObjectDisposedException)
                    {

                    }
                });
            }

            public CancellationToken GetCancellationToken()
            {
                throw new NotImplementedException();
            }
        }
    }
}
