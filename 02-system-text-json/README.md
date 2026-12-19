# 02 – System.Text.Json

> 📅 09.11.2026

İlk minimal API çalışmamda sistemin verileri ekrana **nasıl JSON olarak bastığını** merak ettim ve bunun üzerine bir araştırma yaptım.

## Neyi öğrendim?

Arka planda `System.Text.Json` kütüphanesindeki **`JsonSerializer`** sınıfı çalışıyormuş. ASP.NET Core, bir endpoint'ten nesne döndürdüğümde bunu varsayılan olarak kullanıyor.

Bu projede aynı mantığı kendi elimle uyguladım:

1. Bir nesne oluşturdum (anonymous object).
2. `JsonSerializer.Serialize()` ile **JSON metnine çevirip** ekrana yazdırdım.
3. Bu JSON metnini `JsonDocument.Parse()` ile açıp `GetProperty()` ile içindeki değerleri okuyup tekrar değişkenlere atadım.

Küçük bir aha noktası: Düz `JsonSerializer.Serialize` çıktısındaki alan adları `Name`, `Age` gibi büyük harfle başlıyor. ASP.NET Core ise API cevaplarında varsayılan olarak `name`, `age` (camelCase) kullanıyor. İkisi arasındaki bu farkı not ettim.

## Takıldığım yer 🐛

`JsonSerializer` kullanırken Serialize ve Deserialize yapmak istediğim yerlerde hata aldım. SDK ve .NET sürümümü güncelleyip `System.Text.Json` kullanımını doğru şekilde projeye dahil edince sorunu aştım.

## Sırada

Burada JSON'u `JsonDocument` ile elle okudum. Sıradaki adım, `JsonSerializer.Deserialize<T>()` ile JSON'u doğrudan hazır bir sınıfa/record'a çevirmeyi denemek.

## Çalıştırmak için

```powershell
cd 02-system-text-json
dotnet run
```

Konsola önce JSON metni, sonra okunan `Name` ve `Age` değerleri yazılır.
