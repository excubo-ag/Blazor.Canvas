using Excubo.Blazor.Canvas.Extensions;
using Microsoft.JSInterop;
using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Excubo.Blazor.Canvas.Contexts;

public class Context : IAsyncDisposable
{
    protected readonly string ctx;
    protected readonly IJSRuntime js;
    public Context(string ctx, IJSRuntime js) => (this.ctx, this.js) = (ctx, js);
    protected ValueTask InvokeOnCtxAsync(string method_name, params object[] parameters) => js.InvokeVoidAsync(ctx + "." + method_name, parameters);
    protected ValueTask<T> InvokeOnCtxAsync<T>(string method_name, params object[] parameters) => js.InvokeAsync<T>(ctx + "." + method_name, parameters);
    protected ValueTask InvokeEvalAsync(string calculation) => js.InvokeVoidAsync("eval", $"{calculation}");
    protected ValueTask<T> InvokeEvalAsync<T>(string calculation) => js.InvokeAsync<T>("eval", $"{calculation}");
    private ValueTask InvokeEvalAsync(string field, string calculation) => js.InvokeVoidAsync("eval", $"{ctx}.{field} = {calculation}");
    protected ValueTask SetAsync(string field, string value) => InvokeEvalAsync(field, JsonSerializer.Serialize(value));
    protected ValueTask SetAsync(string field, bool value) => InvokeEvalAsync(field, value.ToString().ToLowerInvariant());
    protected ValueTask SetAsync(string field, double value) => InvokeEvalAsync(field, value.ToInvariantString());
    protected ValueTask SetAsync(string field, DOMMatrix value) => value == null ? throw new ArgumentNullException(nameof(value)) : InvokeEvalAsync(field, $"DOMMatrix.fromMatrix({JsonSerializer.Serialize(value)})");
    protected ValueTask SetAsync<TEnum>(string field, TEnum value) where TEnum : Enum => SetAsync(field, value.ToJsEnumValue());
    protected ValueTask<string> GetStringAsync(string field) => GetObjectAsync<string>(field);
    protected ValueTask<bool> GetBoolAsync(string field) => GetObjectAsync<bool>(field);
    protected ValueTask<double> GetDoubleAsync(string field) => GetObjectAsync<double>(field);
    protected ValueTask<T> GetObjectAsync<T>(string field) => js.InvokeAsync<T>("eval", ctx + "." + field);
    protected async ValueTask<TEnum> GetAsync<TEnum>(string field) where TEnum : Enum
    {
        var value = await GetStringAsync(field);
        return Enum.GetValues(typeof(TEnum)).Cast<TEnum>().FirstOrDefault(v => v.ToJsEnumValue() == value);
    }
    public ValueTask DisposeAsync() => js.InvokeVoidAsync("eval", $"delete window.{ctx}");
}

public partial class ContextImageBitmapRendering : Context
{
    internal ContextImageBitmapRendering(string ctx, IJSRuntime js) : base(ctx, js) { }
}
public class ContextWebGL(string ctx, IJSRuntime js) : Context(ctx, js);
public class ContextWebGL2(string ctx, IJSRuntime js) : Context(ctx, js);
