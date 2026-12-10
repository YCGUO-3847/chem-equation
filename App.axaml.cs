using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ChemEquation.Views;

namespace ChemEquation.App;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // 关掉小窗不应该退出程序，退出走小窗右键菜单。
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            var configFolder = Path.Combine(AppContext.BaseDirectory, "config");
            WindowManager.Initialize(configFolder);
            WindowManager.ExitAction = () => desktop.Shutdown();
            WindowManager.ShowLauncher();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
