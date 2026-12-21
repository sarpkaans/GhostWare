using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Forms = System.Windows.Forms;

namespace GhostWare;

public partial class MainWindow : Window
{
    readonly Settings s = Settings.Load();
    readonly Engine eng = new();
    readonly Forms.NotifyIcon tray = new();
    readonly Forms.ToolStripMenuItem toggleItem = new("Başlat");
    bool quitting;
    bool watchSettings;
    DateTime settingsStamp;
    System.Drawing.Icon iconOff = null!, iconOn = null!;

    static readonly Color BgIdle1 = Color.FromRgb(0xFF, 0xFF, 0xFF), BgIdle2 = Color.FromRgb(0xE9, 0xEA, 0xF2);
    static readonly Color BgOn1 = Color.FromRgb(0x3A, 0x1E, 0x8C), BgOn2 = Color.FromRgb(0x0B, 0x0A, 0x1C);
    SolidColorBrush TitleB => (SolidColorBrush)FindResource("TitleB");
    SolidColorBrush SubB => (SolidColorBrush)FindResource("SubB");
    bool settingsOpen;

    public MainWindow(bool startInTray, bool boot = false)
    {
        InitializeComponent();

        foreach (var k in s.Profiles.Keys) ProfileBox.Items.Add(k);
        ProfileBox.SelectedItem = s.Profile;
        PathBox.Text = string.IsNullOrWhiteSpace(s.EnginePath) ? "Dahili motor (otomatik)" : s.EnginePath;
        CbAuto.IsChecked = s.AutoStart;
        CbTray.IsChecked = s.StartInTray;
        CbConn.IsChecked = s.AutoConnect;

        var menu = new Forms.ContextMenuStrip();
        toggleItem.Click += (_, _) => Dispatcher.Invoke(Toggle);
        menu.Items.Add(toggleItem);
        menu.Items.Add("Pencereyi aç", null, (_, _) => Dispatcher.Invoke(ShowAnimated));
        menu.Items.Add("Çıkış", null, (_, _) => Dispatcher.Invoke(Quit));
        tray.ContextMenuStrip = menu;
        iconOff = LoadIcon("ghost_main.png");
        iconOn = LoadIcon("logo.png");
        tray.Icon = iconOff;
        tray.Text = "GhostWare";
        tray.Visible = true;
        tray.DoubleClick += (_, _) => Dispatcher.Invoke(ShowAnimated);

        if (s.AutoStart) Task.Run(() => SetAutoStart(true, s.StartInTray));
        // Windows acilisinda baslatildiysa her zaman baglan: aksi halde tepside "acik ama bagli degil" kalir.
        if (s.AutoConnect || boot) Toggle();
        if (boot)
            tray.ShowBalloonTip(2500, "GhostWare",
                eng.Running ? "Açıldı ve bağlandı" : "Açıldı ama bağlanamadı, pencereyi açıp kontrol et",
                Forms.ToolTipIcon.Info);
    }

    public void ShowAnimated()
    {
        Opacity = 0;
        Show();
        Activate();
        BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(260))
        { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
    }

    void Drag(object s, MouseButtonEventArgs e) { if (e.ButtonState == MouseButtonState.Pressed) DragMove(); }
    void Hide_Click(object s, MouseButtonEventArgs e) { e.Handled = true; Hide(); }

    void Power_Click(object sender, MouseButtonEventArgs e)
    {
        var a = new DoubleAnimation(1, 0.92, TimeSpan.FromMilliseconds(110)) { AutoReverse = true };
        Pulse.BeginAnimation(ScaleTransform.ScaleXProperty, a);
        Pulse.BeginAnimation(ScaleTransform.ScaleYProperty, a);
        Toggle();
    }

    void Toggle()
    {
        if (eng.Running) { eng.Stop(); SetState(false); return; }

        var exe = Engine.Resolve(s.EnginePath);
        if (exe == null)
        {
            Sub.Text = "Motor açılamadı: antivirüs dosyayı silmiş olabilir";
            ShowAnimated();
            return;
        }
        try
        {
            eng.Start(exe, s.Profiles[s.Profile]);
            SetState(true);
        }
        catch (Exception ex) { Sub.Text = "Başlatılamadı: " + ex.Message; }
    }

