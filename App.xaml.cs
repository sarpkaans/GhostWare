using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Windows;

namespace GhostWare;

public partial class App : Application
{
    static Mutex? mutex;

    public static void Log(string msg)
    {
        try
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GhostWare");
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, "boot.log"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + msg + Environment.NewLine);
        }
        catch { }
    }

    static bool IsAdmin() =>
        new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        bool boot = e.Args.Contains("--boot");   // Windows acilisindan geldi
        bool tray = e.Args.Contains("--tray");

        if (!IsAdmin())
        {
            HandOffToAdmin(boot, e.Args);
            Shutdown();
            return;
        }

        mutex = new Mutex(true, "GhostWare_SingleInstance", out bool created);
        if (!created) { Log("ikinci kopya, kapaniyor"); Shutdown(); return; }

        Log("yonetici olarak basladi (boot=" + boot + ", tray=" + tray + ")");
        var w = new MainWindow(tray, boot);
        MainWindow = w;
        if (!tray) w.ShowAnimated();
    }

    // Normal yetkiyle acildiysa: once yuksek yetkili gorevi (UAC sormadan) calistirmayi dene,
    // olmazsa UAC ile kendini yonetici olarak yeniden baslat.
    static void HandOffToAdmin(bool boot, string[] args)
    {
        if (boot)
        {
            try
            {
                var p = Process.Start(new ProcessStartInfo("schtasks.exe", "/run /tn GhostWare")
                { CreateNoWindow = true, UseShellExecute = false });
                p?.WaitForExit(10000);
                Log("acilis: normal yetki, gorev calistirildi, cikis kodu " + p?.ExitCode);
                if (p is { ExitCode: 0 }) return;
            }
            catch (Exception ex) { Log("acilis: gorev calistirilamadi: " + ex.Message); }
            Log("acilis: UAC ile yeniden aciliyor");
        }
        try
        {
            Process.Start(new ProcessStartInfo(Environment.ProcessPath!)
            { UseShellExecute = true, Verb = "runas", Arguments = string.Join(" ", args) });
        }
        catch (Exception ex) { Log("yonetici izni verilmedi: " + ex.Message); }
    }
}
