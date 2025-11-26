using System.Windows.Input;
using System.Runtime.ExceptionServices;

namespace GraphicalAssetPackager.Tests.Auxiliary
{
    public abstract class AsyncVoidCommandTests : IDisposable
    {
        private readonly SynchronizationContext preTestContext;
        private readonly AsyncVoidCommandExecuteContext asyncVoidExecuteContext;

        protected Exception latestExceptionThrowOnAsyncVoidExecuteContext;

        public AsyncVoidCommandTests()
        {
            preTestContext = SynchronizationContext.Current;
            asyncVoidExecuteContext = new AsyncVoidCommandExecuteContext();
            latestExceptionThrowOnAsyncVoidExecuteContext = null;
            asyncVoidExecuteContext.ExceptionThrown += OnExceptionThrown;
        }

        public virtual void Dispose()
        {
            SynchronizationContext.SetSynchronizationContext(preTestContext);
            asyncVoidExecuteContext.ExceptionThrown -= OnExceptionThrown;
            asyncVoidExecuteContext.Dispose();
        }

        protected void CallExecuteOnAsyncVoidTestContext(
            ICommand sut,
            object parameter,
            bool assertNoExceptionThrown = true
            )
        {
            SynchronizationContext.SetSynchronizationContext(asyncVoidExecuteContext);

            sut.Execute(parameter);

            asyncVoidExecuteContext.AwaitCompletion();

            if (assertNoExceptionThrown)
            {
                Assert.Null(latestExceptionThrowOnAsyncVoidExecuteContext);
            }
        }

        private void OnExceptionThrown(object sender, Exception e)
        {
            latestExceptionThrowOnAsyncVoidExecuteContext = e;
        }

        private class AsyncVoidCommandExecuteContext : SynchronizationContext, IDisposable
        {
            private readonly ManualResetEventSlim fence;

            public AsyncVoidCommandExecuteContext()
            {
                fence = new ManualResetEventSlim(false);
            }

            public event EventHandler<Exception> ExceptionThrown;

            public override void Post(SendOrPostCallback d, object state)
            {
                var exceptionDispatchInformation = state as ExceptionDispatchInfo;
                if (exceptionDispatchInformation != null)
                {
                    this.ExceptionThrown?
                        .Invoke(this, exceptionDispatchInformation.SourceException);
                }

                base.Post(d, state);
            }

            public override void OperationCompleted()
            {
                fence.Set();
            }

            public void AwaitCompletion()
            {
                fence.Wait();
            }

            public void Dispose()
            {
                fence.Dispose();
            }
        }
    }
}