    void SetState(bool on)
    {
        Fade(G1, on ? BgOn1 : BgIdle1);
        Fade(G2, on ? BgOn2 : BgIdle2);
        Fade(TitleB, on ? Colors.White : Color.FromRgb(0x11, 0x11, 0x11));
        Fade(SubB, on ? Color.FromRgb(0xB8, 0xB2, 0xDB) : Color.FromRgb(0x6B, 0x72, 0x80));
        Fade(BtnBg, on ? Colors.White : Color.FromRgb(0x11, 0x11, 0x11));
        Fade(BtnFg, on ? Color.FromRgb(0x11, 0x11, 0x11) : Colors.White);
        BtnText.Text = on ? "DURDUR" : "BAŞLAT";
        Status.Text = on ? "Aktif" : "Hazır";
        Sub.Text = on ? "Profil: " + s.Profile : "Başlatmak için butona bas";
        toggleItem.Text = on ? "Durdur" : "Başlat";
        tray.Text = on ? "GhostWare – aktif" : "GhostWare – kapalı";
        tray.Icon = on ? iconOn : iconOff;

        var d = TimeSpan.FromMilliseconds(450);
        MascotOn.BeginAnimation(OpacityProperty, new DoubleAnimation(on ? 1 : 0, d));
        MascotIdle.BeginAnimation(OpacityProperty, new DoubleAnimation(on ? 0 : 1, d));
        Glow.BeginAnimation(OpacityProperty, new DoubleAnimation(on ? 1 : 0, TimeSpan.FromMilliseconds(500)));
        if (on)
            Float.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, -14, TimeSpan.FromMilliseconds(1300))
            { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever, EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut } });
        else
        {
            Float.BeginAnimation(TranslateTransform.YProperty, null);
            Float.Y = 0;
        }
    }

    static void Fade(GradientStop g, Color c) =>
        g.BeginAnimation(GradientStop.ColorProperty, new ColorAnimation(c, TimeSpan.FromMilliseconds(600)) { EasingFunction = new CubicEase() });

    static void Fade(SolidColorBrush b, Color c) =>
        b.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(c, TimeSpan.FromMilliseconds(600)) { EasingFunction = new CubicEase() });

    void Gear_Click(object sender, MouseButtonEventArgs e)
    {
        e.Handled = true;
        settingsOpen = !settingsOpen;
        SettingsPanel.BeginAnimation(HeightProperty, new DoubleAnimation(settingsOpen ? 385 : 0, TimeSpan.FromMilliseconds(320))
        { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
    }

    void Profile_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (ProfileBox.SelectedItem is not string p || p == s.Profile) return;
        s.Profile = p; s.Save();
        if (eng.Running) { eng.Stop(); Toggle(); }
    }

    async void Auto_Click(object sender, RoutedEventArgs e)
    {
        var exe = Engine.Resolve(s.EnginePath);
        if (exe == null) { Sub.Text = "Motor açılamadı (antivirüs silmiş olabilir)"; return; }
        AutoBtn.IsEnabled = false;
        bool found = false;
        foreach (var name in s.Profiles.Keys)
        {
            Status.Text = "Deneniyor…";
            Sub.Text = name;
            eng.Start(exe, s.Profiles[name]);
            await Task.Delay(1500);
            if (await Engine.Probe())
            {
                s.Profile = name; s.Save();
                ProfileBox.SelectedItem = name;
                SetState(true);
                found = true;
                break;
            }
        }
        if (!found) { eng.Stop(); SetState(false); Sub.Text = "Çalışan profil bulunamadı. Windows'ta güvenli DNS (DoH) aç, tekrar dene"; }
        AutoBtn.IsEnabled = true;
    }

    void Browse_Click(object sender, RoutedEventArgs e)
    {
        var d = new Microsoft.Win32.OpenFileDialog { Filter = "winws.exe|winws.exe|Exe|*.exe" };
        if (d.ShowDialog() == true) { s.EnginePath = d.FileName; PathBox.Text = d.FileName; s.Save(); }
    }

    void Opt_Click(object sender, RoutedEventArgs e)
    {
        bool tray = CbTray.IsChecked == true;
        bool trayChanged = tray != s.StartInTray;
        s.StartInTray = tray;
        s.AutoConnect = CbConn.IsChecked == true;
        bool auto = CbAuto.IsChecked == true;
        if (auto != s.AutoStart)
        {
            if (SetAutoStart(auto, s.StartInTray, resetApproval: true)) { s.AutoStart = auto; Sub.Text = auto ? "Windows ile başlama açıldı" : "Windows ile başlama kapatıldı"; }
            else { CbAuto.IsChecked = s.AutoStart; Sub.Text = "Windows ile başlama ayarlanamadı"; }
        }
        else if (auto && trayChanged) SetAutoStart(true, s.StartInTray);
        s.Save();
    }

    // Windows ile baslatma: Calistirma anahtarina "GhostWare" girdisi (Gorev Yoneticisi > Baslangic'ta gorunur,
    // oradan kapatilabilir) + yuksek yetkili bir gorev. Acilista girdi normal yetkiyle baslar, gorevi calistirip
    // kapanir; gorev uygulamayi UAC sormadan yonetici olarak acar.
    static bool SetAutoStart(bool on, bool tray, bool resetApproval = false)
    {
        var exeRaw = Environment.ProcessPath ?? "";
        var exe = exeRaw.Replace("'", "''");
        var ps = "$ErrorActionPreference='Stop';" + (on
            ? "$u=\"$env:USERDOMAIN\\$env:USERNAME\";" +
              $"$a=New-ScheduledTaskAction -Execute '{exe}' -Argument '{(tray ? "--boot --tray" : "--boot")}';" +
              "$p=New-ScheduledTaskPrincipal -UserId $u -RunLevel Highest -LogonType Interactive;" +
              "$s=New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -ExecutionTimeLimit ([TimeSpan]::Zero);" +
              "Register-ScheduledTask -TaskName GhostWare -Action $a -Principal $p -Settings $s -Force | Out-Null"
            : "Unregister-ScheduledTask -TaskName GhostWare -Confirm:$false -ErrorAction SilentlyContinue");
        var enc = Convert.ToBase64String(System.Text.Encoding.Unicode.GetBytes(ps));
        bool ok;
        try
        {
            var p = Process.Start(new ProcessStartInfo("powershell", "-NoProfile -ExecutionPolicy Bypass -EncodedCommand " + enc)
            { CreateNoWindow = true, UseShellExecute = false });
            p?.WaitForExit(15000);
            ok = p is { HasExited: true, ExitCode: 0 };
        }
        catch { ok = false; }
        App.Log("otomatik baslat " + (on ? "acildi" : "kapatildi") + ", gorev sonucu: " + ok);

        try
        {
            const string runPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
            using var run = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(runPath, true);
            if (on)
            {
                run?.SetValue("GhostWare", "\"" + exeRaw + "\" --boot" + (tray ? " --tray" : ""));
                if (resetApproval)   // Gorev Yoneticisi'nde daha once kapatildiysa tekrar etkinlestir
                {
                    using var ap = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run", true);
                    ap?.DeleteValue("GhostWare", false);
                }
            }
            else run?.DeleteValue("GhostWare", false);

            var lnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "GhostWare.lnk");
            if (File.Exists(lnk)) File.Delete(lnk);   // eski surumun kisayolu
        }
        catch (Exception ex) { App.Log("calistirma anahtari hatasi: " + ex.Message); ok = false; }
        return ok;
    }

    static System.Drawing.Icon LoadIcon(string name)
    {
        var uri = new Uri("pack://application:,,,/Assets/" + name);
        using var bmp = new System.Drawing.Bitmap(Application.GetResourceStream(uri).Stream);
        using var sq = new System.Drawing.Bitmap(64, 64);
        using (var g = System.Drawing.Graphics.FromImage(sq))
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            float k = Math.Min(64f / bmp.Width, 64f / bmp.Height);
            float w = bmp.Width * k, h = bmp.Height * k;
            g.DrawImage(bmp, (64 - w) / 2, (64 - h) / 2, w, h);
        }
        return System.Drawing.Icon.FromHandle(sq.GetHicon());
    }

    // Notepad'de duzenlenen profilleri, pencereye donunce otomatik yukler.
    void EditProfiles_Click(object sender, RoutedEventArgs e)
    {
        s.Save();
        settingsStamp = File.GetLastWriteTimeUtc(Settings.FilePath);
        watchSettings = true;
        Process.Start(new ProcessStartInfo("notepad.exe", "\"" + Settings.FilePath + "\"") { UseShellExecute = true });
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        if (!watchSettings) return;
        var stamp = File.GetLastWriteTimeUtc(Settings.FilePath);
        if (stamp == settingsStamp) return;
        settingsStamp = stamp;
        try
        {
            var fresh = JsonSerializer.Deserialize<Settings>(File.ReadAllText(Settings.FilePath));
            if (fresh?.Profiles is not { Count: > 0 }) return;
            s.Profiles = fresh.Profiles;
            ProfileBox.Items.Clear();
            foreach (var k in s.Profiles.Keys) ProfileBox.Items.Add(k);
            if (!s.Profiles.ContainsKey(s.Profile)) s.Profile = s.Profiles.Keys.First();
            ProfileBox.SelectedItem = s.Profile;
            Sub.Text = eng.Running ? "Profiller yenilendi. Değişiklik için durdurup yeniden başlat" : "Profiller yenilendi";
        }
        catch { Sub.Text = "settings.json okunamadı (JSON hatası)"; }
    }

    void Exclude_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo("notepad.exe", "\"" + Settings.ExcludePath + "\"") { UseShellExecute = true });

    protected override void OnClosing(CancelEventArgs e)
    {
        if (!quitting) { e.Cancel = true; Hide(); }
        base.OnClosing(e);
    }

    void Quit()
    {
        quitting = true;
        eng.Stop();
        tray.Visible = false;
        tray.Dispose();
        Application.Current.Shutdown();
    }
}
