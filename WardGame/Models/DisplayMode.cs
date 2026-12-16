namespace WardGame.Models;

public sealed record DisplayMode(
    int Width,
    int Height,
    int BitsPerPixel,
    int FrequencyHz)
{
    public string ResolutionLabel => $"{Width} × {Height}";
    public string FullLabel => $"{Width} × {Height} @ {FrequencyHz} Hz";
}
