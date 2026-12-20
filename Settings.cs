using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace GhostWare;

public class Settings
{
    const int CurrentVersion = 2;

    public int Version { get; set; } = CurrentVersion;
    public bool AutoStart { get; set; }
    public bool StartInTray { get; set; } = true;
    public bool AutoConnect { get; set; }
    public string Profile { get; set; } = "Güçlü";
    // Bos = exe'nin icindeki dahili motor kullanilir.
    public string EnginePath { get; set; } = "";

    // Hepsi ayni (test edilmis) TCP yontemini kullanir; fark kapsamda:
    // Hafif = sadece web, Dengeli = web + QUIC, Guclu = web + QUIC + Discord ses.
    // "Otomatik bul" en hafiften baslayip ilk calisani secer.
    public static Dictionary<string, string> Defaults() => new()
    {
        ["Hafif"]   = "--wf-tcp=80,443 --dpi-desync=fake,multisplit --dpi-desync-repeats=6 --dpi-desync-fooling=md5sig",
        ["Dengeli"] = "--wf-tcp=80,443 --wf-udp=443 --dpi-desync=fake,multisplit --dpi-desync-repeats=6 --dpi-desync-fooling=md5sig",
        ["Güçlü"]   = "--wf-tcp=80,443 --wf-udp=443,50000-50100 --dpi-desync=fake,multisplit --dpi-desync-repeats=6 --dpi-desync-fooling=md5sig",
    };

    public Dictionary<string, string> Profiles { get; set; } = Defaults();

    static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GhostWare", "settings.json");

    public static Settings Load()
    {
        Settings s;
        try { s = JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new(); }
        catch { s = new(); }

        if (s.Version < CurrentVersion)   // eski surumden gecis: profilleri ve motor yolunu sifirla
        {
            s.Profiles = Defaults();
            s.Profile = "Güçlü";
            s.EnginePath = "";
            s.Version = CurrentVersion;
            s.Save();
        }
        if (!s.Profiles.ContainsKey(s.Profile)) s.Profile = s.Profiles.Keys.First();
        return s;
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }
}
