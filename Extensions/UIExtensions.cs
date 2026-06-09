using System;

namespace NumberGame.Extensions
{
    public static class UIExtensions
    {
        public static void Print(this string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static string PadCenter(this string text, int width)
        {
            if (text == null) return string.Empty;
            if (text.Length >= width) return text;
            int left = (width - text.Length) / 2;
            return text.PadLeft(text.Length + left).PadRight(width);
        }
    }
}
