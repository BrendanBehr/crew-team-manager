using MudBlazor;
using MudBlazor.Utilities;

namespace CrewTeamManagerV2.Services
{
    public class TeamColorService
    {
        public static MudColor GetTeamColor(string? colorName)
        {
            if (string.IsNullOrEmpty(colorName))
                return new MudColor(Colors.Blue.Default);

            var hexColor = ColorNameToHex(colorName);
            return new MudColor(hexColor);
        }

        public static string ColorNameToHex(string colorName)
        {
            return colorName.ToUpper() switch
            {
                "RED" => "#DC143C",
                "BLUE" => "#1E90FF",
                "GREEN" => "#228B22",
                "YELLOW" => "#FFD700",
                "PURPLE" => "#800080",
                "ORANGE" => "#FF8C00",
                "BLACK" => "#000000",
                "WHITE" => "#FFFFFF",
                "CRIMSON" => "#DC143C",
                "NAVY" => "#000080",
                "GOLD" => "#FFD700",
                "SILVER" => "#C0C0C0",
                _ => colorName.StartsWith("#") ? colorName : $"#{colorName}"
            };
        }

        // Team color background with whichever of black or white text is easier to read on it
        public static string GetButtonStyle(string? colorName)
        {
            // Matches the sidebar when the team has no color
            var hexColor = string.IsNullOrEmpty(colorName) ? "#052767" : ColorNameToHex(colorName);

            var textColor = "#FFFFFF";
            if (hexColor.Length == 7 && int.TryParse(hexColor[1..], System.Globalization.NumberStyles.HexNumber, null, out var rgb))
            {
                var brightness = (299 * ((rgb >> 16) & 0xFF) + 587 * ((rgb >> 8) & 0xFF) + 114 * (rgb & 0xFF)) / 1000;
                if (brightness > 150)
                    textColor = "#000000";
            }

            return $"background-color: {hexColor}; color: {textColor};";
        }

        public static Color GetMudBlazorColor(string? colorName)
        {
            if (string.IsNullOrEmpty(colorName))
                return Color.Primary;

            return colorName.ToUpper() switch
            {
                "RED" or "CRIMSON" => Color.Error,
                "BLUE" or "NAVY" => Color.Primary,
                "GREEN" => Color.Success,
                "YELLOW" or "GOLD" => Color.Warning,
                "PURPLE" => Color.Secondary,
                "ORANGE" => Color.Warning,
                "BLACK" => Color.Dark,
                "WHITE" => Color.Default,
                _ => Color.Primary
            };
        }

        public static string GetComplementaryColor(string hexColor)
        {
            // Remove # if present
            hexColor = hexColor.TrimStart('#');

            if (hexColor.Length != 6)
                return "#F5F5F5"; // Default light gray

            int r = int.Parse(hexColor[0..2], System.Globalization.NumberStyles.HexNumber);
            int g = int.Parse(hexColor[2..4], System.Globalization.NumberStyles.HexNumber);
            int b = int.Parse(hexColor[4..6], System.Globalization.NumberStyles.HexNumber);

            // Convert RGB to HSL
            float rf = r / 255f;
            float gf = g / 255f;
            float bf = b / 255f;

            float max = Math.Max(rf, Math.Max(gf, bf));
            float min = Math.Min(rf, Math.Min(gf, bf));
            float h = 0, s = 0, l = (max + min) / 2f;

            if (max != min)
            {
                float d = max - min;
                s = l > 0.5 ? d / (2 - max - min) : d / (max + min);

                if (max == rf)
                    h = (gf - bf) / d + (gf < bf ? 6 : 0);
                else if (max == gf)
                    h = (bf - rf) / d + 2;
                else
                    h = (rf - gf) / d + 4;

                h /= 6;
            }

            // Adjust to complementary hue (180 degrees opposite)
            h = (h + 0.5f) % 1f;

            // Make it a soft/pastel version - increase lightness and decrease saturation
            l = Math.Min(0.85f, l + 0.25f); // Lighten
            s = Math.Max(0.1f, s * 0.4f); // Desaturate

            // Convert back to RGB
            float q = l < 0.5 ? l * (1 + s) : l + s - l * s;
            float p = 2 * l - q;

            float HueToRgb(float p, float q, float t)
            {
                if (t < 0) t += 1;
                if (t > 1) t -= 1;
                if (t < 1 / 6) return p + (q - p) * 6 * t;
                if (t < 1 / 2) return q;
                if (t < 2 / 3) return p + (q - p) * (2 / 3 - t) * 6;
                return p;
            }

            r = (int)(HueToRgb(p, q, h + 1 / 3f) * 255);
            g = (int)(HueToRgb(p, q, h) * 255);
            b = (int)(HueToRgb(p, q, h - 1 / 3f) * 255);

            return $"#{r:X2}{g:X2}{b:X2}";
        }

        public static string GetSoftVariant(string hexColor)
        {
            // Creates a lighter, desaturated version of the color for backgrounds
            hexColor = hexColor.TrimStart('#');

            if (hexColor.Length != 6)
                return "#F5F5F5";

            int r = int.Parse(hexColor[0..2], System.Globalization.NumberStyles.HexNumber);
            int g = int.Parse(hexColor[2..4], System.Globalization.NumberStyles.HexNumber);
            int b = int.Parse(hexColor[4..6], System.Globalization.NumberStyles.HexNumber);

            // Blend with white (80% color, 20% white) to create a soft variant
            r = (int)(r * 0.2 + 255 * 0.8);
            g = (int)(g * 0.2 + 255 * 0.8);
            b = (int)(b * 0.2 + 255 * 0.8);

            return $"#{r:X2}{g:X2}{b:X2}";
        }
    }
}
