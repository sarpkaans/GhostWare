# GhostWare 👻

Windows için tek tıkla çalışan, arayüzlü DPI atlatma aracı. Motor olarak [zapret](https://github.com/bol-van/zapret) kullanır.
Discord ve Roblox gibi sitelerin ISS kaynaklı engellerini aşmaya çalışır.

## Kullanım
1. [Releases](../../releases) sayfasından `GhostWare.exe` dosyasını indir.
2. Yönetici olarak çalıştır, **BAŞLAT**'a bas.
3. Çalışmazsa ⚙ → **Otomatik bul** ile çalışan profili bulsun.

Kurulum gerekmez, .NET de gerekmez. Motor dosyaları exe'nin içinde gelir.

## Özellikler
- Tepside çalışma, Windows ile başlama, açılınca otomatik bağlanma
- Hafif / Dengeli / Güçlü profiller ve otomatik profil bulma
- Profilleri `%AppData%\GhostWare\settings.json` içinden düzenleyebilirsin

## Bir site açılmıyorsa
GhostWare varsayılan olarak **tüm** web trafiğine uygulanır (GoodbyeDPI gibi). Bazı siteler (EBA, e-Devlet, bankalar)
paket oynatmaya sinirlenebilir. ⚙ → **Hariç tutulan siteler** ile `exclude.txt` dosyasını aç, alan adını yeni satıra yaz,
GhostWare'i durdurup yeniden başlat. Bu listedeki siteler olduğu gibi geçer.

## Windows ile başlatma
Yönetici izni gerektiği için Başlangıç uygulamaları listesinde değil, **Görev Zamanlayıcı**'da `GhostWare` görevi olarak görünür.
Açılışta otomatik bağlanması için "Açılınca otomatik bağlan" da işaretli olmalı.

## Bilmen gerekenler
- **DNS engelini aşmaz.** Site hâlâ açılmıyorsa Windows'ta güvenli DNS (DoH) aç.
- **IP'ni değiştirmez.** Discord Görevleri gibi bölgeye bağlı şeyler bu yüzden değişmez.
- Sonuç operatöre göre değişir. Senin için hangi profilin çalıştığını Issue olarak paylaşırsan diğerlerine yardımı olur.
- Antivirüsler WinDivert sürücüsünü (paket yakalayıcı) şüpheli görüp silebilir. Dışlamalara `%LocalAppData%\GhostWare` klasörünü ekle.
- GoodbyeDPI ile aynı anda çalıştırma, çakışır.

## Test durumu (dürüst not)
| Profil | Durum |
|---|---|
| Güçlü | Geliştiricinin kendi bağlantısında Roblox görselleri ve Discord ile çalıştı |
| Dengeli | **Denenmedi.** Güçlü'nün TCP yöntemini kullanır, kapsamı daha dar |
| Hafif | **Denenmedi.** Sadece web trafiğine uygulanır |

Operatörün farklıysa sonuç değişebilir. Hiçbiri çalışmazsa Issue aç, operatörünü ve ne gördüğünü yaz.

## Antivirüs uyarısı
Exe'ye antivirüsler "şüpheli" ya da "riskli araç" diyebilir (yanlış alarm). Sebebi, içindeki WinDivert sürücüsünün
ağ paketlerini yakalayıp değiştirebilmesi. Aynı sürücüyü GoodbyeDPI, zapret gibi tüm benzer araçlar kullanır.
Güvenmek için kaynak kodu burada, kendin derleyebilirsin. İndirdiğin dosyanın bu repodan geldiğinden emin ol.
Silinirse `%LocalAppData%\GhostWare` klasörünü antivirüs dışlamalarına ekle.

## Derleme
.NET 8 SDK ile: `dotnet publish -c Release`
Çıktı: `bin/Release/net8.0-windows/win-x64/publish/GhostWare.exe`

## Kod imzalama politikası
**Durum:** Şu an release'teki `GhostWare.exe` **imzasızdır**. Ücretsiz açık kaynak imzası için
[SignPath Foundation](https://signpath.org/) programına başvurulacak. Onaylanırsa bu bölüm güncellenecek ve
şu ifade eklenecek: *"Free code signing provided by SignPath.io, certificate by SignPath Foundation."*

- **Roller:** Kod yazan, inceleyen ve imza onaylayan: [@KULLANICI_ADIN](https://github.com/KULLANICI_ADIN)
- **Sadece bu repodan** GitHub Actions ile derlenen dosyalar imzaya gönderilir. Bilgisayarda elle derlenenler gönderilmez.
- İçindeki zapret, WinDivert ve Cygwin dosyaları üçüncü taraf bileşenlerdir ve kendi lisanslarına tabidir
  (`THIRD_PARTY_NOTICES.md`).
- **Gizlilik:** GhostWare hiçbir veri toplamaz ve hiçbir yere göndermez. Tek ağ isteği, "Otomatik bul" sırasında
  Discord, Roblox ve YouTube sunucularına yapılan erişim testidir.
- **Doğrulama:** Her release notunda exe'nin SHA-256 özeti yer alır. Windows'ta `certutil -hashfile GhostWare.exe SHA256`
  ile kendi indirdiğin dosyanın özetini karşılaştırabilirsin.

## Lisans / Kaynaklar
GhostWare'in kendi kodu **MIT** lisanslıdır (`LICENSE`).
Üçüncü taraf bileşenler için `THIRD_PARTY_NOTICES.md` dosyasına bak. Sorumluluk: yazılım olduğu gibi sunulur;
kullanımın yasal sonuçları kullanıcıya aittir.
