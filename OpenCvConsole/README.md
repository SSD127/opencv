# 🖐️ OpenCV El Tanıma Sistemi

Bu proje, **OpenCvSharp** kullanarak C# dilinde **gerçek zamanlı el tanıma ve jest algılama** yapan bir uygulamadır.

## ✨ Özellikler

- 🎥 **Gerçek Zamanlı Kamera Görüntüsü** - Bilgisayar kamerasından canlı video akışı
- 🖐️ **El Tespiti** - Ten rengi tespiti ile el algılama
- 🔢 **Parmak Sayma** - Açık parmak sayısını tespit etme
- 🎯 **Jest Tanıma** - El hareketlerini anlama ve isimlendirme
- 📊 **Görsel Geri Bildirim** - El konturu, parmak noktaları ve maskeleme

## 🎯 Tanınan Jestler

| Parmak Sayısı | Jest Adı |
|--------------|----------|
| 1 | Yumruk / İşaret Parmağı |
| 2 | Zafer / Barış İşareti ✌️ |
| 3 | Üç Parmak |
| 4 | Dört Parmak |
| 5 | **YARDIM İŞARETİ / Açık El** 🖐️ |

## 🚀 Gereksinimler

- **.NET SDK 8.0** veya üzeri
- **Windows** işletim sistemi (OpenCvSharp4.runtime.win paketi kullanıldığı için)
- **Webcam** (bilgisayar kamerası)

## 📦 Kullanılan Paketler

- `OpenCvSharp4` (v4.11.0.20250507) - Ana OpenCV kütüphanesi
- `OpenCvSharp4.runtime.win` (v4.11.0.20250507) - Windows native DLL'leri
- `OpenCvSharp4.Extensions` (v4.11.0.20250507) - Ek yardımcı fonksiyonlar

## 🔧 Kurulum

1. Projeyi klonlayın:
```bash
git clone https://github.com/SSD127/opencv-el-tanima.git
cd opencv-el-tanima/OpenCvConsole
```

2. Paketleri geri yükleyin:
```bash
dotnet restore
```

## ▶️ Çalıştırma

Projeyi derleyin ve çalıştırın:
```bash
dotnet run
```

Programı kapatmak için kamera penceresinde **'q'** veya **'ESC'** tuşuna basın.

## 📝 Program Nasıl Çalışır?

### 1. **Ten Rengi Tespiti**
- Kamera görüntüsünü HSV renk uzayına çevirir
- Ten rengi aralığında maskeleme yapar
- Gürültüyü temizlemek için morfolojik işlemler uygular

### 2. **El Konturunun Bulunması**
- Maskelenmiş görüntüdeki en büyük konturu bulur
- Bu kontur muhtemelen el olacaktır

### 3. **Parmak Sayma Algoritması**
- **Convex Hull** (Dışbükey Zarf) hesaplar
- **Convexity Defects** (Dışbükeylik Kusurları) bulur
- Parmak aralarındaki çukurları tespit eder
- Açı ve derinlik kontrolü ile parmakları sayar

### 4. **Jest Tanıma**
- Parmak sayısına göre jest adı belirler
- 5 parmak = **YARDIM İŞARETİ** 🖐️

## 💡 İpuçları

- ✋ **İyi Işıklandırma**: El tanımanın doğru çalışması için oda iyi aydınlatılmalı
- 📐 **Düz Arka Plan**: Tek renkli, ten renginden farklı bir arka plan kullanın
- 🖐️ **Açık El**: Parmakları açık bir şekilde gösterin
- 📏 **Mesafe**: Kameradan 30-50 cm uzaklıkta tutun
- 🎨 **Ten Rengi Ayarı**: Farklı ten tonları için HSV değerlerini ayarlayabilirsiniz (Program.cs, satır 86-87)

## 🖼️ Pencereler

Program 2 pencere açar:

1. **"El Tanima - Kamera"**: 
   - Gerçek kamera görüntüsü
   - Yeşil çizgiler: El konturu
   - Mavi çizgiler: Convex hull
   - Kırmızı noktalar: Parmak araları
   - Sarı yazı: Jest adı ve parmak sayısı

2. **"El Tanima - Maske"**:
   - Ten rengi maskesi
   - Beyaz = El bölgesi
   - Siyah = Arka plan

## 📚 OpenCV Hakkında

**OpenCV** (Open Source Computer Vision), gerçek zamanlı görüntü işleme için kullanılan güçlü bir kütüphanedir.

### Kullanım Alanları:
- Yüz tanıma
- Nesne tespiti
- Video analizi
- Görüntü filtreleme
- Makine öğrenmesi

### Daha Fazla Örnek:

#### Görüntü Yükleme
```csharp
using var img = Cv2.ImRead("resim.jpg");
Cv2.ImShow("Resim", img);
Cv2.WaitKey(0);
```

#### Gri Tonlamaya Çevirme
```csharp
using var img = Cv2.ImRead("resim.jpg");
using var gray = new Mat();
Cv2.CvtColor(img, gray, ColorConversionCodes.BGR2GRAY);
Cv2.ImShow("Gri Ton", gray);
Cv2.WaitKey(0);
```

#### Kamera Yakalama
```csharp
using var capture = new VideoCapture(0); // 0 = varsayılan kamera
using var frame = new Mat();

while (true)
{
    capture.Read(frame);
    if (frame.Empty()) break;
    
    Cv2.ImShow("Kamera", frame);
    if (Cv2.WaitKey(30) == 27) break; // ESC tuşu
}
```

## 📖 Daha Fazla Bilgi

- **OpenCvSharp Dökümantasyon**: https://github.com/shimat/opencvsharp
- **OpenCV Resmi Site**: https://opencv.org/
- **.NET SDK**: https://dotnet.microsoft.com/download

## 📄 Lisans

Bu proje eğitim amaçlıdır ve özgürce kullanılabilir.


