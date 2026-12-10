using Avalonia;

namespace ChemEquation.App;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // 只允许运行一个实例。
        using var mutex = new Mutex(true, "ChemEquation.Standalone.SingleInstance", out var isFirstInstance);
        if (!isFirstInstance)
        {
            return;
        }

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
