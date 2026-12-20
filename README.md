# GhostWare 👻

<p align="center">
  <img src="Assets/logo.png" alt="GhostWare Logo" width="160" />
</p>

Windows için tek tıkla çalışan, arayüzlü DPI atlatma aracı. Motor olarak [zapret](https://github.com/bol-van/zapret) (`winws.exe`) ve **WinDivert** kullanır. Discord ve Roblox gibi sitelerin ISS kaynaklı engellerini aşmaya çalışır.

## Bir site açılmıyorsa <img src="Assets/ghost_main.png" alt="GhostWare" height="24" align="absmiddle" />
GhostWare varsayılan olarak **tüm** web trafiğine uygulanır. Bazı siteler (EBA, e-Devlet, bankalar) paket oynatmaya sinirlenebilir. ⚙ → **Hariç tutulan siteler** ile `exclude.txt` dosyasını aç, alan adını yeni satıra yaz, GhostWare'i durdurup yeniden başlat. Bu listedeki siteler olduğu gibi geçer.

## Windows ile başlatma <img src="Assets/ghost_main.png" alt="GhostWare" height="24" align="absmiddle" />
Yönetici izni gerektiği için Başlangıç uygulamaları listesinde değil, **Görev Zamanlayıcı**'da `GhostWare` görevi olarak görünür. Açılışta otomatik bağlanması için "Açılınca otomatik bağlan" da işaretli olmalı.

## Kullanım <img src="Assets/ghost_main.png" alt="GhostWare" height="24" align="absmiddle" />
1. [Releases](../../releases) sayfasından `GhostWare.exe` dosyasını indir.
2. Yönetici olarak çalıştır, **BAŞLAT**'a bas.
3. Çalışmazsa ⚙ → **Otomatik bul** ile çalışan profili bulsun.

Kurulum gerekmez, .NET de gerekmez. Motor dosyaları doğrudan `GhostWare.exe` içinde gelir.

## Özellikler <img src="Assets/logo.png" alt="GhostWare" height="24" align="absmiddle" />
- Tepside çalışma, Windows ile başlama, açılınca otomatik bağlanma
- Hafif / Dengeli / Güçlü profiller ve otomatik profil bulma
- Profilleri `%AppData%\GhostWare\settings.json` içinden düzenleyebilirsin

## Bilmen gerekenler <img src="Assets/ghost_main.png" alt="GhostWare" height="24" align="absmiddle" />
- **DNS engelini aşmaz.** Site hâlâ açılmıyorsa Windows'ta güvenli DNS (DoH) aç.
- **IP'ni değiştirmez.** Discord Görevleri gibi bölgeye bağlı şeyler bu yüzden değişmez.
- Sonuç operatöre göre değişir. Senin için hangi profilin çalıştığını Issue olarak paylaşırsan diğerlerine yardımı olur.
- Antivirüsler WinDivert sürücüsünü (paket yakalayıcı) şüpheli görüp silebilir. Dışlamalara `%LocalAppData%\GhostWare` klasörünü ekle.
- GoodbyeDPI ile aynı anda çalıştırma, çakışır.

## Test durumu (dürüst not) <img src="Assets/logo.png" alt="GhostWare" height="24" align="absmiddle" />
| Profil | Durum |
|---|---|
| Güçlü | Geliştiricinin kendi bağlantısında Roblox görselleri ve Discord ile çalıştı |
| Dengeli | **Denenmedi.** Güçlü'nün TCP yöntemini kullanır, kapsamı daha dar |
| Hafif | **Denenmedi.** Sadece web trafiğine uygulanır |

Operatörün farklıysa sonuç değişebilir. Hiçbiri çalışmazsa Issue aç, operatörünü ve ne gördüğünü yaz.

## Antivirüs uyarısı <img src="Assets/ghost_main.png" alt="GhostWare" height="24" align="absmiddle" />
Exe'ye antivirüsler "şüpheli" ya da "riskli araç" diyebilir (yanlış alarm). Sebebi, içindeki `WinDivert64.sys` sürücüsünün ağ paketlerini yakalayıp değiştirebilmesi. Aynı sürücüyü GoodbyeDPI, zapret gibi tüm benzer araçlar kullanır.
Güvenmek için kaynak kodu burada, kendin derleyebilirsin. İndirdiğin dosyanın bu repodan geldiğinden emin ol. Silinirse `%LocalAppData%\GhostWare` klasörünü antivirüs dışlamalarına ekle.

## Lisans <img src="Assets/logo.png" alt="GhostWare" height="24" align="absmiddle" />
GhostWare'in kendi kodu **MIT** lisanslıdır (`LICENSE`). Motor olarak kullanılan zapret ve WinDivert için `THIRD_PARTY_NOTICES.md` dosyasına bak.

## Derleme
.NET 8 SDK ile:
```bash
dotnet publish -c Release
