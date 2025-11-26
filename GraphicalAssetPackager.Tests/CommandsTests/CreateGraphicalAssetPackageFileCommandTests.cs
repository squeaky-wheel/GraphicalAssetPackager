using GraphicalAssetPackager.Auxiliary;
using GraphicalAssetPackager.Auxiliary.UserNotificationSystem;
using GraphicalAssetPackager.Commands;
using GraphicalAssetPackager.Models;
using GraphicalAssetPackager.Packaging;
using static GraphicalAssetPackager.Tests.Auxiliary.GetTestData;
using Moq;
using GraphicalAssetPackager.Tests.Auxiliary;
using GraphicalAssetPackager.Resources;
using GraphicalAssetPackager.Tests.Exceptions;
using System.ComponentModel;

namespace GraphicalAssetPackager.Tests.CommandsTests
{
    public class CreateGraphicalAssetPackageFileCommandTests : AsyncVoidCommandTests
    {
        private Queue<PropertyChangedEventArgs> raisedPropertyChangedArgs = [];

        public override void Dispose()
        {
            this.raisedPropertyChangedArgs.Clear();

            base.Dispose();
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenCommandCancellerIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new CreateGraphicalAssetPackageFileCommand(
                    null,
                    Mock.Of<IGLTFResolvingDataLoader>(),
                    Mock.Of<IPackageFileCreator>(),
                    Mock.Of<IUserNotifier>(),
                    Mock.Of<ILogger>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenGLTFResolvingDataLoaderIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new CreateGraphicalAssetPackageFileCommand(
                    Mock.Of<ICreateGraphicalAssetPackageFileCommandCanceller>(),
                    null,
                    Mock.Of<IPackageFileCreator>(),
                    Mock.Of<IUserNotifier>(),
                    Mock.Of<ILogger>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenPackageFileCreatorIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new CreateGraphicalAssetPackageFileCommand(
                    Mock.Of<ICreateGraphicalAssetPackageFileCommandCanceller>(),
                    Mock.Of<IGLTFResolvingDataLoader>(),
                    null,
                    Mock.Of<IUserNotifier>(),
                    Mock.Of<ILogger>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenUserNotifierIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new CreateGraphicalAssetPackageFileCommand(
                    Mock.Of<ICreateGraphicalAssetPackageFileCommandCanceller>(),
                    Mock.Of<IGLTFResolvingDataLoader>(),
                    Mock.Of<IPackageFileCreator>(),
                    null,
                    Mock.Of<ILogger>()
                    )
                );
        }

        [Fact]
        public void ConstructorMustThrowArgNullWhenLoggerIsAbsent()
        {
            Assert.Throws<ArgumentNullException>(
                () => new CreateGraphicalAssetPackageFileCommand(
                    Mock.Of<ICreateGraphicalAssetPackageFileCommandCanceller>(),
                    Mock.Of<IGLTFResolvingDataLoader>(),
                    Mock.Of<IPackageFileCreator>(),
                    Mock.Of<IUserNotifier>(),
                    null
                    )
                );
        }

        [Fact]
        public void CanExecuteMustReturnFalseWhenParameterIsAbsent()
        {
            var sut = GetSutFullyMocked();

            var result = sut.CanExecute(null);

            Assert.False(result);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(8888.0F)]
        [InlineData("String but not a read-only list of.")]
        [InlineData(typeof(object))]
        [InlineData(typeof(byte))]
        public void CanExecuteMustThrowArgExceptionWhenParameterIsNotReadOnlyListOfString(object parameter)
        {
            var sut = GetSutFullyMocked();

            Assert.Throws<ArgumentException>(
                () => sut.CanExecute(parameter)
                );
        }

        [Theory]
        [MemberData(nameof(ReadOnlyListsOfString))]
        public void CanExecuteMustReturnTrueWhenParameterIsReadOnlyListOfString(
            IReadOnlyList<string> parameter
            )
        {
            var sut = GetSutFullyMocked();

            var result = sut.CanExecute(parameter);

            Assert.True(result);
        }

        [Theory]
        [MemberData(nameof(ReadOnlyListsOfString))]
        public async Task CanExecuteMustReturnFalseWhenParameterIsReadOnlyListOfStringAndIsCreatingTrue(
            IReadOnlyList<string> parameter
            )
        {
            using var fenceForPackageCreatorToWaitOn = new ManualResetEventSlim(false);
            using var fenceForPackageCreatorToSignalWhenStartingToWait = new ManualResetEventSlim(false);

            var packageFileCreator =
                new FencedPackageFileCreator(
                    fenceForPackageCreatorToWaitOn,
                    fenceForPackageCreatorToSignalWhenStartingToWait
                    );

            var filePaths = GetGLTFRelatedFilePaths(await GLTF.Cube.With.OneExternalBufferAsync());

            var sut = GetSutFullyMocked(
                packageFileCreator: packageFileCreator
                );

            sut.Execute(filePaths);
            fenceForPackageCreatorToSignalWhenStartingToWait.Wait();

            if (!sut.IsCreating)
            {
                throw new InvalidTestSetupException(
                    $"Expected {nameof(sut.IsCreating)} to be true." +
                    $" But it turned out to be false."
                    );
            }

            var result = sut.CanExecute(parameter);

            Assert.False(result);

            fenceForPackageCreatorToWaitOn.Set();
        }

        [Fact]
        public void ExecuteMustNotRequestCancellationTokenWhenParameterIsAbsent()
        {
            var commandCancellerMock = new Mock<ICreateGraphicalAssetPackageFileCommandCanceller>();
            var sut = GetSutFullyMocked(commandCanceller: commandCancellerMock.Object);

            CallExecuteOnAsyncVoidTestContext(sut, null);

            commandCancellerMock.Verify(
                cc => cc.GetCancellationToken(), Times.Never
                );
        }

        [Fact]
        public void ExecuteMustNotLoadGLTFDataForPackagingAsyncWhenParameterIsAbsent()
        {
            var resolvingDataLoaderMock = new Mock<IGLTFResolvingDataLoader>();
            var sut = GetSutFullyMocked(glTFResolvingDataLoader: resolvingDataLoaderMock.Object);

            CallExecuteOnAsyncVoidTestContext(sut, null);

            resolvingDataLoaderMock.Verify(
                rdl => rdl.LoadGLTFDataForPackagingAsync(
                    It.IsAny<IReadOnlyList<string>>(),
                    It.IsAny<CancellationToken>()
                    ), Times.Never
                );
        }

        [Fact]
        public void ExecuteMustNotCreateGraphicalAssetPackageFileAsyncWhenParameterIsAbsent()
        {
            var packageFileCreatorMock = new Mock<IPackageFileCreator>();
            var sut = GetSutFullyMocked(packageFileCreator: packageFileCreatorMock.Object);

            CallExecuteOnAsyncVoidTestContext(sut, null);

            packageFileCreatorMock.Verify(
                pfc => pfc.CreateGraphicalAssetPackageFileAsync(
                    It.IsAny<GLTFDataForPackaging>(),
                    It.IsAny<CancellationToken>()
                    ), Times.Never
                );
        }

        [Fact]
        public void ExecuteMustNotNotifyWhenParameterIsAbsent()
        {
            var userNotifierMock = new Mock<IUserNotifier>();
            var sut = GetSutFullyMocked(userNotifier: userNotifierMock.Object);

            CallExecuteOnAsyncVoidTestContext(sut, null);

            userNotifierMock.Verify(pfc => pfc.NotifyInformation(It.IsAny<string>()), Times.Never);
            userNotifierMock.Verify(pfc => pfc.NotifyError(It.IsAny<string>()), Times.Never);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(8888.0F)]
        [InlineData("String but not a read-only list of.")]
        [InlineData(typeof(object))]
        [InlineData(typeof(byte))]
        public void ExecuteMustThrowArgExceptionWhenParameterIsNotReadOnlyListOfString(object parameter)
        {
            var sut = GetSutFullyMocked();

            CallExecuteOnAsyncVoidTestContext(sut, parameter, assertNoExceptionThrown: false);

            Assert.NotNull(latestExceptionThrowOnAsyncVoidExecuteContext);
            Assert.IsType<ArgumentException>(latestExceptionThrowOnAsyncVoidExecuteContext);
        }

        [Fact]
        public async Task ExecuteMustSetIsCreatingToTrueWhileExecuting()
        {
            using var fenceForPackageCreatorToWaitOn = new ManualResetEventSlim(false);
            using var fenceForPackageCreatorToSignalWhenStartingToWait = new ManualResetEventSlim(false);

            var packageFileCreator =
                new FencedPackageFileCreator(
                    fenceForPackageCreatorToWaitOn,
                    fenceForPackageCreatorToSignalWhenStartingToWait
                    );

            var filePaths = GetGLTFRelatedFilePaths(await GLTF.Cube.With.OneExternalBufferAsync());

            var sut = GetSutFullyMocked(
                packageFileCreator: packageFileCreator
                );

            sut.Execute(filePaths);
            fenceForPackageCreatorToSignalWhenStartingToWait.Wait();

            Assert.True(sut.IsCreating);
            fenceForPackageCreatorToWaitOn.Set();
        }

        [Fact]
        public async Task ExecuteMustRaiseIsCreatingPropertyChangedWhileExecutingAndSettingItToTrue()
        {
            using var fenceForPackageCreatorToWaitOn = new ManualResetEventSlim(false);
            using var fenceForPackageCreatorToSignalWhenStartingToWait = new ManualResetEventSlim(false);

            var packageFileCreator =
                new FencedPackageFileCreator(
                    fenceForPackageCreatorToWaitOn,
                    fenceForPackageCreatorToSignalWhenStartingToWait
                    );

            var filePaths = GetGLTFRelatedFilePaths(await GLTF.Cube.With.OneExternalBufferAsync());

            var sut = GetSutFullyMocked(
                packageFileCreator: packageFileCreator
                );

            sut.PropertyChanged += OnPropertyChanged;

            try
            {
                sut.Execute(filePaths);
                fenceForPackageCreatorToSignalWhenStartingToWait.Wait();

                if (!sut.IsCreating)
                {
                    throw new InvalidTestSetupException(
                        $"Expected {nameof(sut.IsCreating)} to be true." +
                        $" But it turned out to be false."
                        );
                }

                Assert.Single(this.raisedPropertyChangedArgs);

                var expected = nameof(sut.IsCreating);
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
        public async Task ExecuteAfterFinishingMustResultInIsCreatingBeingSetToFalse()
        {
            var filePaths = GetGLTFRelatedFilePaths(await GLTF.Cube.With.OneExternalBufferAsync());

            var sut = GetSutFullyMocked();

            CallExecuteOnAsyncVoidTestContext(sut, filePaths);

            Assert.False(sut.IsCreating);
        }

        [Fact]
        public async Task ExecuteMustLoadGLTFDataForPackagingFromTheSuppliedFilePaths()
        {
            var filePaths = GetGLTFRelatedFilePaths(await GLTF.Cube.With.OneExternalBufferAsync());

            var glTFResolvingDataLoaderMock = new Mock<IGLTFResolvingDataLoader>();

            var sut = GetSutFullyMocked(glTFResolvingDataLoader: glTFResolvingDataLoaderMock.Object);

            CallExecuteOnAsyncVoidTestContext(sut, filePaths);

            glTFResolvingDataLoaderMock.Verify(
                dl => dl.LoadGLTFDataForPackagingAsync(filePaths, It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        [Fact]
        public async Task ExecuteMustLoadGLTFDataForPackagingWithCancelTokenProvidedByCanceller()
        {
            var filePaths = GetGLTFRelatedFilePaths(await GLTF.Cube.With.OneExternalBufferAsync());
            using var tokenSource = new CancellationTokenSource();

            var cancellerMock = new Mock<ICreateGraphicalAssetPackageFileCommandCanceller>();
            cancellerMock.Setup(c => c.GetCancellationToken()).Returns(tokenSource.Token);

            var glTFResolvingDataLoaderMock = new Mock<IGLTFResolvingDataLoader>();

            var sut = GetSutFullyMocked(
                commandCanceller: cancellerMock.Object,
                glTFResolvingDataLoader: glTFResolvingDataLoaderMock.Object
                );

            CallExecuteOnAsyncVoidTestContext(sut, filePaths);

            glTFResolvingDataLoaderMock.Verify(
                dl => dl.LoadGLTFDataForPackagingAsync(filePaths, tokenSource.Token),
                Times.Once
                );
        }

        [Fact]
        public async Task ExecuteMustCreatePackageFileFromLoadedData()
        {
            var testData = await GLTF.Cube.With.OneExternalBufferAsync();
            var filePaths = GetGLTFRelatedFilePaths(testData);
            var packagingData = testData.ToGLTFDataForPackaging();

            var glTFResolvingDataLoaderMock = new Mock<IGLTFResolvingDataLoader>();
            glTFResolvingDataLoaderMock.Setup(
                rdl => rdl.LoadGLTFDataForPackagingAsync(filePaths, It.IsAny<CancellationToken>())
                ).ReturnsAsync(packagingData);

            var packageFileCreatorMock = new Mock<IPackageFileCreator>();

            var sut = GetSutFullyMocked(
                glTFResolvingDataLoader: glTFResolvingDataLoaderMock.Object,
                packageFileCreator: packageFileCreatorMock.Object
                );

            CallExecuteOnAsyncVoidTestContext(sut, filePaths);

            packageFileCreatorMock.Verify(
                pfc => pfc.CreateGraphicalAssetPackageFileAsync(packagingData, It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        [Fact]
        public async Task ExecuteMustCreatePackageFileWithCancelTokenProvidedByCanceller()
        {
            var testData = await GLTF.Cube.With.OneExternalBufferAsync();
            var filePaths = GetGLTFRelatedFilePaths(testData);
            var packagingData = testData.ToGLTFDataForPackaging();
            using var tokenSource = new CancellationTokenSource();

            var cancellerMock = new Mock<ICreateGraphicalAssetPackageFileCommandCanceller>();
            cancellerMock.Setup(c => c.GetCancellationToken()).Returns(tokenSource.Token);

            var glTFResolvingDataLoaderMock = new Mock<IGLTFResolvingDataLoader>();
            glTFResolvingDataLoaderMock.Setup(
                rdl => rdl.LoadGLTFDataForPackagingAsync(filePaths, tokenSource.Token)
                ).ReturnsAsync(packagingData);

            var packageFileCreatorMock = new Mock<IPackageFileCreator>();

            var sut = GetSutFullyMocked(
                commandCanceller: cancellerMock.Object,
                glTFResolvingDataLoader: glTFResolvingDataLoaderMock.Object,
                packageFileCreator: packageFileCreatorMock.Object
                );

            CallExecuteOnAsyncVoidTestContext(sut, filePaths);

            packageFileCreatorMock.Verify(
                pfc => pfc.CreateGraphicalAssetPackageFileAsync(packagingData, tokenSource.Token),
                Times.Once
                );
        }

        [Fact]
        public async Task ExecuteMustNotifyLogExceptionAndResultInIsCreatingFalseWhenGetCancelTokenThrows()
        {
            var testData = await GLTF.Cube.With.OneExternalBufferAsync();
            var filePaths = GetGLTFRelatedFilePaths(testData);

            var exception = new Exception("Bad things happened.");

            var cancellerMock = new Mock<ICreateGraphicalAssetPackageFileCommandCanceller>();
            cancellerMock.Setup(c => c.GetCancellationToken()).Throws(exception);

            var loggerMock = new Mock<ILogger>();

            var userNotifierMock = new Mock<IUserNotifier>(MockBehavior.Strict);
            userNotifierMock.Setup(
                un => un.NotifyError(UserVisibleMessages.GraphicalAssetPackageFileCreationFailed)
                );

            var sut = GetSutFullyMocked(
                commandCanceller: cancellerMock.Object,
                userNotifier: userNotifierMock.Object,
                logger: loggerMock.Object
                );

            sut.PropertyChanged += OnPropertyChanged;

            try
            {
                CallExecuteOnAsyncVoidTestContext(sut, filePaths);

                userNotifierMock.Verify(
                    un => un.NotifyError(UserVisibleMessages.GraphicalAssetPackageFileCreationFailed), Times.Once
                    );

                loggerMock.Verify(
                    l => l.LogExceptionAsync(exception, It.IsAny<CancellationToken>()), Times.Once
                    );

                Assert.False(sut.IsCreating);
                Assert.Equal(2, raisedPropertyChangedArgs.Count);
                Assert.Equal(nameof(sut.IsCreating), raisedPropertyChangedArgs.Dequeue().PropertyName);
                Assert.Equal(nameof(sut.IsCreating), raisedPropertyChangedArgs.Dequeue().PropertyName);
            }
            finally
            {
                sut.PropertyChanged -= OnPropertyChanged;
            }
        }

        [Fact]
        public async Task ExecuteMustNotifyLogExceptionAndResultInIsCreatingFalseWhenLoadingDataForPackagingThrows()
        {
            var testData = await GLTF.Cube.With.OneExternalBufferAsync();
            var filePaths = GetGLTFRelatedFilePaths(testData);

            var exception = new Exception("Bad things happened.");

            var loggerMock = new Mock<ILogger>();

            var userNotifierMock = new Mock<IUserNotifier>(MockBehavior.Strict);
            userNotifierMock.Setup(
                un => un.NotifyError(UserVisibleMessages.GraphicalAssetPackageFileCreationFailed)
                );

            var glTFResolvingDataLoaderMock = new Mock<IGLTFResolvingDataLoader>();
            glTFResolvingDataLoaderMock.Setup(
                rdl => rdl.LoadGLTFDataForPackagingAsync(filePaths, It.IsAny<CancellationToken>())
                ).ThrowsAsync(exception);

            var sut = GetSutFullyMocked(
                glTFResolvingDataLoader: glTFResolvingDataLoaderMock.Object,
                userNotifier: userNotifierMock.Object,
                logger: loggerMock.Object
                );

            sut.PropertyChanged += OnPropertyChanged;

            try
            {
                CallExecuteOnAsyncVoidTestContext(sut, filePaths);

                userNotifierMock.Verify(
                    un => un.NotifyError(UserVisibleMessages.GraphicalAssetPackageFileCreationFailed), Times.Once
                    );

                loggerMock.Verify(
                    l => l.LogExceptionAsync(exception, It.IsAny<CancellationToken>()), Times.Once
                    );

                Assert.False(sut.IsCreating);
                Assert.Equal(2, raisedPropertyChangedArgs.Count);
                Assert.Equal(nameof(sut.IsCreating), raisedPropertyChangedArgs.Dequeue().PropertyName);
                Assert.Equal(nameof(sut.IsCreating), raisedPropertyChangedArgs.Dequeue().PropertyName);
            }
            finally
            {
                sut.PropertyChanged -= OnPropertyChanged;
            }
        }

        [Fact]
        public async Task ExecuteMustNotifyButNotLogOpCancelAndResultInIsCreatingFalseWhenCancellingLoadingDataForPackaging()
        {
            var testData = await GLTF.Cube.With.OneExternalBufferAsync();
            var filePaths = GetGLTFRelatedFilePaths(testData);

            var exception = new OperationCanceledException("Cancelled.");

            var loggerMock = new Mock<ILogger>();

            var userNotifierMock = new Mock<IUserNotifier>(MockBehavior.Strict);
            userNotifierMock.Setup(
                un => un.NotifyInformation(UserVisibleMessages.GraphicalAssetPackageFileCreationCancelled)
                );

            var glTFResolvingDataLoaderMock = new Mock<IGLTFResolvingDataLoader>();
            glTFResolvingDataLoaderMock.Setup(
                rdl => rdl.LoadGLTFDataForPackagingAsync(filePaths, It.IsAny<CancellationToken>())
                ).ThrowsAsync(exception);

            var sut = GetSutFullyMocked(
                glTFResolvingDataLoader: glTFResolvingDataLoaderMock.Object,
                userNotifier: userNotifierMock.Object,
                logger: loggerMock.Object
                );

            sut.PropertyChanged += OnPropertyChanged;

            try
            {
                CallExecuteOnAsyncVoidTestContext(sut, filePaths);

                userNotifierMock.Verify(
                    un => un.NotifyInformation(UserVisibleMessages.GraphicalAssetPackageFileCreationCancelled),
                    Times.Once
                    );

                loggerMock.Verify(
                    l => l.LogExceptionAsync(exception, It.IsAny<CancellationToken>()), Times.Never
                    );

                Assert.False(sut.IsCreating);
                Assert.Equal(2, raisedPropertyChangedArgs.Count);
                Assert.Equal(nameof(sut.IsCreating), raisedPropertyChangedArgs.Dequeue().PropertyName);
                Assert.Equal(nameof(sut.IsCreating), raisedPropertyChangedArgs.Dequeue().PropertyName);
            }
            finally
            {
                sut.PropertyChanged -= OnPropertyChanged;
            }
        }

        [Fact]
        public async Task ExecuteMustNotifyLogExceptionAndResultInIsCreatingFalseWhenPackageFileCreationThrows()
        {
            var testData = await GLTF.Cube.With.OneExternalBufferAsync();
            var filePaths = GetGLTFRelatedFilePaths(testData);
            var packagingData = testData.ToGLTFDataForPackaging();

            var exception = new Exception("Bad things happened.");

            var loggerMock = new Mock<ILogger>();

            var userNotifierMock = new Mock<IUserNotifier>(MockBehavior.Strict);
            userNotifierMock.Setup(
                un => un.NotifyError(UserVisibleMessages.GraphicalAssetPackageFileCreationFailed)
                );

            var glTFResolvingDataLoaderMock = new Mock<IGLTFResolvingDataLoader>();
            glTFResolvingDataLoaderMock.Setup(
                rdl => rdl.LoadGLTFDataForPackagingAsync(filePaths, It.IsAny<CancellationToken>())
                ).ReturnsAsync(packagingData);

            var packageFileCreatorMock = new Mock<IPackageFileCreator>();

            packageFileCreatorMock.Setup(
                pfc => pfc.CreateGraphicalAssetPackageFileAsync(packagingData, It.IsAny<CancellationToken>())
                ).ThrowsAsync(exception);

            var sut = GetSutFullyMocked(
                glTFResolvingDataLoader: glTFResolvingDataLoaderMock.Object,
                packageFileCreator: packageFileCreatorMock.Object,
                userNotifier: userNotifierMock.Object,
                logger: loggerMock.Object
                );

            sut.PropertyChanged += OnPropertyChanged;

            try
            {
                CallExecuteOnAsyncVoidTestContext(sut, filePaths);

                userNotifierMock.Verify(
                    un => un.NotifyError(UserVisibleMessages.GraphicalAssetPackageFileCreationFailed), Times.Once
                    );

                loggerMock.Verify(
                    l => l.LogExceptionAsync(exception, It.IsAny<CancellationToken>()), Times.Once
                    );

                Assert.False(sut.IsCreating);
                Assert.Equal(2, raisedPropertyChangedArgs.Count);
                Assert.Equal(nameof(sut.IsCreating), raisedPropertyChangedArgs.Dequeue().PropertyName);
                Assert.Equal(nameof(sut.IsCreating), raisedPropertyChangedArgs.Dequeue().PropertyName);
            }
            finally
            {
                sut.PropertyChanged -= OnPropertyChanged;
            }
        }

        [Fact]
        public async Task ExecuteMustNotifyButNotLogOpCancelAndResultInIsCreatingFalseWhenCancellingPackageFileCreation()
        {
            var testData = await GLTF.Cube.With.OneExternalBufferAsync();
            var filePaths = GetGLTFRelatedFilePaths(testData);
            var packagingData = testData.ToGLTFDataForPackaging();

            var exception = new OperationCanceledException("Cancelled.");

            var loggerMock = new Mock<ILogger>();

            var userNotifierMock = new Mock<IUserNotifier>(MockBehavior.Strict);
            userNotifierMock.Setup(
                un => un.NotifyInformation(UserVisibleMessages.GraphicalAssetPackageFileCreationCancelled)
                );

            var glTFResolvingDataLoaderMock = new Mock<IGLTFResolvingDataLoader>();
            glTFResolvingDataLoaderMock.Setup(
                rdl => rdl.LoadGLTFDataForPackagingAsync(filePaths, It.IsAny<CancellationToken>())
                ).ReturnsAsync(packagingData);

            var packageFileCreatorMock = new Mock<IPackageFileCreator>();

            packageFileCreatorMock.Setup(
                pfc => pfc.CreateGraphicalAssetPackageFileAsync(packagingData, It.IsAny<CancellationToken>())
                ).ThrowsAsync(exception);

            var sut = GetSutFullyMocked(
                glTFResolvingDataLoader: glTFResolvingDataLoaderMock.Object,
                packageFileCreator: packageFileCreatorMock.Object,
                userNotifier: userNotifierMock.Object,
                logger: loggerMock.Object
                );

            sut.PropertyChanged += OnPropertyChanged;

            try
            {
                CallExecuteOnAsyncVoidTestContext(sut, filePaths);

                userNotifierMock.Verify(
                    un => un.NotifyInformation(UserVisibleMessages.GraphicalAssetPackageFileCreationCancelled),
                    Times.Once
                    );

                loggerMock.Verify(
                    l => l.LogExceptionAsync(exception, It.IsAny<CancellationToken>()), Times.Never
                    );

                Assert.False(sut.IsCreating);
                Assert.Equal(2, raisedPropertyChangedArgs.Count);
                Assert.Equal(nameof(sut.IsCreating), raisedPropertyChangedArgs.Dequeue().PropertyName);
                Assert.Equal(nameof(sut.IsCreating), raisedPropertyChangedArgs.Dequeue().PropertyName);
            }
            finally
            {
                sut.PropertyChanged -= OnPropertyChanged;
            }
        }

        public static IEnumerable<object[]> ReadOnlyListsOfString()
        {
            yield return new object[] { new string[] { } };
            yield return new object[] { new string[] { "a string" } };
            yield return new object[] { new string[] { "a string", "and another one" } };
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            this.raisedPropertyChangedArgs.Enqueue(e);
        }

        private static CreateGraphicalAssetPackageFileCommand GetSutFullyMocked(
            ICreateGraphicalAssetPackageFileCommandCanceller commandCanceller = null,
            IGLTFResolvingDataLoader glTFResolvingDataLoader = null,
            IPackageFileCreator packageFileCreator = null,
            IUserNotifier userNotifier = null,
            ILogger logger = null
            )
        {
            return new CreateGraphicalAssetPackageFileCommand(
                commandCanceller ?? Mock.Of<ICreateGraphicalAssetPackageFileCommandCanceller>(),
                glTFResolvingDataLoader ?? Mock.Of<IGLTFResolvingDataLoader>(),
                packageFileCreator ?? Mock.Of<IPackageFileCreator>(),
                userNotifier ?? Mock.Of<IUserNotifier>(),
                logger ?? Mock.Of<ILogger>()
                );
        }

        private static IReadOnlyList<string> GetGLTFRelatedFilePaths(
            GLTFTestData testData
            )
        {
            var pathList = new List<string> { FileNameToFilePath(testData.GlTFFileName) };

            foreach (var externalBufferInformation in testData.ExternalBufferInformationCollection)
            {
                pathList.Add(FileNameToFilePath(externalBufferInformation.Name));
            }

            return pathList;

            string FileNameToFilePath(string fileName)
            {
                return Path.Combine("Drive:", "directory", fileName);
            }
        }

        private class FencedPackageFileCreator : IPackageFileCreator
        {
            private readonly ManualResetEventSlim fenceToWaitOn;
            private readonly ManualResetEventSlim fenceToSignalWhenStartingToWait;

            public FencedPackageFileCreator(
                ManualResetEventSlim fenceToWaitOn,
                ManualResetEventSlim fenceToSignalWhenStartingToWait
                )
            {
                this.fenceToWaitOn = fenceToWaitOn;
                this.fenceToSignalWhenStartingToWait = fenceToSignalWhenStartingToWait;
            }

            public async Task CreateGraphicalAssetPackageFileAsync(
                GLTFDataForPackaging glTFDataForPackaging,
                CancellationToken cancellationToken = default
                )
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
        }
    }
}
