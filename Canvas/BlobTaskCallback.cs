using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace Excubo.Blazor.Canvas
{
    internal class BlobTaskCallback : IDisposable
    {
        private Func<Blob, Task> callback { get; set; }

        public BlobTaskCallback(Func<Blob, Task> callback)
        {
            ArgumentNullException.ThrowIfNull(callback);
            this.callback = callback;
            objRef = DotNetObjectReference.Create(this);
        }

        public DotNetObjectReference<BlobTaskCallback> objRef { get; init; }

        public void Dispose()
        {
            objRef.Dispose();
        }

        [JSInvokable("Callback")]
        public async Task InvokeCallback(IJSObjectReference jSBlob)
        {
            try
            {
                var blob = jSBlob == null ? null : new Blob(jSBlob);
                await callback.Invoke(blob);
            }
            finally
            {
                Dispose();
            }
        }
    }
}
