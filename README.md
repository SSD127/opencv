# 🖐️ OpenCV El Tanıma Sistemi

C# ve OpenCvSharp ile gerçek zamanlı el tanıma ve jest algılama projesi.

## 📋 Proje Hakkında

Bu proje, bilgisayar kamerasından gerçek zamanlı el tespiti yaparak parmak sayısını ve el jestlerini algılayan bir masaüstü uygulamasıdır.

## ✨ Özellikler

- 🎥 Gerçek zamanlı kamera görüntüsü işleme
- 🖐️ Ten rengi tespiti ile el algılama
- 🔢 Parmak sayma (Convex Hull algoritması)
- 🎯 Jest tanıma (Barış işareti, yardım işareti, vb.)
- 📊 Görsel geri bildirim (konturlar, maskeler)

## 🎯 Tanınan Jestler

| Parmak | Jest |
|--------|------|
| 1 | Yumruk / İşaret Parmağı |
| 2 | Zafer / Barış İşareti ✌️ |
| 3 | Üç Parmak |
| 4 | Dört Parmak |
| 5 | **YARDIM İŞARETİ / Açık El** 🖐️ |

## 🚀 Hızlı Başlangıç

### Gereksinimler
- .NET SDK 8.0 veya üzeri
- Windows işletim sistemi
- Webcam

### Kurulum ve Çalıştırma

```bash
# Projeyi klonlayın
git clone https://github.com/SSD127/opencv-el-tanima.git

# OpenCvConsole klasörüne gidin
cd opencv-el-tanima/OpenCvConsole

# Paketleri yükleyin
dotnet restore

# Uygulamayı çalıştırın
dotnet run
```

## 🛠️ Teknolojiler

- **C# / .NET 8.0**
- **OpenCvSharp4** - OpenCV için C# wrapper
- **OpenCV** - Bilgisayarlı görü kütüphanesi

## 📖 Algoritma

1. **Ten Rengi Tespiti**: HSV renk uzayında ten rengini maskeler
2. **Kontur Tespiti**: En büyük ten renkli alanı bulur
3. **Convex Hull**: Elin dışbükey zarfını hesaplar
4. **Convexity Defects**: Parmak aralarındaki çukurları tespit eder
5. **Parmak Sayma**: Açı ve derinlik kontrolü ile parmak sayısını belirler
6. **Jest Tanıma**: Parmak sayısına göre jesti isimlendirmr

## 💡 İpuçları

- ✋ İyi ışıklandırma kullanın
- 📐 Düz, tek renkli arka plan tercih edin
- 🖐️ Parmakları açık tutun
- 📏 Kameradan 30-50 cm uzaklıkta olun

## 📂 Proje Yapısı

```
opencv/
├── OpenCvConsole/
│   ├── Program.cs          # Ana uygulama
│   ├── OpenCvConsole.csproj
│   └── README.md
├── .gitignore
├── LICENSE
└── README.md
```

## 📝 Lisans

MIT License - Detaylar için [LICENSE](LICENSE) dosyasına bakın.

## 🤝 Katkıda Bulunma

1. Fork edin
2. Feature branch oluşturun (`git checkout -b feature/amazing-feature`)
3. Değişikliklerinizi commit edin (`git commit -m 'Harika özellik eklendi'`)
4. Branch'inizi push edin (`git push origin feature/amazing-feature`)
5. Pull Request açın

## 📧 İletişim

Sorularınız için issue açabilirsiniz.

---

⭐ Projeyi beğendiyseniz yıldız vermeyi unutmayın!

