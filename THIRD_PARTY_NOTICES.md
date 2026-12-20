# Üçüncü taraf bileşenler

GhostWare, paket işleme motoru olarak aşağıdaki açık kaynak yazılımları **değiştirmeden** içerir.
Dosyalar [zapret-win-bundle](https://github.com/bol-van/zapret-win-bundle) paketinden alınmıştır ve
çalışma anında `%LocalAppData%\GhostWare\engine` klasörüne ayrı dosyalar olarak açılır.

| Bileşen | Lisans | Kaynak |
|---|---|---|
| zapret (`winws.exe`) | MIT | https://github.com/bol-van/zapret |
| WinDivert (`WinDivert.dll`, `WinDivert64.sys`) | LGPLv3 veya GPLv2 | https://github.com/basil00/WinDivert |
| Cygwin runtime (`cygwin1.dll`) | LGPL (istisnalı), kesin metin için Cygwin sitesine bak | https://www.cygwin.com |

Lisans metinleri `third_party/` klasöründe. Kaynak kodlarına yukarıdaki bağlantılardan ulaşabilirsiniz.
