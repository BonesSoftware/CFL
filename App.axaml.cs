using Avalonia;
using Avalonia.Markup.Xaml;
using Avalonia.Controls.ApplicationLifetimes;
using System.Linq;

namespace CFL;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        base.OnFrameworkInitializationCompleted();

    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
    {
        var mainWindow = new MainWindow();

        desktop.MainWindow = mainWindow;

        var screens = mainWindow.Screens;

        var targetScreen = screens.All.FirstOrDefault();

        if (targetScreen != null)
        {
            var workingArea = targetScreen.WorkingArea;

            mainWindow.Position = new PixelPoint(
                workingArea.X + 100,
                workingArea.Y + 100
            );
        }
    }
    }
}