using Excubo.Blazor.Canvas.Contexts;
using Excubo.Blazor.Canvas.Extensions;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Excubo.Blazor.Canvas
{
    public static class CanvasHelper
    {
        private static string CanvasSelector(ElementReference canvas) => $"document.querySelector('[_bl_{canvas.Id}=\"\"]')";

        public static ValueTask<string> ToDataURLAsync(this IJSRuntime js, ElementReference canvas, string type = "image/png", double? encoderOptions = null)
        {
            var get = $"{CanvasSelector(canvas)}.toDataURL({JsonSerializer.Serialize(type)}{(encoderOptions == null ? "" : ", " + encoderOptions.Value.ToInvariantString())})";
            return js.InvokeAsync<string>("eval", get);
        }
        /// <summary>
        /// Creates a callback for getting a Blob from a given canvas.
        /// </summary>
        /// <param name="js">The JS runtime, usually injected into a component.</param>
        /// <param name="canvas">An ElementReference to the &lt;canvas&gt; tag in a component.</param>
        /// <param name="callback">Action that should be executed once the callback is invoked.</param>
        /// <param name="type">The type of image format for the Blob.</param>
        /// <param name="quality">Quality of the Blob given to the callback in the range between 0 and 1.</param>
        /// <returns></returns>
        public static Task ToBlobAsync(this IJSRuntime js, ElementReference canvas, Action<Blob> callback, string type = "image/png", double? quality = null)
            => js.ToBlobAsync(canvas, callback == null ? null : blob => { callback(blob); return Task.CompletedTask; }, type, quality);
        /// <summary>
        /// Creates a callback for getting a Blob from a given canvas.
        /// </summary>
        /// <param name="js">The JS runtime, usually injected into a component.</param>
        /// <param name="canvas">An ElementReference to the &lt;canvas&gt; tag in a component.</param>
        /// <param name="callback">Action that should be executed once the callback is invoked.</param>
        /// <param name="type">The type of image format for the Blob.</param>
        /// <param name="quality">Quality of the Blob given to the callback in the range between 0 and 1.</param>
        /// <returns></returns>
        public static async Task ToBlobAsync(this IJSRuntime js, ElementReference canvas, Func<Blob, Task> callback, string type = "image/png", double? quality = null)
        {
            ArgumentNullException.ThrowIfNull(callback);
            if (js is not IJSInProcessRuntime)
            {
                throw new PlatformNotSupportedException("ToBlobAsync is not supported for Blazor Server");
            }
            var qualityArg = quality == null ? "" : ", " + quality.Value.ToInvariantString();
            var blobCallback = new BlobTaskCallback(callback);
            try
            {
                await using var jsRunner = await js.InvokeAsync<IJSObjectReference>(
                    "eval",
                    $"({{ run: (cb) => {CanvasSelector(canvas)}.toBlob((blob) => cb.invokeMethodAsync('Callback', blob ? DotNet.createJSObjectReference(blob) : null), {JsonSerializer.Serialize(type)}{qualityArg}) }})");
                await jsRunner.InvokeVoidAsync("run", blobCallback.objRef);
            }
            catch
            {
                blobCallback.Dispose();
                throw;
            }
        }
        /// <summary>
        /// Returns a 2D context for a given canvas.
        /// </summary>
        /// <param name="js">The JS runtime, usually injected into a component.</param>
        /// <param name="canvas">An ElementReference to the &lt;canvas&gt; tag in a component.</param>
        public static async Task<Context2D> GetContext2DAsync(this IJSRuntime js, ElementReference canvas, bool alpha = true, bool desynchronized = false)
        {
            await LoadExcuboCanvasCodeAsync(js);
            if (string.IsNullOrEmpty(canvas.Id))
            {
                throw new InvalidOperationException("Canvas ElementReference has not been initialized yet.");
            }
            return await CreateContext2DAsync(js, CanvasSelector(canvas), alpha, desynchronized);
        }
        /// <summary>
        /// Returns a 2D context for a given canvas.
        /// </summary>
        /// <param name="js">The JS runtime, usually injected into a component.</param>
        /// <param name="js_canvas_object_reference">The variable name of the canvas, e.g. window.myOffscreenCanvas</param>
        public static async Task<Context2D> GetContext2DAsync(this IJSRuntime js, string js_canvas_object_reference, bool alpha = true, bool desynchronized = false)
        {
            await LoadExcuboCanvasCodeAsync(js);
            return await CreateContext2DAsync(js, js_canvas_object_reference, alpha, desynchronized);
        }
        [Obsolete("Sorry, not yet implemented")]
        public static Task<ContextImageBitmapRendering> GetContextImageBitmapRenderingAsync(this IJSRuntime js, ElementReference canvas)
            => Task.FromException<ContextImageBitmapRendering>(new NotImplementedException("Sorry, not yet implemented"));
        [Obsolete("Sorry, not yet implemented")]
        public static Task<ContextWebGL> GetContextWebGLAsync(this IJSRuntime js, ElementReference canvas,
            bool alpha = true, bool desynchronized = false, bool antialias = false, bool depth = false, bool fail_if_major_performance_caveat = false,
            PowerPreference power_preference = PowerPreference.Default, bool premultiplied_alpha = false, bool preserve_drawing_buffer = false, bool stencil = false)
            => Task.FromException<ContextWebGL>(new NotImplementedException("Sorry, not yet implemented"));
        [Obsolete("Sorry, not yet implemented")]
        public static Task<ContextWebGL2> GetContextWebGL2Async(this IJSRuntime js, ElementReference canvas)
            => Task.FromException<ContextWebGL2>(new NotImplementedException("Sorry, not yet implemented"));
        private static async Task<Context2D> CreateContext2DAsync(IJSRuntime js, string canvas_reference, bool alpha, bool desynchronized)
        {
            var context_id = "ctx_" + Guid.NewGuid().ToString().Replace('-', '_');
            var arguments = $"{{ alpha: {alpha.ToString().ToLowerInvariant()}, desynchronized: {desynchronized.ToString().ToLowerInvariant()} }}";
            await js.InvokeVoidAsync("eval", $"window.{context_id} = {canvas_reference}.getContext('2d', {arguments})");
            return new Context2D(context_id, js);
        }
        private static ValueTask LoadExcuboCanvasCodeAsync(IJSRuntime js)
            => js.InvokeVoidAsync("eval", "window.Excubo=window.Excubo||{};window.Excubo.Canvas=window.Excubo.Canvas||{measureText:(n,t)=>{n=window[n];const i=n.measureText(t);return Object.fromEntries(Object.entries(Object.getOwnPropertyDescriptors(TextMetrics.prototype)).filter(([,n])=>typeof n.get=='function').map(([n])=>[n,i[n]]))},batch:(n,t)=>{n=window[n];const d=n=>n.split('.').reduce((n,t)=>n[t],window),a=n=>n==undefined?[]:Array.isArray(n)?n:[n];for(const i of t)switch(i.t){case'S':n[i.i]=i.i=='currentTransform'?DOMMatrix.fromMatrix(i.v):i.v;break;case'G':if(i.o1=='P')n[i.i]=n.createPattern(d(i.o2),i.v);else{const t=n[`create${i.o1=='L'?'Linear':'Radial'}Gradient`](...i.v);for(const n of i.o2)t.addColorStop(n.offset,n.color);n[i.i]=t}break;case'I':for(const t of i.b?i.v:[i.v])n[i.i](...a(t));break;case'C':for(let t=0,r=i.b?i.o1.length:1;t<r;t++){const r=i.b?i.o1[t]:i.o1,u=i.b?i.o2[t]:i.o2,f=i.b?i.v[t]:i.v,o=u==undefined?[d(r)]:[d(r),d(u)];n[i.i](...o,...a(f))}}}};");
    }
}