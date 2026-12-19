# 01 – Minimal API ve `MapGet`

> 📅 09.11.2026

API öğrenme yolculuğumda ilk adımımı bu proje ile attım. Burada sadece kod yazmaya odaklanmadım, terminal becerilerimi de geliştirmeye çalıştım.

## Bu projede ne yaptım?

Basit, giriş seviyesi bir **minimal API** ile çalıştım. `app.MapGet()` ile bir HTTP GET isteğinin nasıl çalıştığını öğrendim.

## Öğrendiklerim

- `MapGet`, ikinci parametre olarak bir **lambda expression** alıyor ve tam olarak bir fonksiyon gibi davranıyor.
- Lambda içinden `return` ile döndürdüğüm nesne **otomatik olarak JSON'a çevrilip** tarayıcıda görüntüleniyor. (Düz bir `string` döndürürsem JSON değil düz metin olarak görünüyor.)
- **`record`** yapısını araştırdım: Sadece veri taşımak için tasarlanmış, kısa yazılan, değiştirilemeyen (immutable) bir tür. İçindeki değerler aynıysa iki record eşit sayılıyor. Bu yüzden API'lerde veri taşıyan sınıflar için sık kullanılıyor.
- Projenin içindeki `WeatherForecast` record'u ve `/weatherforecast` endpoint'i `dotnet new webapi` şablonuyla hazır geliyor. Onu inceledim, kendi yazdığım kısım `/person` endpoint'i.

## Terminal tarafında öğrendiklerim 💻

Bu yolculukta klasörler arasında terminalden dolaşıyorum:

```powershell
mkdir api-ornek                       # klasör aç
cd api-ornek                          # klasöre gir
New-Item notlar.txt                   # yeni dosya oluştur (PowerShell)
dotnet new webapi -n ProjeAdi         # terminalden Web API projesi oluştur
code .                                # bulunduğum klasörü VS Code'da aç
```

## Çalıştırmak için

```powershell
cd 01-minimal-api-mapget/ApiWebhookLearning
dotnet run
```

Terminalde çıkan adresi (`localhost:....`) tarayıcıda açıp sonuna şunları yazabilirsin:

- `/weatherforecast` (şablondan gelen örnek)
- `/person` (benim yazdığım endpoint)
