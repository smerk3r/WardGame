using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;

namespace WardGame;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        EnsureDesktopShortcut();
    }

    private static void EnsureDesktopShortcut()
    {
        try
        {
            var executable = Environment.ProcessPath;
            if (string.IsNullOrWhiteSpace(executable) || !File.Exists(executable))
                return;

            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            if (string.IsNullOrWhiteSpace(desktop) || !Directory.Exists(desktop))
                return;

            var shortcutPath = Path.Combine(desktop, "WardGame.lnk");
            if (File.Exists(shortcutPath))
                return;

            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType is null)
                return;

            object? shellObject = null;
            object? shortcutObject = null;
            try
            {
                shellObject = Activator.CreateInstance(shellType);
                if (shellObject is null)
                    return;

                dynamic shell = shellObject;
                shortcutObject = shell.CreateShortcut(shortcutPath);
                dynamic shortcut = shortcutObject;
                shortcut.TargetPath = executable;
                shortcut.WorkingDirectory = Path.GetDirectoryName(executable) ?? AppContext.BaseDirectory;
                shortcut.IconLocation = $"{executable},0";
                shortcut.Description = "WardGame — Gaming Control Center";
                shortcut.Save();
            }
            finally
            {
                if (shortcutObject is not null && Marshal.IsComObject(shortcutObject))
                    Marshal.FinalReleaseComObject(shortcutObject);
                if (shellObject is not null && Marshal.IsComObject(shellObject))
                    Marshal.FinalReleaseComObject(shellObject);
            }
        }
        catch
        {
            // The app should still start if Windows policy blocks shortcut creation.
        }
    }
}