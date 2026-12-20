using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;

namespace GhostWare;

public class Engine
{
    Process? proc;
    public bool Running => proc is { HasExited: false };

    public void Start(string exe, string args)
    {
        Stop();
        args = args.Replace("{EXCLUDE}", Settings.ExcludePath);
        proc = Process.Start(new ProcessStartInfo(exe, args)
        {
            CreateNoWindow = true,
            UseShellExecute = false,
            WorkingDirectory = Path.GetDirectoryName(exe)!
        });
    }

    public void Stop()
    {
        try { if (proc is { HasExited: false }) { proc.Kill(true); proc.WaitForExit(2000); } } catch { }
        proc = null;
    }

    // Ozel yol verilmisse onu, yoksa exe'ye gomulu motoru acip yolunu dondurur.
    public static string? Resolve(string custom)
    {
        if (!string.IsNullOrWhiteSpace(custom) && File.Exists(custom)) return custom;
        try
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GhostWare", "engine");
            Directory.CreateDirectory(dir);
            var asm = Assembly.GetExecutingAssembly();
            foreach (var name in asm.GetManifestResourceNames())
            {
                if (!name.StartsWith("engine/")) continue;
                var target = Path.Combine(dir, name.Substring(7));
                using var src = asm.GetManifestResourceStream(name)!;
                if (File.Exists(target) && new FileInfo(target).Length == src.Length) continue;
                try { using var dst = File.Create(target); src.CopyTo(dst); } catch (IOException) { }
            }
            var exe = Path.Combine(dir, "winws.exe");
            return File.Exists(exe) ? exe : null;
        }
        catch { return null; }
    }

    static readonly string[] Targets =
    {
        "https://discord.com", "https://www.roblox.com", "https://clientsettings.roblox.com", "https://thumbnails.roblox.com", "https://t0.rbxcdn.com"
    };

    // Hepsine baglanti kurulabiliyorsa profil calisiyor sayilir.
    public static async Task<bool> Probe()
    {
        foreach (var url in Targets)
        {
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
                using var r = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            }
            catch { return false; }
        }
        return true;
    }
}
