# Poznej Hradem (PoznejHrademMaui)

> **English:** Poznej Hradem is a mobile city guide for Jindřichův Hradec, built with .NET MAUI for Android and iOS.
> It combines a guided route with a map, detail pages for places of interest and a QR-code puzzle ("tajenka") with an Android home-screen widget.
> It is a port of an earlier Xamarin app; the user interface and all content are in Czech only.

Mobilní průvodce městem Jindřichův Hradec. Aplikace provede návštěvníka po zajímavých místech, ukáže je na mapě a nabídne hru s QR kódy, jejíž tajenku si hráč postupně skládá.

<!-- Sem přidej 2–3 screenshoty, např. ![Mapa trasy](docs/mapa.png) -->

## Co aplikace umí

- **Úvodní stránka a „Jak a proč hrát“**: představení města, historie a pravidla hry.
- **Seznam míst a mapa trasy**: místa na trase jsou zobrazená v mapě a po klepnutí na pin se otevře detail.
- **Detail místa**: fotogalerie, popis, zajímavosti, otevírací doba a kontakty. Z kontaktů se dá jedním klepnutím spustit navigace, hovor, e-mail nebo web.
- **QR tajenka**: skenování QR kódů na trase, průběžné odkrývání tajenky (ukládá se lokálně do SQLite), Android widget a zkratka „Skenuj“ na ikoně aplikace.
- **Formulář do slosování**: po vyluštění tajenky lze odeslat kontaktní údaje a fotku vstupenky (vyfocenou přímo v aplikaci, nebo vybranou z galerie).
- Podpora světlého i tmavého motivu.

## Technologie

- .NET 10, .NET MAUI (Android a iOS)
- [Camera.MAUI](https://github.com/hjam40/Camera.MAUI) + ZXing pro čtení QR kódů
- [sqlite-net-pcl](https://github.com/praeclarum/sqlite-net) pro lokální uložení postupu
- CommunityToolkit.Maui a CommunityToolkit.Mvvm
- Microsoft.Maui.Controls.Maps (na Androidu Google Maps)
- SkiaSharp pro zmenšení fotky před odesláním

## Sestavení a spuštění

Požadavky: .NET 10 SDK a MAUI workload. Pro iOS navíc macOS s Xcode. Android cílí na API 25 (Android 7.1) a vyšší.

```bash
dotnet workload install maui
dotnet build PoznejHrademMaui.csproj -f net10.0-android
dotnet build PoznejHrademMaui.csproj -t:Run -f net10.0-android   # spuštění na zařízení/emulátoru
```

### Google Maps klíč

Mapa na Androidu potřebuje klíč pro *Maps SDK for Android*. Klíč v `Platforms/Android/AndroidManifest.xml` (`com.google.android.geo.API_KEY`) patří oficiálnímu buildu aplikace. Pro vlastní build si v Google Cloud Console vytvoř vlastní klíč, omez ho na svůj package name a SHA-1 podpisového certifikátu a hodnotu v manifestu nahraď.

### Oprávnění

- Android: `INTERNET`, `ACCESS_NETWORK_STATE`, `CAMERA`
- iOS: popisy použití kamery a knihovny fotek jsou v `Platforms/iOS/Info.plist`

## Struktura projektu

| Složka | Obsah |
|---|---|
| `Pages/` | stránky aplikace (úvod, pravidla, tajenka, seznam míst, mapa, detail místa) |
| `Components/` | vlastní ovládací prvky |
| `DataManager/` | data o místech a práce s databází |
| `Models/` | datové modely |
| `Services/` | služby a zprávy mezi částmi aplikace |
| `Platforms/Android/` | widget, zkratka na skenování, vlastní handler mapy, manifest |
| `Platforms/iOS/` | `Info.plist` a platformní kód |
| `Resources/` | obrázky, ikony, styly a texty stránek |

## Stav projektu

Aplikace je funkční. Kvíz u jednotlivých míst zatím není dokončený.

## Původ, obsah a licence

Projekt je port starší aplikace psané v Xamarin.Forms na .NET MAUI s dalšími úpravami (například focení vstupenky přímo z aplikace).
<!-- Doplň: kdo je autorem původní aplikace a pro koho vznikla. -->

Licence zatím není určena. Do jejího doplnění platí **všechna práva vyhrazena**, tedy kód ani obsah nelze bez svolení autora dále šířit ani upravovat. Texty a fotografie o městě a památkách mohou mít vlastní autory a nejsou touto repozitářem nabízeny jako volný obsah.
