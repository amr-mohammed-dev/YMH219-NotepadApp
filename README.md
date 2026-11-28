# YMH219-NotepadApp

Windows Forms ile geliştirilmiş, notları kalıcı olarak saklayan basit bir Not Defteri uygulamasıdır. Notlar JSON dosyasına serileştirilir ve uygulama her açıldığında otomatik olarak geri yüklenir.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- System.Text.Json (serileştirme)
- System.IO (dosya işlemleri)
- Visual Studio, Git ve GitHub

Ek bir NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/amr-mohammed-dev/YMH219-NotepadApp.git`
2. `YMH219-NotepadApp.slnx` dosyasını Visual Studio ile açın.
3. Visual Studio'da **Start (▶)** düğmesine basarak çalıştırın.

## Temel Özellikler

- Başlık ve içerikten oluşan not ekleme, listeleme, düzenleme ve silme
- Notların `notlar.json` dosyasına kaydedilmesi, uygulama açılışında otomatik yüklenmesi
- Seçilen notu `.txt` dosyası olarak dışa aktarma
- Her notun oluşturma ve düzenleme tarihinin tutulması
- Dosya yok veya bozuk olduğunda hata yönetimi (try/catch)
- Her işlemden sonra otomatik kaydetme

## Ekran Görüntüleri

![Ana ekran](screenshot1.png)

![TXT dışa aktarma](screenshot2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Arama ve filtreleme özelliği yoktur.
- Kategori veya etiket desteği yoktur.
- Not içeriğinde biçimlendirme (kalın, italik vb.) desteklenmez.

## Öğrenci Bilgileri

**Ad Soyad:** Amr Mohammed

**Öğrenci Numarası:** 240541612
