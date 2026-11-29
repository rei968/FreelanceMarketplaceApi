using System.Globalization;

namespace FreelanceMarketplaceApi.Services;

public class ColorConverter
{
    private const double LuminanceRedWeight = 0.2126;
    private const double LuminanceGreenWeight = 0.7152;
    private const double LuminanceBlueWeight = 0.0722;
    private const double DarkThreshold = 128.0;

    
    public string ToHex(int r, int g, int b)
    {
        ValidateRgbComponent(r, nameof(r));
        ValidateRgbComponent(g, nameof(g));
        ValidateRgbComponent(b, nameof(b));

        return $"#{r:X2}{g:X2}{b:X2}";
    }

  
    public (int R, int G, int B) ToRgb(string hex)
    {
        ArgumentNullException.ThrowIfNull(hex);

        var clean = hex.Trim();
        if (clean.StartsWith('#'))
        {
            clean = clean[1..];
        }

        if (clean.Length == 3)
        {
            clean = $"{clean[0]}{clean[0]}{clean[1]}{clean[1]}{clean[2]}{clean[2]}";
        }

        if (clean.Length != 6)
        {
            throw new FormatException($"Невалідний формат HEX рядка '{hex}'. Очікується 3 або 6 шістнадцяткових символів.");
        }

        if (!int.TryParse(clean[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int r) ||
            !int.TryParse(clean[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int g) ||
            !int.TryParse(clean[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int b))
        {
            throw new FormatException($"Рядок '{hex}' містить нешістнадцяткові символи.");
        }

        return (r, g, b);
    }

   
    public double CalculateLuminance(int r, int g, int b)
    {
        ValidateRgbComponent(r, nameof(r));
        ValidateRgbComponent(g, nameof(g));
        ValidateRgbComponent(b, nameof(b));

        return (LuminanceRedWeight * r) + (LuminanceGreenWeight * g) + (LuminanceBlueWeight * b);
    }

   
    public bool IsDarkColor(int r, int g, int b)
    {
        return CalculateLuminance(r, g, b) < DarkThreshold;
    }

    private static void ValidateRgbComponent(int value, string paramName)
    {
        if (value < 0 || value > 255)
        {
            throw new ArgumentOutOfRangeException(paramName, "Колірний компонент має бути в діапазоні від 0 до 255.");
        }
    }
}
