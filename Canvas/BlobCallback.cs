using Microsoft.JSInterop;
using System;

namespace Excubo.Blazor.Canvas
{
    internal class BlobCallback : IDisposable
    {
        private Action<Blob> callback { get; set; }

        public BlobCallback(Action<Blob> callback)
        {
            ArgumentNullException.ThrowIfNull(callback);
            this.callback = callback;
            objRef = DotNetObjectReference.Create(this);
        }

        public DotNetObjectReference<BlobCallback> objRef { get; init; }

        public void Dispose()
        {
            objRef.Dispose();
        }

        [JSInvokable("Callback")]
        public void InvokeCallback(IJSObjectReference jSBlob)
        {
            try
            {
                var blob = jSBlob == null ? null : new Blob(jSBlob);
                callback.Invoke(blob);
            }
            finally
            {
                Dispose();
            }
        }
    }
}
