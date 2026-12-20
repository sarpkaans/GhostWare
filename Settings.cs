using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace GhostWare;

public class Settings
{
    const int CurrentVersion = 3;

    public int Version { get; set; } = CurrentVersion;
    public bool AutoStart { get; set; }
    public bool StartInTray { get; set; } = true;
    public bool AutoConnect { get; set; }
    public string Profile { get; set; } = "Güçlü";
    // Bos = exe'nin icindeki dahili motor kullanilir.
    public string EnginePath { get; set; } = "";

    // TUM siteler islenir (GoodbyeDPI gibi), sadece exclude.txt'deki siteler haric tutulur
    // (EBA/e-Devlet gibi bozulan siteler icin). Hafif = web, Dengeli = + QUIC, Guclu = + Discord ses.
    const string T = "--dpi-desync=fake,multisplit --dpi-desync-repeats=6 --dpi-desync-fooling=md5sig";
    const string EX = "--hostlist-exclude=\"{EXCLUDE}\"";

    public static Dictionary<string, string> Defaults() => new()
    {
        ["Hafif"]   = $"--wf-tcp=80,443 --filter-tcp=80,443 {EX} {T}",
        ["Dengeli"] = $"--wf-tcp=80,443 --wf-udp=443 --filter-tcp=80,443 {EX} {T} --new --filter-udp=443 {EX} {T}",
        ["Güçlü"]   = $"--wf-tcp=80,443 --wf-udp=443,50000-50100 --filter-tcp=80,443 {EX} {T} --new --filter-udp=443 {EX} {T} --new --filter-udp=50000-50100 {T}",
    };

    public Dictionary<string, string> Profiles { get; set; } = Defaults();

    public static string ExcludePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GhostWare", "exclude.txt");

    const string DefaultExclude = @"# GhostWare: DPI atlatma UYGULANMAYAN siteler. Her satira bir alan adi (alt alan adlari dahil).
# Bir site GhostWare acikken acilmiyorsa buraya ekle, sonra GhostWare'i durdurup yeniden baslat.
gov.tr
edu.tr
k12.tr
bel.tr
ziraatbank.com.tr
isbank.com.tr
halkbank.com.tr
vakifbank.com.tr
yapikredi.com.tr
garantibbva.com.tr
akbank.com
";

    public static string FilePath => Path.Combine(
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
        else Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        try { if (!File.Exists(ExcludePath)) File.WriteAllText(ExcludePath, DefaultExclude); } catch { }
        if (!s.Profiles.ContainsKey(s.Profile)) s.Profile = s.Profiles.Keys.First();
        return s;
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }
}
