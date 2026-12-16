namespace WardGame.Models;

public sealed record SystemSnapshot(
    string OperatingSystem,
    string MachineName,
    string Architecture,
    int ProcessorCount,
    long TotalMemoryBytes,
    long AvailableMemoryBytes,
    DateTime CapturedAt)
{
    public double TotalMemoryGb => TotalMemoryBytes / 1024d / 1024 / 1024;
    public double AvailableMemoryGb => AvailableMemoryBytes / 1024d / 1024 / 1024;
}
