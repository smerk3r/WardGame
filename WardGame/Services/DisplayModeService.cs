using System.ComponentModel;
using System.Runtime.InteropServices;
using WardGame.Models;

namespace WardGame.Services;

/// <summary>
/// Enumerates display modes exposed by Windows. This service is read-only:
/// it does not apply a resolution or refresh-rate change.
/// </summary>
public sealed class DisplayModeService
{
    private const int EnumCurrentSettings = -1;

    public IReadOnlyList<DisplayMode> GetAvailableModes()
    {
        if (!OperatingSystem.IsWindows())
            return Array.Empty<DisplayMode>();

        var modes = new HashSet<DisplayMode>();
        for (uint index = 0; index < 4096; index++)
        {
            var mode = DevMode.Create();
            if (!EnumDisplaySettings(null, index, ref mode))
                break;

            if (mode.PelsWidth > 0 && mode.PelsHeight > 0)
                modes.Add(new DisplayMode(
                    (int)mode.PelsWidth,
                    (int)mode.PelsHeight,
                    (int)mode.BitsPerPel,
                    (int)mode.DisplayFrequency));
        }

        var current = DevMode.Create();
        if (EnumDisplaySettings(null, EnumCurrentSettings, ref current))
            modes.Add(new DisplayMode((int)current.PelsWidth, (int)current.PelsHeight,
                (int)current.BitsPerPel, (int)current.DisplayFrequency));

        return modes.OrderBy(x => x.Width)
            .ThenBy(x => x.Height)
            .ThenBy(x => x.FrequencyHz)
            .ToArray();
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "EnumDisplaySettingsW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumDisplaySettings(
        string? deviceName, uint modeNumber, ref DevMode devMode);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DevMode
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string DeviceName;
        public ushort SpecVersion;
        public ushort DriverVersion;
        public ushort Size;
        public ushort DriverExtra;
        public uint Fields;
        public int PositionX;
        public int PositionY;
        public uint DisplayOrientation;
        public uint DisplayFixedOutput;
        public short Color;
        public short Duplex;
        public short YResolution;
        public short TTOption;
        public short Collate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string FormName;
        public ushort LogPixels;
        public uint BitsPerPel;
        public uint PelsWidth;
        public uint PelsHeight;
        public uint DisplayFlags;
        public uint DisplayFrequency;
        public uint ICMMethod;
        public uint ICMIntent;
        public uint MediaType;
        public uint DitherType;
        public uint Reserved1;
        public uint Reserved2;
        public uint PanningWidth;
        public uint PanningHeight;

        public static DevMode Create() => new()
        {
            DeviceName = new string('\0', 32),
            FormName = new string('\0', 32),
            Size = (ushort)Marshal.SizeOf<DevMode>()
        };
    }
}
