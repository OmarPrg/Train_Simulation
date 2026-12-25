using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace MyTrainJourney;

internal static class Program
{
    private static void Main()
    {
        var gameSettings = GameWindowSettings.Default;
        var nativeSettings = new NativeWindowSettings
        {
            ClientSize = new Vector2i(1280, 720),
            Title = "train station simulation ",
            Flags = ContextFlags.ForwardCompatible,
            APIVersion = new Version(3, 3)
        };

        using var window = new Game(gameSettings, nativeSettings);
        window.Run();
    }
}
