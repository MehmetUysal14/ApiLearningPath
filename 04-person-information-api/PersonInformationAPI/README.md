# 04 – PersonInformationAPI: İlk Gerçek API Mimarisi

> 📅 24.11.2026

Bu projede ilk defa **gerçek bir API mimarisine** uygun yazmaya çalıştım. Kodumu katmanlara ayırdım: `Program.cs`'den çıkıp **Models** ve **Controllers** katmanlarına geçtim.

## Katmanlar ve namespace'ler

Namespace'ler klasör yapısını takip ediyor: `ProjeAdı.KlasörAdı`

```csharp
namespace PersonInformationAPI.Models;        // Person gibi model sınıfları
namespace PersonInformationAPI.Models.Dtos;   // DTO sınıfları (alt klasör varsa)
namespace PersonInformationAPI.Controllers;   // Controller sınıfları
```

Controller içinde başka bir namespace'teki sınıfları kullanmak için `using` ile o namespace'i eklemem gerektiğini öğrendim.

## Attribute'lar

| Attribute | Ne işe yarıyor? |
|-----------|-----------------|
| `[ApiController]` | Sınıfı API controller'ı yapar ve API'ye özel davranışlar açar (örneğin hatalı istekte otomatik 400 dönmesi). |
| `[Route("/person")]` | Controller'ın kök adresini belirler: `/person` |
| `[HttpGet]` | Herhangi bir kriter olmadan direkt GET çalışır. |
| `[HttpGet("{Id:int}")]` | Adresteki id'ye göre arama yapar. `:int` bir kısıtlama, sadece sayı gelirse çalışır. |
| `[HttpGet("{Id}/{name}")]` | Hem id hem isim eşleşirse kişi bilgisini döndürür. |
| `[HttpGet("/name/{name}")]` | Girilen isme göre kişiyi döndürür. |

Not: Controller sınıfının `ControllerBase`'den miras alması, `[ApiController]`'dan bağımsız olarak sınıfın tanımında `: ControllerBase` yazarak yapılıyor. Miras aldığım için `Ok()`, `NotFound()` gibi hazır metotları kullanabiliyorum.

## Sonradan fark ettiğim bir şey 🔍

`[HttpGet("/name/{name}")]` yazarken `/` ile başladığım için adres `/person/name/...` değil, doğrudan `/name/...` oldu. Başındaki `/`, controller'ın `[Route]`'unu atlayıp o adresi baştan başlatıyor. Eğer `/person/name/...` olmasını istersem `[HttpGet("name/{name}")]` yazmam gerekiyor.

## Neyi bellekte tutuyor?

Veriler `Person` listesinde, kodun içinde duruyor (veri tabanı yok). Uygulama kapanınca sıfırlanır.

## Çalıştırmak için

```powershell
cd 04-person-information-api/PersonInformationAPI
dotnet run
```

Deneyebileceğin adresler:

- `/person` (tüm kişiler, DTO ile)
- `/person/1` (id'ye göre)
- `/person/1/Mehmet` (id + isim)
- `/name/Mehmet` (isme göre)
