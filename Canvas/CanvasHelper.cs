using Excubo.Blazor.Canvas.Contexts;
using Excubo.Blazor.Canvas.Extensions;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Excubo.Blazor.Canvas;

public static class CanvasHelper
{
    private static string CanvasSelector(ElementReference canvas) => $"document.querySelector('[_bl_{canvas.Id}=\"\"]')";
    public static ValueTask<string> ToDataURLAsync(this IJSRuntime js, ElementReference canvas, string type = "image/png", double? encoderOptions = null)
        => js.InvokeAsync<string>("eval", $"{CanvasSelector(canvas)}.toDataURL({JsonSerializer.Serialize(type)}{(encoderOptions == null ? "" : ", " + encoderOptions.Value.ToInvariantString())})");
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
    private static ValueTask LoadExcuboCanvasCodeAsync(IJSRuntime js) => js.InvokeVoidAsync("eval", """
        window.Excubo = window.Excubo || {};
        window.Excubo.Canvas = window.Excubo.Canvas || {
            measureText: (ctx, text) => {
                ctx = window[ctx];
                const m = ctx.measureText(text);
                return Object.fromEntries(Object.entries(Object.getOwnPropertyDescriptors(TextMetrics.prototype)).filter(([, d]) => typeof d.get === 'function').map(([k]) => [k, m[k]]));
            },
            batch: (ctx, ops) => {
                ctx = window[ctx];
                const d = (e) => e.split('.').reduce((o, part) => o[part], window);
                const args = (v) => v == undefined ? [] : Array.isArray(v) ? v : [v];
                for (const op of ops) {
                    switch (op.t) {
                        case 'S':
                            ctx[op.i] = op.i == 'currentTransform' ? DOMMatrix.fromMatrix(op.v) : op.v;
                            break;
                        case 'G':
                            if (op.o1 == 'P') {
                                ctx[op.i] = ctx.createPattern(d(op.o2), op.v);
                            } else {
                                const g = ctx[`create${op.o1 == 'L' ? 'Linear' : 'Radial'}Gradient`](...op.v);
                                for (const cs of op.o2) g.addColorStop(cs.offset, cs.color);
                                ctx[op.i] = g;
                            }
                            break;
                        case 'I':
                            for (const v of (op.b ? op.v : [op.v])) ctx[op.i](...args(v));
                            break;
                        case 'C':
                            for (let i = 0, n = op.b ? op.o1.length : 1; i < n; i++) {
                                const [o1, o2, v] = op.b ? [op.o1[i], op.o2[i], op.v[i]] : [op.o1, op.o2, op.v];
                                ctx[op.i](...(o2 == undefined ? [d(o1)] : [d(o1), d(o2)]), ...args(v));
                            }
                            break;
                    }
                }
            }
        };
        """);
}

internal sealed class BlobTaskCallback : IDisposable
{
    private readonly Func<Blob, Task> callback;
    public DotNetObjectReference<BlobTaskCallback> objRef { get; }
    public BlobTaskCallback(Func<Blob, Task> callback)
    {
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
