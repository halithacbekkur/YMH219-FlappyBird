# YMH219-FlappyBird

**Ad Soyad:** Halid Hacbekkur  
**Öğrenci No:** 250541608  
**Ders:** Nesne Tabanlı Programlama (YMH219)

## Proje Açıklaması
C# / .NET Windows Forms ile geliştirilmiş Flappy Bird oyunu. Kuşu zıplatarak yeşil borular arasındaki boşluklardan geçirmeye çalışırsınız. Boruya, zemine çarparsanız oyun biter. Geçtiğiniz her boru 1 puan kazandırır.

## Kullanılan Teknolojiler
- C# / .NET 10 (`net10.0-windows`), Windows Forms
- GDI+ ile çizim (çift tamponlu özel `Control`), `System.Windows.Forms.Timer` + `Stopwatch` ile oyun döngüsü
- Ek NuGet paketi gerekmez

## Özellikler
- `Timer` tabanlı oyun döngüsü; gerçek geçen süreye göre (kare hızından bağımsız) hareket
- **Yer çekimi** ve **klavye/fare ile zıplama**
- **Sürekli üretilen, rastgele boşluklu hareketli engeller** (her zaman geçilebilir kalacak şekilde)
- **Çarpışma tespiti** (daire–dikdörtgen) ve **Oyun Bitti** ekranı
- **Skor** ve kalıcı **en yüksek skor** (`%APPDATA%\YMH219-FlappyBird\enyuksek.txt`)
- **Yeni Oyun** düğmesi ve klavye kısayolu
- Duraklatma, skor arttıkça hafif hızlanma, kanat çırpma ve kayan zemin/bulut animasyonları

## Kontroller
| Tuş | İşlev |
|---|---|
| `Boşluk` / `↑` / `W` / fare sol tık | Zıpla (ilk basış oyunu başlatır) |
| `P` / `Esc` | Duraklat / devam et |
| `Enter` (oyun bitince) / `R` (her zaman) / **YENİ OYUN** düğmesi | Yeni oyun |

## Kod Yapısı (OOP)
| Dosya | Görev |
|---|---|
| `Kus.cs` | Kuş: konum, hız, yer çekimi ve zıplama |
| `Boru.cs` | Engel: boşluk konumu ve daire–dikdörtgen çarpışma |
| `Oyun.cs` | Arayüzden bağımsız oyun mantığı: durum yönetimi (`Hazir`, `Oynaniyor`, `OyunBitti`), engel üretimi, skor |
| `OyunPaneli.cs` | Tüm çizim işlemleri (gökyüzü, borular, kuş, ekranlar) |
| `Form1.cs` | Zamanlayıcı, klavye/fare olayları, Yeni Oyun düğmesi, rekor kaydı |

## Kurulum ve Çalıştırma
1. [.NET 10 SDK](https://dotnet.microsoft.com/download) ve Windows gerekir.
2. Depoyu klonlayın:
   ```
   git clone https://github.com/halithacbekkur/YMH219-FlappyBird.git
   cd YMH219-FlappyBird
   ```
3. Visual Studio ile `YMH219-FlappyBird.csproj` dosyasını açıp **F5** ile çalıştırın veya:
   ```
   dotnet run
   ```

## Ekran Görüntüleri
| Başlangıç | Oyun | Oyun Bitti |
|---|---|---|
| ![Başlangıç](screenshots/1-hazir.png) | ![Oyun](screenshots/2-oynaniyor.png) | ![Oyun Bitti](screenshots/4-oyun-bitti.png) |

## Bilinen Sınırlamalar
- Ses efekti yoktur.
- Zorluk yalnızca boru hızının artmasıyla yükselir (boşluk boyutu sabittir).
- Yalnızca Windows'ta çalışır.
