using System.Globalization;

namespace FreelanceMarketplaceApi.Services;

/// <summary>
/// Сервіс конвертації та обробки кольорів HEX <-> RGB (ЛР5, Завдання 3, Варіант 1: TDD).
/// Реалізовано за повним циклом Red -> Green -> Refactor.
/// </summary>
public class ColorConverter
{
    private const double LuminanceRedWeight = 0.2126;
    private const double LuminanceGreenWeight = 0.7152;
    private const double LuminanceBlueWeight = 0.0722;
    private const double DarkThreshold = 128.0;

    /// <summary>
    /// Конвертує RGB значення (0..255) у рядок HEX вигляду "#RRGGBB".
    /// </summary>
    public string ToHex(int r, int g, int b)
    {
        ValidateRgbComponent(r, nameof(r));
        ValidateRgbComponent(g, nameof(g));
        ValidateRgbComponent(b, nameof(b));

        return $"#{r:X2}{g:X2}{b:X2}";
    }

    /// <summary>
    /// Конвертує HEX рядок ("#RRGGBB", "RRGGBB", "#RGB") у кортеж (R, G, B).
    /// </summary>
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

    /// <summary>
    /// Обчислює відносну яскравість кольору за стандартом W3C (0.0..255.0).
    /// </summary>
    public double CalculateLuminance(int r, int g, int b)
    {
        ValidateRgbComponent(r, nameof(r));
        ValidateRgbComponent(g, nameof(g));
        ValidateRgbComponent(b, nameof(b));

        return (LuminanceRedWeight * r) + (LuminanceGreenWeight * g) + (LuminanceBlueWeight * b);
    }

    /// <summary>
    /// Визначає, чи є колір темним (яскравість < 128.0).
    /// </summary>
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
