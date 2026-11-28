using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace SumikkoCompanion
{
    // Keeps a settings window inside the working area of its monitor, so that its buttons
    // stay on screen at large display scales (1920 x 1080 at 150% leaves about 672 DIP above
    // the taskbar). The window shrinks if it must (its content scrolls) and is moved in.
    internal static class WindowFit
    {
        // Kept clear between the window and the edges of the working area.
        internal const double Margin = 12;

        internal struct Placement
        {
            public double Left, Top, Width, Height, MinWidth, MinHeight;
        }

        // Called once the window is loaded, when it knows its monitor and DPI.
        public static void ToScreen(Window window)
        {
            var dpi = VisualTreeHelper.GetDpi(window);
            var area = System.Windows.Forms.Screen.FromHandle(new WindowInteropHelper(window).Handle).WorkingArea;
            var work = new Rect(area.Left / dpi.DpiScaleX, area.Top / dpi.DpiScaleY,
                area.Width / dpi.DpiScaleX, area.Height / dpi.DpiScaleY);
            Placement fitted = Fit(work, new Placement { Left = window.Left, Top = window.Top,
                Width = window.Width, Height = window.Height, MinWidth = window.MinWidth, MinHeight = window.MinHeight });
            // The minimum first, so the window may become smaller than it was allowed to be.
            window.MinWidth = fitted.MinWidth; window.MinHeight = fitted.MinHeight;
            window.Width = fitted.Width; window.Height = fitted.Height;
            window.Left = fitted.Left; window.Top = fitted.Top;
        }

        // The placement in a working area, all in DIP (used by the regression checks too).
        internal static Placement Fit(Rect work, Placement window)
        {
            double w = work.Width - 2 * Margin, h = work.Height - 2 * Margin;
            var fitted = new Placement();
            fitted.MinWidth = Math.Min(window.MinWidth, w);
            fitted.MinHeight = Math.Min(window.MinHeight, h);
            fitted.Width = Math.Min(window.Width, w);
            fitted.Height = Math.Min(window.Height, h);
            fitted.Left = Math.Max(work.Left + Margin, Math.Min(window.Left, work.Right - fitted.Width - Margin));
            fitted.Top = Math.Max(work.Top + Margin, Math.Min(window.Top, work.Bottom - fitted.Height - Margin));
            return fitted;
        }
    }
}
