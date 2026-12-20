using System.Linq;
using System.Threading;
using System.Windows;

namespace GhostWare;

public partial class App : Application
{
    static Mutex? mutex;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        mutex = new Mutex(true, "GhostWare_SingleInstance", out bool created);
        if (!created) { Shutdown(); return; }

        bool tray = e.Args.Contains("--tray");
        var w = new MainWindow(tray);
        MainWindow = w;
        if (!tray) w.ShowAnimated();
    }
}
