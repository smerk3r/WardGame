using Microsoft.Win32;

namespace WardGame.Services;

public sealed record StartupEntry(string Name, string Command, string Source);

/// <summary>Read-only inventory of common Windows Run startup entries.</summary>
public sealed class StartupAppsService
{
    private static readonly string[] RunKeys =
    [
        @"Software\Microsoft\Windows\CurrentVersion\Run",
        @"Software\Microsoft\Windows\CurrentVersion\RunOnce"
    ];

    public IReadOnlyList<StartupEntry> GetEntries()
    {
        if (!OperatingSystem.IsWindows())
            return Array.Empty<StartupEntry>();

        var entries = new List<StartupEntry>();
        ReadHive(Registry.CurrentUser, "HKCU", entries);
        ReadHive(Registry.LocalMachine, "HKLM", entries);
        return entries.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToArray();
    }

    private static void ReadHive(RegistryKey hive, string label, ICollection<StartupEntry> output)
    {
        foreach (var path in RunKeys)
        {
            try
            {
                using var key = hive.OpenSubKey(path, writable: false);
                if (key is null) continue;

                foreach (var name in key.GetValueNames())
                {
                    var value = key.GetValue(name)?.ToString();
                    if (!string.IsNullOrWhiteSpace(value))
                        output.Add(new StartupEntry(name, value, $"{label}\\{path}"));
                }
            }
            catch (UnauthorizedAccessException) { }
            catch (System.Security.SecurityException) { }
        }
    }
}
