using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace Excubo.Blazor.Canvas
{
    internal class BlobTaskCallback : IDisposable
    {
        private readonly Func<Blob, Task> callback;
        public DotNetObjectReference<BlobTaskCallback> objRef { get; }

        public BlobTaskCallback(Func<Blob, Task> callback)
        {
            ArgumentNullException.ThrowIfNull(callback);
            this.callback = callback;
            objRef = DotNetObjectReference.Create(this);
        }

        public void Dispose() => objRef.Dispose();

        [JSInvokable("Callback")]
        public async Task InvokeCallback(IJSObjectReference jSBlob)
        {
            try
            {
                await callback(jSBlob == null ? null : new Blob(jSBlob));
            }
            finally
            {
                Dispose();
            }
        }
    }
}
