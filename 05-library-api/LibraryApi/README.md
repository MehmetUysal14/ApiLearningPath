# 05 – LibraryAPI: HttpPost ile Veri Ekleme

> 📅 25.11.2026

Bir konuyu tüm yönleriyle kavrayabilmek ve öğrenme eğrimi dik tutabilmek için **pratik yapmak** çok önemli. Bu yüzden yeni örneğim, kütüphanedeki kitapları gösteren **LibraryAPI** oldu.

## Bu projede ne yaptım?

Bir önceki örnekte öğrendiğim `HttpGet`'in yanında ilk defa **`HttpPost`** metodunu da öğrendim. Çalıştığım kitap listesine bu yöntemle yeni kitap ekleyip listemi genişlettim.

## Endpoint'ler

| Metot | Adres | Ne yapıyor? |
|-------|-------|-------------|
| GET | `/api/books` | Tüm kitapları özet (DTO) olarak listeler |
| GET | `/api/books/{id}` | Id'ye göre tek kitabı getirir |
| GET | `/api/books/search?genre=...` | Türe göre kitapları arar (**query string**) |
| POST | `/api/books` | Yeni kitap ekler |

## Öğrendiklerim

- **`HttpPost`** ile gönderdiğim veriyi `BookCreateDto` ile karşılayıp, içinden gerçek `Book` nesnesini oluşturdum.
- Kayıt eklerken eksik/hatalı veriyi `BadRequest` (400), bulunamayan kaydı `NotFound` (404), başarılı eklemeyi `Created` (201) ile cevapladım. Doğru durum kodlarını kullanmanın önemini öğrendim.
- Adresin içine değil, `?genre=...` şeklinde **query string** ile parametre almayı denedim.
- Kullanıcıya her şeyi göstermemek için `BookSummaryDto` kullandım.

## Not

Kitaplar bellekte (`static` bir listede) duruyor. Uygulamayı kapatıp açınca eklediğim kitaplar kayboluyor. Verileri kalıcı hale getirmek için veri tabanı öğrenmem gerekecek.

## Çalıştırmak için

```powershell
cd 05-library-api/LibraryApi
dotnet run
```

Bu projede **Swagger** var. Terminalde çıkan adresin sonuna `/swagger` yazıp tarayıcıdan endpoint'leri tıklayarak deneyebilirsin (POST'u da).
