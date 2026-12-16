namespace WardGame.Models;

/// <summary>
/// User preferences stored separately from application binaries.
/// Never place credentials or VPN private keys in this model.
/// </summary>
public sealed class AppSettings
{
    public string Theme { get; set; } = "DarkPurple";
    public bool StartWithWindows { get; set; }
    public bool MinimizeToTray { get; set; }
    public bool ShowPerformanceOverlay { get; set; }
    public string SelectedGameProfile { get; set; } = "Default";
    public int RefreshIntervalMs { get; set; } = 1000;
}
