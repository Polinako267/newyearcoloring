using System;
using System.Windows;

namespace NewYearColoring.WPF.Services
{
    public static class ThemeManager
    {
        public static void ApplyTheme(string themeName)
        {
            var uri = themeName switch
            {
                "Dark" => "Resources/Themes/DarkTheme.xaml",
                "NewYear" => "Resources/Themes/NewYearTheme.xaml",
                _ => "Resources/Themes/LightTheme.xaml"
            };

            var dict = new ResourceDictionary
            {
                Source = new Uri(uri, UriKind.Relative)
            };

            var app = System.Windows.Application.Current;
            for (int i = app.Resources.MergedDictionaries.Count - 1; i >= 0; i--)
            {
                var d = app.Resources.MergedDictionaries[i];
                if (d.Source != null && d.Source.OriginalString.StartsWith("Resources/Themes/"))
                    app.Resources.MergedDictionaries.RemoveAt(i);
            }

            app.Resources.MergedDictionaries.Add(dict);
        }
    }
}
