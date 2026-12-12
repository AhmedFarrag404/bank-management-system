using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BankSystemWinForms.UI
{
    public static class TextBoxExtensions
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        /// <summary>
        /// Sets a native "cue banner" placeholder text on a WinForms TextBox.
        /// (net48's TextBox has no built-in PlaceholderText property.)
        /// </summary>
        public static void PlaceholderText_Compat(this TextBox textBox, string text)
        {
            if (textBox.IsHandleCreated)
                SendMessage(textBox.Handle, EM_SETCUEBANNER, (IntPtr)1, text);
            else
                textBox.HandleCreated += (s, e) => SendMessage(textBox.Handle, EM_SETCUEBANNER, (IntPtr)1, text);
        }
    }
}
