using System;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace SamModernScheduler1111
{
    public partial class App : Application
    {
        public static string AppLocalDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SamModernScheduler");

        public static void LogError(string context, Exception ex)
        {
            Debug.WriteLine($"{context}: {ex.Message}");
        }
    }
}
