using Microsoft.Xna.Framework;
using System;
using System.IO;

namespace NeoPong
{
    public enum Theme
    {
        Light,
        Dark
    }

    public static class ThemeManager
    {
        public static Theme CurrentTheme { get; private set; } = Theme.Light;

        public static Color BackgroundColor => CurrentTheme == Theme.Light ? Color.CornflowerBlue : Color.Black;
        public static Color TextColor => CurrentTheme == Theme.Light ? Color.Black : Color.White;
        public static Color PlayerPaddleColor => CurrentTheme == Theme.Light ? Color.Blue : Color.Cyan;
        public static Color AiPaddleColor => CurrentTheme == Theme.Light ? Color.Red : Color.Magenta;
        public static Color BallColor => CurrentTheme == Theme.Light ? Color.Black : Color.White;

        private static string _saveFile = "theme.txt";

        public static void ToggleTheme()
        {
            CurrentTheme = CurrentTheme == Theme.Light ? Theme.Dark : Theme.Light;
            SaveTheme();
        }

        public static void LoadTheme()
        {
            if (File.Exists(_saveFile))
            {
                string theme = File.ReadAllText(_saveFile);
                if (Enum.TryParse(theme, out Theme loadedTheme))
                {
                    CurrentTheme = loadedTheme;
                }
            }
        }

        public static void SaveTheme()
        {
            File.WriteAllText(_saveFile, CurrentTheme.ToString());
        }
    }
}
