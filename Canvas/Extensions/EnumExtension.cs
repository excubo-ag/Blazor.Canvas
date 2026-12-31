using System;

namespace Excubo.Blazor.Canvas.Extensions
{
    internal static class EnumExtension
    {
        public static string ToJsEnumValue<TEnum>(this TEnum value) where TEnum : Enum => value switch
        {
            PowerPreference.HighPerformance => "high-performance",
            PowerPreference.LowPower => "low-power",
            _ => (Enum.GetName(typeof(TEnum), value) ?? throw new ArgumentOutOfRangeException(nameof(value), value, null)).ToLowerInvariant().Replace('_', '-')
        };
    }
}