# 03 – Anonymous Object ve DTO'ya Giriş

> 📅 11.11.2026

`MapGet()` ile yaptığım örneği bir adım daha ileri taşıdım. İleride daha karmaşık projelerde kullanacağım **DTO** mantığının küçük bir simülasyonunu yaptım.

## Bu projede ne yaptım?

`Id`, `Name`, `Age` ve `Department` özelliklerine sahip bir `Student` sınıfım var. Bu sınıfı üç farklı şekilde kullanıcıya gösterdim:

| Endpoint | Ne döndürüyor? |
|----------|----------------|
| `/student` | Student nesnesinin tamamı |
| `/student/summary` | **Anonymous object** ile sadece `Id` ve `Name` |
| `/student/details` | **`StudentDto`** ile `Id`, `Name` ve `Department` |

## Öğrendiklerim

- **Anonymous object** ile, elimdeki nesnenin sadece istediğim özelliklerini kullanıcıya gösterebiliyorum. Ama sadece yazıldığı metodun içinde yaşıyor, adı ve tekrar kullanılabilir bir tipi yok.
- **DTO (Data Transfer Object)** ise aynı fikrin adı olan, her yerde kullanabileceğim bir sınıf hali. Kullanıcıya her bilgiyi değil, sadece göstermek istediğim bilgiyi taşıyor.
- İlk defa bir **`Models`** klasörü oluşturup `StudentDto`'yu oraya yazdım, sonra `Student` nesnesinden DTO'nun içini doldurdum.

## Çalıştırmak için

```powershell
cd 03-minimal-api-anonymous-dto/StudentInformationAPI
dotnet run
```

Terminalde çıkan adresin sonuna `/student`, `/student/summary` veya `/student/details` ekleyip tarayıcıda açabilirsin.
