using Excubo.Blazor.Canvas.Extensions;
using Excubo.Generators.Grouping;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Excubo.Blazor.Canvas.Contexts
{
    public partial class Context2D
    {
        /// <summary>
        /// <a href="https://developer.mozilla.org/en-US/docs/Web/API/CanvasRenderingContext2D#Fill_and_stroke_styles" />
        /// </summary>
        public partial struct _FillAndStrokeStyles : IContext2DWithoutGetters.I_FillAndStrokeStyles { }
        /// <summary>
        /// Color or style to use inside shapes. Default #000 (black).
        /// </summary>
        /// <param name="color">CSS color</param>
        /// <returns></returns>
        [Group(typeof(_JS), "fillStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask FillStyleAsync(string color) => SetAsync("fillStyle", color);
        /// <summary>
        /// Color or style to use inside shapes. Default #000 (black).
        /// </summary>
        /// <returns>current value</returns>
        [Group(typeof(_JS), "fillStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask<string> FillStyleAsync() => GetStringAsync("fillStyle");
        /// <summary>
        /// Color or style to use inside shapes.
        /// Sets the fill style with a linear gradient.
        /// </summary>
        [Group(typeof(_JS), "fillStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask FillStyleAsync(double x0, double y0, double x1, double y1, params (double Offset, string Color)[] color_stops)
            => SetGradientAsync("fillStyle", "Linear", color_stops, x0, y0, x1, y1);
        /// <summary>
        /// Color or style to use inside shapes.
        /// Sets the fill style with a radial gradient.
        /// </summary>
        [Group(typeof(_JS), "fillStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask FillStyleAsync(double x0, double y0, double r0, double x1, double y1, double r1, params (double Offset, string Color)[] color_stops)
            => SetGradientAsync("fillStyle", "Radial", color_stops, x0, y0, r0, x1, y1, r1);
        /// <summary>
        /// Color or style to use inside shapes.
        /// </summary>
        /// <param name="image"></param>
        /// <param name="repetition"></param>
        [Group(typeof(_JS), "fillStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask FillStyleAsync(string image, Repetition repetition) => InvokeEvalAsync(
            $"{ctx}.fillStyle = {ctx}.createPattern({image}, '{repetition.ToJsEnumValue()}');");
        /// <summary>
        /// Color or style to use for the lines around shapes. Default #000 (black).
        /// </summary>
        /// <param name="color">CSS color</param>
        /// <returns></returns>
        [Group(typeof(_JS), "strokeStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask StrokeStyleAsync(string color) => SetAsync("strokeStyle", color);
        /// <summary>
        /// Color or style to use inside shapes. Default #000 (black).
        /// </summary>
        /// <returns>current value</returns>
        [Group(typeof(_JS), "strokeStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask<string> StrokeStyleAsync() => GetStringAsync("strokeStyle");
        /// <summary>
        /// Color or style to use for the lines around shapes.
        /// Sets the fill style with a linear gradient.
        /// </summary>
        [Group(typeof(_JS), "strokeStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask StrokeStyleAsync(double x0, double y0, double x1, double y1, params (double Offset, string Color)[] color_stops)
            => SetGradientAsync("strokeStyle", "Linear", color_stops, x0, y0, x1, y1);
        /// <summary>
        /// Color or style to use for the lines around shapes.
        /// Sets the fill style with a radial gradient.
        /// </summary>
        [Group(typeof(_JS), "strokeStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask StrokeStyleAsync(double x0, double y0, double r0, double x1, double y1, double r1, params (double Offset, string Color)[] color_stops)
            => SetGradientAsync("strokeStyle", "Radial", color_stops, x0, y0, r0, x1, y1, r1);
        /// <summary>
        /// Color or style to use inside shapes.
        /// </summary>
        /// <param name="image"></param>
        /// <param name="repetition"></param>
        [Group(typeof(_JS), "strokeStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask StrokeStyleAsync(string image, Repetition repetition) => InvokeEvalAsync(
            $"{ctx}.strokeStyle = {ctx}.createPattern({image}, '{repetition.ToJsEnumValue()}');");

        private ValueTask SetGradientAsync(string style, string type, (double Offset, string Color)[] color_stops, params double[] coords) => InvokeEvalAsync(
            $"let gradient = {ctx}.create{type}Gradient({string.Join(", ", coords.Select(c => c.ToInvariantString()))});" +
            string.Join("", color_stops.Select(cs => $"gradient.addColorStop({cs.Offset.ToInvariantString()}, {JsonSerializer.Serialize(cs.Color)});")) +
            $"{ctx}.{style} = gradient;");
    }
    public partial class Batch2D
    {
        /// <summary>
        /// <a href="https://developer.mozilla.org/en-US/docs/Web/API/CanvasRenderingContext2D#Fill_and_stroke_styles" />
        /// </summary>
        public partial struct _FillAndStrokeStyles : IContext2DWithoutGetters.I_FillAndStrokeStyles { }
        /// <summary>
        /// Color or style to use inside shapes. Default #000 (black).
        /// </summary>
        /// <param name="color">CSS color</param>
        /// <returns></returns>
        [Group(typeof(_JS), "fillStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask FillStyleAsync(string color) => SetAsync("fillStyle", color);
        /// <summary>
        /// Color or style to use inside shapes.
        /// Sets the fill style with a linear gradient.
        /// </summary>
        [Group(typeof(_JS), "fillStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask FillStyleAsync(double x0, double y0, double x1, double y1, params (double Offset, string Color)[] color_stops)
            => GradientAsync("fillStyle", "L", color_stops, x0, y0, x1, y1);
        /// <summary>
        /// Color or style to use inside shapes.
        /// Sets the fill style with a radial gradient.
        /// </summary>
        [Group(typeof(_JS), "fillStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask FillStyleAsync(double x0, double y0, double r0, double x1, double y1, double r1, params (double Offset, string Color)[] color_stops)
            => GradientAsync("fillStyle", "R", color_stops, x0, y0, r0, x1, y1, r1);
        /// <summary>
        /// Color or style to use inside shapes.
        /// </summary>
        /// <param name="image"></param>
        /// <param name="repetition"></param>
        [Group(typeof(_JS), "fillStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask FillStyleAsync(string image, Repetition repetition) => PatternAsync("fillStyle", image, repetition.ToJsEnumValue());
        /// <summary>
        /// Color or style to use for the lines around shapes. Default #000 (black).
        /// </summary>
        /// <param name="color">CSS color</param>
        /// <returns></returns>
        [Group(typeof(_JS), "strokeStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask StrokeStyleAsync(string color) => SetAsync("strokeStyle", color);
        /// <summary>
        /// Color or style to use for the lines around shapes.
        /// Sets the fill style with a linear gradient.
        /// </summary>
        [Group(typeof(_JS), "strokeStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask StrokeStyleAsync(double x0, double y0, double x1, double y1, params (double Offset, string Color)[] color_stops)
            => GradientAsync("strokeStyle", "L", color_stops, x0, y0, x1, y1);
        /// <summary>
        /// Color or style to use for the lines around shapes.
        /// Sets the fill style with a radial gradient.
        /// </summary>
        [Group(typeof(_JS), "strokeStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask StrokeStyleAsync(double x0, double y0, double r0, double x1, double y1, double r1, params (double Offset, string Color)[] color_stops)
            => GradientAsync("strokeStyle", "R", color_stops, x0, y0, r0, x1, y1, r1);
        /// <summary>
        /// Color or style to use inside shapes.
        /// </summary>
        /// <param name="image"></param>
        /// <param name="repetition"></param>
        [Group(typeof(_JS), "strokeStyle"), Group(typeof(_FillAndStrokeStyles))]
        public ValueTask StrokeStyleAsync(string image, Repetition repetition) => PatternAsync("strokeStyle", image, repetition.ToJsEnumValue());
    }
}