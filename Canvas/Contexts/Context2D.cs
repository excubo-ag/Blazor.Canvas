using Excubo.Blazor.Canvas.Extensions;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Excubo.Blazor.Canvas.Contexts
{
    public partial class Context2D : Context, IContext2DWithoutGetters
    {
        /// <summary>
        /// If you are used to the javascript naming convention and want to use it in C# too, use context.<see cref="JS"/> instead of context.
        /// </summary>
        public partial struct _JS : IContext2DWithoutGetters.I_JS { }
        internal Context2D(string ctx, IJSRuntime js) : base(ctx, js) { }
        [Obsolete("Use the synchronous call CreateBatch instead")]
        public Task<Batch2D> CreateBatchAsync() => Task.FromResult(CreateBatch());
        public Batch2D CreateBatch() => new Batch2D(ctx, js);
    }
    public partial class Batch2D : IAsyncDisposable, IContext2DWithoutGetters
    {
        /// <summary>
        /// If you are used to the javascript naming convention and want to use it in C# too, use context.<see cref="JS"/> instead of context.
        /// </summary>
        public partial struct _JS : IContext2DWithoutGetters.I_JS { }
        private readonly List<Operation> operations = new();
        private readonly string ctx;
        private readonly IJSRuntime js;
        private bool disposed;

        public ValueTask DisposeAsync()
        {
            if (disposed)
            {
                return ValueTask.CompletedTask;
            }
            disposed = true;
            return js.InvokeVoidAsync("Excubo.Canvas.batch", ctx, operations.Optimize());
        }
        internal Batch2D(string ctx, IJSRuntime js)
        {
            this.ctx = ctx;
            this.js = js;
        }

        private ValueTask Add(OperationType type, string identifier, object value = null, object object1 = null, object object2 = null)
        {
            operations.Add(new Operation { Type = type, Identifier = identifier, Value = value, Object1 = object1, Object2 = object2 });
            return ValueTask.CompletedTask;
        }
        private ValueTask SetAsync(string identifier, object value) => Add(OperationType.Set, identifier, value);
        private ValueTask SetAsync(string identifier, DOMMatrix value)
            => value == null ? ValueTask.FromException(new ArgumentNullException(nameof(value))) : Add(OperationType.Set, identifier, value);
        private ValueTask SetAsync<TEnum>(string identifier, TEnum value) where TEnum : Enum => Add(OperationType.Set, identifier, value.ToJsEnumValue());
        private ValueTask InvokeOnCtxAsync(string identifier) => Add(OperationType.Invocation, identifier);
        private ValueTask InvokeOnCtxAsync<TEnum>(string identifier, TEnum value) where TEnum : Enum => Add(OperationType.Invocation, identifier, value.ToJsEnumValue());
        private ValueTask InvokeOnCtxAsync(string identifier, params object[] values) => Add(OperationType.Invocation, identifier, values);
        private ValueTask InvokeEvalAsync(string identifier, string @object, params object[] values) => Add(OperationType.Complex, identifier, values, @object);
        private ValueTask InvokeEvalAsync2(string identifier, string object1, string object2, params object[] values) => Add(OperationType.Complex, identifier, values, object1, object2);
        private ValueTask GradientAsync(string identifier, string kind, (double Offset, string Color)[] color_stops, params double[] values)
            => Add(OperationType.GradientOrPattern, identifier, values, kind, color_stops.Select(cs => new { cs.Offset, cs.Color }).ToArray());
        private ValueTask PatternAsync(string identifier, string image, string value)
            => Add(OperationType.GradientOrPattern, identifier, value, "P", image);
    }
}