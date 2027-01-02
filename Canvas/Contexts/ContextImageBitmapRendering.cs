using Microsoft.JSInterop;

namespace Excubo.Blazor.Canvas.Contexts
{
    public partial class ContextImageBitmapRendering : Context
    {
        internal ContextImageBitmapRendering(string ctx, IJSRuntime js) : base(ctx, js) { }
    }
}