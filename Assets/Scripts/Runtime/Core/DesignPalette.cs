using UnityEngine;

namespace JoyChick95
{
    /// <summary>Canonical DESIGN.md 16-bit palette (strictly avoids pure #000000 and #FFFFFF).</summary>
    public static class DesignPalette
    {
        public static readonly Color Ink = Hex("#211314");
        public static readonly Color Espresso = Hex("#2A1D1B");
        public static readonly Color Subpanel = Hex("#221615");
        public static readonly Color Card = Hex("#3B2622");
        public static readonly Color Gold = Hex("#F2A93B");
        public static readonly Color GoldDark = Hex("#C97B22");
        public static readonly Color Red = Hex("#C93B2B");
        public static readonly Color RedDark = Hex("#8E2220");
        public static readonly Color Mint = Hex("#47A89A");
        public static readonly Color MintDark = Hex("#2D756B");
        public static readonly Color Cream = Hex("#FFF6E5");
        public static readonly Color CreamDim = Hex("#E6D2B5");
        public static readonly Color Muted = Hex("#9E8D7B");
        public static readonly Color Locked = Hex("#262123");
        public static readonly Color LeafGreen = Hex("#4D9E63");

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            return c;
        }
    }
}
