using WardGame.Models;

namespace WardGame.Services;

/// <summary>Reads basic operating-system and memory information without changing the PC.</summary>
public sealed class SystemInfoService
{
    public SystemSnapshot Capture()
    {
        var total = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
        var available = Math.Max(0, total - GC.GetTotalMemory(forceFullCollection: false));

        return new SystemSnapshot(
            Environment.OSVersion.VersionString,
            Environment.MachineName,
            Environment.Is64BitOperatingSystem ? "x64" : "x86",
            Environment.ProcessorCount,
            total,
            available,
            DateTimeOffset.UtcNow.UtcDateTime);
    }
}
