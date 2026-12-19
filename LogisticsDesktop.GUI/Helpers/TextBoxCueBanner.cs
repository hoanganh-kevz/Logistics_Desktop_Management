using System.Runtime.InteropServices;

namespace LogisticsDesktop.GUI.Helpers;

internal static class TextBoxCueBanner
{
    private const uint SetCueBannerMessage = 0x1501;

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessage(IntPtr handle, uint message, IntPtr showWhenFocused, string text);

    public static void Set(TextBox textBox, string text)
    {
        if (textBox.IsHandleCreated)
        {
            ApplyCueBanner(textBox, text);
            return;
        }

        textBox.HandleCreated += (_, _) => ApplyCueBanner(textBox, text);
    }

    private static void ApplyCueBanner(TextBox textBox, string text) =>
        SendMessage(textBox.Handle, SetCueBannerMessage, IntPtr.Zero, text);
}
