# Spinlog

Spinlog, dinlediğin albümleri kaydedebileceğin, 1 ile 5 arasında puanlayabileceğin ve her albüm için kısa bir not yazabileceğin bir müzik günlüğüdür. Kayıtlar cihazdaki SQLite veritabanında saklanır.

## Ekranlar

- **Albums** — Albüm veya sanatçı adına göre arama yapabilir ve kayıt silebilirsin.
- **Add** — Albüm adını, sanatçıyı ve puanı girerek kayıt oluşturabilirsin. Çıkış yılı ve yorum isteğe bağlıdır.
- **Profile** — Ortalama puanı, en yüksek puanlı üç albümü ve puan dağılımını görebilirsin.

## Android’de çalıştırma

.NET 10 SDK, .NET MAUI ve Android SDK kurulu olmalı. Android emülatörünü başlattıktan sonra `Spinlog.csproj` dosyasının bulunduğu dizinde şu komutu çalıştır.

```sh
dotnet build -t:Run -f net10.0-android
```
