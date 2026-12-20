# GhostWare 👻

<p align="center">
  <img src="Assets/logo.png" alt="GhostWare Logo" width="160" />
</p>

Windows için tek tıkla çalışan, arayüzlü DPI atlatma aracı. Motor olarak [zapret](https://github.com/bol-van/zapret) (`winws.exe`) ve **WinDivert** kullanır. Discord ve Roblox gibi sitelerin ISS kaynaklı engellerini aşmaya çalışır. Bağlantını başka bir sunucuya yönlendirmez, VPN değildir.

## Kullanım <img src="Assets/ghost_main.png" alt="GhostWare" height="24" align="absmiddle" />
1. [Releases](../../releases) sayfasından `GhostWare.exe` dosyasını indir.
2. Yönetici olarak çalıştır, **BAŞLAT**'a bas.
3. Çalışmazsa ⚙ → **Otomatik bul** ile çalışan profili bulsun.

Kurulum gerekmez, .NET de gerekmez. Motor dosyaları doğrudan `GhostWare.exe` içinde gelir ve ilk açılışta `%LocalAppData%\GhostWare\engine` klasörüne açılır.

## Özellikler <img src="Assets/logo.png" alt="GhostWare" height="24" align="absmiddle" />
- Tek tıkla başlat / durdur, tepside çalışma
- Tepsi simgesi durumu gösterir: kapalıyken soru işaretli, açıkken gözlüklü hayalet
- Windows ile birlikte başlama ve açılınca otomatik bağlanma
- **Tüm** web trafiğine uygulanır (GoodbyeDPI gibi), `exclude.txt` ile istenen siteler dışarıda bırakılabilir
- Hafif / Dengeli / Güçlü profiller ve **Otomatik bul**

### Profiller
| Profil | Kapsam |
|---|---|
| Hafif | Web (HTTP/HTTPS) |
| Dengeli | Web + QUIC |
| **Güçlü (önerilen, varsayılan)** | Web + QUIC + Discord (site ve sesli sohbet) + Roblox (giriş, ayarlar, görseller) |

GhostWare ilk açılışta **Güçlü** profille başlar, çünkü en çok test edilen odur. Hafif ve Dengeli daha az müdahale eder ama her operatörde yetmeyebilir. Profilleri ⚙ → **Profilleri düzenle** düğmesiyle ya da doğrudan `%AppData%\GhostWare\settings.json` dosyasından düzenleyebilir, kendi profilini ekleyebilirsin. Kaydedip GhostWare penceresine dönünce liste otomatik yenilenir.

## Roblox, Discord ve diğer platformlar <img src="Assets/ghost_main.png" alt="GhostWare" height="24" align="absmiddle" />
| Platform | Durum |
|---|---|
| **Roblox** | Güçlü profille giriş, ayarların inmesi ve logo/görsellerin yüklenmesi çalıştı |
| **Discord** | Güçlü profille site, uygulama ve sesli sohbet için ayarlandı |
| Diğer siteler | Tüm web trafiği işlenir, ama her site tek tek test edilmedi. Açılmayanı Issue olarak bildir |
| EBA, e-Devlet, bankalar | Bozulmasın diye varsayılan olarak **hariç** tutulur (aşağıya bak) |

**Roblox'ta "Kritik ayarlar indirilemedi" hatası çıkarsa:** Varsayılan zaten **Güçlü**'dür. Profili değiştirdiysen ⚙ → tekrar **Güçlü** yap ya da **Otomatik bul**'a bas. Hâlâ olmuyorsa Windows'ta güvenli DNS (DoH) aç.

**Discord Görevleri (Quests) bölgeye bağlıdır.** GhostWare IP'ni değiştirmediği için bunları göstermez, bu bir DPI sorunu değildir.

## Bir site açılmıyorsa
Bazı siteler (EBA, e-Devlet, bankalar) paket oynatmaya sinirlenebilir. ⚙ → **Hariç tutulan siteler** ile `exclude.txt` dosyasını aç, alan adını yeni satıra yaz, GhostWare'i durdurup yeniden başlat. Bu listedeki siteler olduğu gibi geçer. Varsayılan listede `gov.tr`, `edu.tr`, `k12.tr`, `bel.tr` ve bazı bankalar var.

Site GhostWare kapalıyken de açılmıyorsa sorun başka yerdedir (DNS engeli gibi), aşağıdaki "Bilmen gerekenler"e bak.

## Windows ile başlatma
Uygulama yönetici izni istediği için Başlangıç klasörüne bir kısayol ve **Görev Zamanlayıcı**'da `GhostWare` görevi eklenir. Kısayol Görev Yöneticisi → Başlangıç uygulamaları'nda görünür, oradan kapatabilirsin. Açılışta otomatik bağlanması için "Açılınca otomatik bağlan" da işaretli olmalı.

## Bilmen gerekenler <img src="Assets/ghost_main.png" alt="GhostWare" height="24" align="absmiddle" />
- **DNS engelini aşmaz.** Site hâlâ açılmıyorsa Windows'ta güvenli DNS (DoH) aç.
- **IP'ni değiştirmez.** Discord Görevleri gibi bölgeye bağlı şeyler bu yüzden değişmez.
- Sonuç operatöre göre değişir. Senin için hangi profilin çalıştığını Issue olarak paylaşırsan diğerlerine yardımı olur.
- GoodbyeDPI ile aynı anda çalıştırma, çakışır.
- Uygulama hiçbir veri toplamaz ve göndermez. Tek ağ isteği, **Otomatik bul** sırasında Discord, Roblox ve YouTube'a yapılan erişim testidir.

## Test durumu (dürüst not) <img src="Assets/logo.png" alt="GhostWare" height="24" align="absmiddle" />
| Profil | Durum |
|---|---|
| Güçlü | Geliştiricinin kendi bağlantısında Roblox görselleri ve Discord ile çalıştı |
| Dengeli | **Denenmedi.** Güçlü'nün yöntemini kullanır, kapsamı daha dar |
| Hafif | **Denenmedi.** Sadece web trafiğine uygulanır |

Operatörün farklıysa sonuç değişebilir. Hiçbiri çalışmazsa Issue aç, operatörünü ve ne gördüğünü yaz.

## Antivirüs uyarısı <img src="Assets/ghost_main.png" alt="GhostWare" height="24" align="absmiddle" />
Exe'ye antivirüsler "şüpheli" ya da "riskli araç" diyebilir (yanlış alarm). Sebebi, içindeki `WinDivert64.sys` sürücüsünün ağ paketlerini yakalayıp değiştirebilmesi. Aynı sürücüyü GoodbyeDPI, zapret gibi tüm benzer araçlar kullanır. Exe şu an imzasızdır.

Güvenmek için kaynak kodu burada, kendin derleyebilirsin. Silinirse `%LocalAppData%\GhostWare` klasörünü antivirüs dışlamalarına ekle.

**Doğrulama:** Her release notunda exe'nin SHA-256 özeti yer alır. İndirdiğin dosyayı şununla karşılaştır:
```
certutil -hashfile GhostWare.exe SHA256
```

## Derleme
.NET 8 SDK ile:
```bash
dotnet publish -c Release
```
Çıktı: `bin/Release/net8.0-windows/win-x64/publish/GhostWare.exe`

## Lisans <img src="Assets/logo.png" alt="GhostWare" height="24" align="absmiddle" />
GhostWare'in kendi kodu **MIT** lisanslıdır (`LICENSE`). Motor olarak kullanılan [zapret](https://github.com/bol-van/zapret) (MIT) ve [WinDivert](https://github.com/basil00/WinDivert) (LGPLv3 / GPLv2) kendi lisanslarına tabidir, ayrıntı için `THIRD_PARTY_NOTICES.md` dosyasına bak.

Yazılım olduğu gibi sunulur. Kullanımın yasal sonuçları kullanıcıya aittir.
