using System.Drawing;

namespace BankSystemWinForms.UI
{
    /// <summary>
    /// Single place that defines the app's look & feel so every screen stays consistent.
    /// </summary>
    public static class Theme
    {
        // Palette
        public static readonly Color Sidebar = ColorTranslator.FromHtml("#1F2937");
        public static readonly Color SidebarHover = ColorTranslator.FromHtml("#374151");
        public static readonly Color SidebarActive = ColorTranslator.FromHtml("#2563EB");
        public static readonly Color Background = ColorTranslator.FromHtml("#F3F4F6");
        public static readonly Color CardBackground = Color.White;
        public static readonly Color Primary = ColorTranslator.FromHtml("#2563EB");
        public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#1D4ED8");
        public static readonly Color Success = ColorTranslator.FromHtml("#16A34A");
        public static readonly Color Danger = ColorTranslator.FromHtml("#DC2626");
        public static readonly Color TextDark = ColorTranslator.FromHtml("#111827");
        public static readonly Color TextMuted = ColorTranslator.FromHtml("#6B7280");
        public static readonly Color Border = ColorTranslator.FromHtml("#E5E7EB");
        public static readonly Color White = Color.White;

        // Fonts
        public static readonly Font FontRegular = new Font("Segoe UI", 9.5f);
        public static readonly Font FontBold = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font FontTitle = new Font("Segoe UI", 15f, FontStyle.Bold);
        public static readonly Font FontSubTitle = new Font("Segoe UI", 10.5f, FontStyle.Regular);
        public static readonly Font FontSidebar = new Font("Segoe UI", 10f);
        public static readonly Font FontSidebarBold = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font FontGrid = new Font("Segoe UI", 9.5f);
        public static readonly Font FontGridHeader = new Font("Segoe UI", 9.5f, FontStyle.Bold);
    }
}
