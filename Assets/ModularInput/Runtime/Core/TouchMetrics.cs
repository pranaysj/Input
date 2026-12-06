using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// DPI-independent screen measurement helpers so gesture thresholds behave consistently
    /// across phones, tablets, and Editor game views.
    /// </summary>
    public static class TouchMetrics
    {
        public const float DefaultFallbackDpi = 160f;
        private const float CentimetersPerInch = 2.54f;

        public static float GetEffectiveDpi(float fallbackDpi = DefaultFallbackDpi)
        {
            float dpi = Screen.dpi;
            return dpi > 1f ? dpi : (fallbackDpi > 1f ? fallbackDpi : DefaultFallbackDpi);
        }

        public static float InchesToPixels(float inches, float dpi)
        {
            return inches * (dpi > 1f ? dpi : DefaultFallbackDpi);
        }

        public static float PixelsToInches(float pixels, float dpi)
        {
            float effectiveDpi = dpi > 1f ? dpi : DefaultFallbackDpi;
            return pixels / effectiveDpi;
        }

        public static float CentimetersToPixels(float centimeters, float dpi)
        {
            return InchesToPixels(centimeters / CentimetersPerInch, dpi);
        }

        public static Vector2 NormalizeScreenPosition(Vector2 screenPosition, float screenWidth, float screenHeight)
        {
            float nx = screenWidth > 0f ? Mathf.Clamp01(screenPosition.x / screenWidth) : 0f;
            float ny = screenHeight > 0f ? Mathf.Clamp01(screenPosition.y / screenHeight) : 0f;
            return new Vector2(nx, ny);
        }
    }
}

