namespace Excubo.Blazor.Canvas;

public enum CompositeOperation
{
    Source_Over,
    Source_In,
    Source_Out,
    Source_Atop,
    Destination_Over,
    Destination_In,
    Destination_Out,
    Destination_Atop,
    Lighter,
    Copy,
    Xor,
    Multiply,
    Screen,
    Overlay,
    Darken,
    Lighten,
    Color_Dodge,
    Color_Burn,
    Hard_Light,
    Soft_Light,
    Difference,
    Exclusion,
    Hue,
    Saturation,
    Color,
    Luminosity
}

public enum Direction { LtR, RtL, Inherit }
public enum FillRule { NonZero, EvenOdd }
public enum ImageSmoothingQuality { Low, Medium, High }
public enum LineCap { Butt, Round, Square }
public enum LineJoin { Bevel, Round, Miter }
public enum PowerPreference { Default, HighPerformance, LowPower }
public enum Repetition { Repeat, Repeat_X, Repeat_Y, No_Repeat }
public enum TextAlign { Left, Right, Center, Start, End }
public enum TextBaseLine { Top, Hanging, Middle, Alphabetic, Ideographic, Bottom }
