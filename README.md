# 🐱🐶 ML.NET Image Classifier

## 📌 Proje Hakkında

Bu proje, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilmiş bir görüntü sınıflandırma uygulamasıdır.

Uygulama, ML.NET kullanılarak eğitilen bir makine öğrenmesi modeli sayesinde kullanıcı tarafından seçilen görüntünün kedi veya köpek kategorisine ait olduğunu tahmin etmektedir. Tahmin edilen kategori ve güven skoru Windows Forms arayüzünde gösterilmektedir.

## 🚀 Uygulamanın Özellikleri

- Bilgisayardan görüntü seçme
- Seçilen görüntüyü PictureBox üzerinde gösterme
- ML.NET ile görüntü sınıflandırma
- Kedi ve köpek kategorilerini tahmin etme
- Tahmin güven skorunu yüzde olarak gösterme
- Yeni veri setiyle model eğitme
- Eğitilmiş modeli kaydetme ve tekrar kullanma
- Geçersiz dosyalar ve model hataları için hata yönetimi
- Eğitim ve tahmin sırasında kullanıcıya durum bilgisi verme

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Uygulama geliştirme |
| .NET 10 | Uygulama altyapısı |
| Windows Forms | Kullanıcı arayüzü |
| ML.NET | Makine öğrenmesi |
| TensorFlow | Görüntü sınıflandırma |
| Visual Studio | Geliştirme ortamı |
| Git ve GitHub | Sürüm kontrolü |

### NuGet Paketleri

- Microsoft.ML
- Microsoft.ML.Vision
- Microsoft.ML.ImageAnalytics
- SciSharp.TensorFlow.Redist (2.10.0)

## 🧠 Model Eğitimi ve Veri Seti

Model eğitiminde Microsoft Cats vs Dogs veri seti kullanılmıştır.

| Eğitim Bilgisi | Değer |
|---|---|
| Veri seti | Cats vs Dogs |
| Kategori sayısı | 2 |
| Kategoriler | Kedi ve Köpek |
| Hazırlanan kedi görüntüsü | 100 |
| Hazırlanan köpek görüntüsü | 100 |
| Toplam hazırlanan görüntü | 200 |
| Eğitim ortamı | CPU |
| Model mimarisi | MobileNetV2 |
| Epoch | 10 |
| Batch Size | 10 |
| Eğitim oranı | %80 (hedef) |
| Doğrulama oranı | %20 (hedef) |
| Model dosyası | model.zip |

Eğitim sırasında bozuk görüntüler atlanmaktadır. Eğitilen model ZIP formatında kaydedilerek sonraki tahmin işlemlerinde kullanılmaktadır.

Veri setinin hazırlanması için `veri_hazirla.ps1` dosyası oluşturulmuştur. Veri seti, depo boyutunu artırmamak amacıyla `.gitignore` dosyasına eklenmiştir.

## 📂 Proje Yapısı

| Dosya | Açıklama |
|---|---|
| Form1.cs | Kullanıcı arayüzü ve buton işlemleri |
| ModelEgitici.cs | Görüntü işleme ve model eğitimi |
| ModelTahmin.cs | Eğitilmiş model ile tahmin yapma |
| Program.cs | Uygulamanın başlangıç noktası |
| model.zip | Eğitilmiş ML.NET modeli |
| veri_hazirla.ps1 | Veri seti hazırlama betiği |
| screenshots/ | Uygulama ekran görüntüleri |
| .gitignore | Gereksiz dosyaların Git dışında tutulması |

## ⚙️ Kurulum ve Çalıştırma

1. GitHub deposunu bilgisayarınıza klonlayın veya ZIP olarak indirin.
2. Projeyi Visual Studio ile açın.
3. Gerekli NuGet paketlerinin yüklenmesini sağlayın.
4. Projeyi derleyin.
5. F5 tuşuna basarak uygulamayı çalıştırın.
6. Görüntü Seç butonuyla bir kedi veya köpek fotoğrafı seçin.
7. Tahmin Et butonuna basarak sonucu görüntüleyin.

Eğitilmiş model proje içerisinde bulunmaktadır. Bu nedenle uygulamayı kullanmak için yeniden model eğitmek zorunlu değildir.

Yeni bir model eğitmek için veri hazırlama betiği çalıştırılabilir ve uygulamadaki Modeli Eğit butonuyla Dataset klasörü seçilebilir.

## 📸 Ekran Görüntüleri

### 1. Kedi Görüntüsü Sınıflandırma

![Kedi Tahmini](screenshots/kedi.png)

### 2. Köpek Görüntüsü Sınıflandırma

![Köpek Tahmini](screenshots/kopek.png)

## ⚠️ Bilinen Sınırlamalar

- Model yalnızca kedi ve köpek kategorileri için eğitilmiştir.
- Küçük bir veri seti kullanıldığı için bazı görüntüler yanlış sınıflandırılabilir.
- Görüntünün kalitesi ve ışık koşulları tahmin sonucunu etkileyebilir.
- Güven skorunun yüksek olması tahminin kesinlikle doğru olduğunu göstermez.
- Model eğitim süresi bilgisayarın donanımına göre değişebilir.

## 🔮 Gelecekte Yapılabilecek Geliştirmeler

- Daha fazla görüntü ile model eğitimi
- Yeni hayvan kategorilerinin eklenmesi
- Toplu görüntü sınıflandırma
- Tahmin geçmişinin kaydedilmesi
- Model başarımının bağımsız test verileriyle değerlendirilmesi

## 📚 Proje Kapsamında Öğrenilenler

Bu proje kapsamında harici NuGet paketlerinin kullanımı, makine öğrenmesi modelinin eğitilmesi, modelin uygulamaya entegre edilmesi, nesne tabanlı sınıf tasarımı, Windows Forms kontrolleri ve hata yönetimi konularında uygulama yapılmıştır.

Projenin geliştirme aşamaları Git ve GitHub kullanılarak ayrı commitler halinde kaydedilmiştir.

## 👩‍💻 Geliştirici

- **Ad Soyad:** CEMİLE AKAY
- **Öğrenci Numarası:** 250541099
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
- **Ödev:** Ek Ödev 7 — ML.NET Görüntü Sınıflandırma
