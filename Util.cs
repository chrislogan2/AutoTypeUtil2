using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AutoTypeUtil2
{
    internal class Util
    {
        // SentText Hack:https://stackoverflow.com/questions/18299216/send-special-character-with-sendkeys
        // made marginally cleaner with .Contains
        static String regexSendKeysPattern = "[+^%~(){}]";
        static String regexSendKeysOutput = "{$0}";
        internal static void SendTextSpecialChars(string blockText)
        {
            string txt = Regex.Replace(blockText, regexSendKeysPattern, regexSendKeysOutput);
            SendKeys.Send(txt);
        }
        // Fade in is now theme aware
        internal static async void FadeInLabel(System.Windows.Forms.Label o, int interval = 80)
        {
            o.Show();
            // Uses parent background and fails back to system color
            await Fade(o, o.Parent?.BackColor ?? SystemColors.Control, SystemColors.ControlText, interval);
        }
        // Fade out, text color to bg color, then hides
        internal static async void FadeOutLabel(System.Windows.Forms.Label o, int interval = 80)
        {
            await Fade(o, SystemColors.ControlText, o.Parent?.BackColor ?? SystemColors.Control, interval);
            o.Hide();
        }
        // Shared fade, replaces hard coded values
        private static async Task Fade(System.Windows.Forms.Label o, Color from, Color to, int interval)
        {
            for (int i = 0; i <= 4; i++) { o.ForeColor = Blend(from, to, i / 4.0); await Task.Delay(interval); }
        }
        // Blends colors
        private static Color Blend(Color a, Color b, double t) => Color.FromArgb(
            (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
    }
}
