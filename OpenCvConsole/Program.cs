using OpenCvSharp;

namespace OpenCvConsole;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== OpenCV El Tanima Demo ===\n");
        Console.WriteLine("Kamera açılıyor...");

        // Kamera bağlantısı aç (0 = varsayılan kamera)
        using var capture = new VideoCapture(0);
        
        if (!capture.IsOpened())
        {
            Console.WriteLine("HATA: Kamera açılamadı!");
            Console.WriteLine("Lütfen kameranızın bağlı ve çalışır durumda olduğundan emin olun.");
            return;
        }

        Console.WriteLine("Kamera başarıyla açıldı!");
        Console.WriteLine("✋ Elinizi kameraya gösterin!");
        Console.WriteLine("Çıkmak için 'q' veya 'ESC' tuşuna basın.\n");

        using var frame = new Mat();
        using var hsvFrame = new Mat();
        using var mask = new Mat();
        using var kernel = Cv2.GetStructuringElement(MorphShapes.Ellipse, new Size(5, 5));
        
        // Kameradan sürekli görüntü al
        while (true)
        {
            // Kameradan bir kare oku
            capture.Read(frame);
            
            if (frame.Empty())
            {
                Console.WriteLine("Boş kare alındı, döngü sonlandırılıyor...");
                break;
            }

            // El tespiti yap
            var (fingerCount, gesture) = DetectHandGesture(frame, hsvFrame, mask, kernel);

            // Sonuçları ekrana yazdır
            Cv2.PutText(frame, $"Parmak Sayisi: {fingerCount}", 
                        new Point(10, 30), 
                        HersheyFonts.HersheySimplex, 0.8, Scalar.LimeGreen, 2);

            if (!string.IsNullOrEmpty(gesture))
            {
                Cv2.PutText(frame, $"Jest: {gesture}", 
                            new Point(10, 70), 
                            HersheyFonts.HersheySimplex, 1.0, Scalar.Yellow, 2);
            }

            Cv2.PutText(frame, "ESC ile cik", 
                        new Point(10, frame.Height - 10), 
                        HersheyFonts.HersheySimplex, 0.5, Scalar.White, 1);

            // Görüntüleri göster
            Cv2.ImShow("El Tanima - Kamera", frame);
            Cv2.ImShow("El Tanima - Maske", mask);

            // Tuş kontrolü (1ms bekle)
            var key = Cv2.WaitKey(1);
            if (key == 'q' || key == 'Q' || key == 27) // 'q', 'Q' veya ESC
            {
                break;
            }
        }

        // Temizlik
        Cv2.DestroyAllWindows();
        Console.WriteLine("\nKamera kapatıldı. Program sonlandı.");
    }

    static (int fingerCount, string gesture) DetectHandGesture(Mat frame, Mat hsvFrame, Mat mask, Mat kernel)
    {
        // BGR'den HSV'ye çevir (ten rengi tespiti için)
        Cv2.CvtColor(frame, hsvFrame, ColorConversionCodes.BGR2HSV);

        // Ten rengi aralığı (HSV formatında)
        // Not: Işık koşullarına göre bu değerleri ayarlayabilirsiniz
        var lowerSkin = new Scalar(0, 20, 70);
        var upperSkin = new Scalar(20, 255, 255);

        // Ten rengini maskele
        Cv2.InRange(hsvFrame, lowerSkin, upperSkin, mask);

        // Morfolojik işlemler (gürültü temizleme)
        Cv2.Erode(mask, mask, kernel, iterations: 2);
        Cv2.Dilate(mask, mask, kernel, iterations: 2);
        Cv2.GaussianBlur(mask, mask, new Size(5, 5), 0);

        // Konturları bul
        Cv2.FindContours(mask, out var contours, out _, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

        if (contours.Length == 0)
            return (0, "El bulunamadi");

        // En büyük konturu bul (el olması muhtemel)
        var maxContour = contours.OrderByDescending(c => Cv2.ContourArea(c)).FirstOrDefault();
        
        if (maxContour == null || Cv2.ContourArea(maxContour) < 5000)
            return (0, "El bulunamadi");

        // Konveks gövde (convex hull) hesapla
        var hull = Cv2.ConvexHull(maxContour, true);
        
        // Konveks kusurları (convexity defects) hesapla - parmakları bulmak için
        var hullIndices = Cv2.ConvexHullIndices(maxContour);
        
        if (hullIndices.Length > 3)
        {
            var defects = Cv2.ConvexityDefects(maxContour, hullIndices);

            // Parmak sayısını say
            int fingerCount = 0;

            if (defects != null && defects.Length > 0)
            {
                foreach (var defect in defects)
                {
                    var start = maxContour[defect.Item0];
                    var end = maxContour[defect.Item1];
                    var far = maxContour[defect.Item2];
                    var depth = defect.Item3 / 256.0;

                    // Parmaklar arası mesafe ve açı kontrolü
                    if (depth > 20) // Yeterince derin bir çukur mu?
                    {
                        // Açı hesapla
                        var angle = CalculateAngle(start, far, end);
                        
                        // 90 dereceden küçük açılar parmak arası olabilir
                        if (angle < 90)
                        {
                            fingerCount++;
                            // Parmak arası noktayı çiz
                            Cv2.Circle(frame, far, 5, Scalar.Red, -1);
                        }
                    }
                }

                // Parmak arası sayısı + 1 = parmak sayısı
                fingerCount++;
            }
            else
            {
                fingerCount = 1; // Kusur yoksa muhtemelen tek parmak veya yumruk
            }

            // El konturunu çiz
            Cv2.DrawContours(frame, new[] { maxContour }, -1, Scalar.Green, 2);
            // Konveks gövdeyi çiz
            Cv2.Polylines(frame, new[] { hull }, true, Scalar.Blue, 2);

            // Jest tanıma
            string gesture = fingerCount switch
            {
                0 or 1 => "Yumruk / Isaret Parmagi",
                2 => "Zafer / Baris Isareti ✌️",
                3 => "Uc Parmak",
                4 => "Dort Parmak",
                5 => "YARDIM ISARETI / Acik El 🖐️",
                _ => $"{fingerCount} Parmak"
            };

            return (fingerCount, gesture);
        }

        return (0, "El analiz edilemiyor");
    }

    static double CalculateAngle(Point start, Point center, Point end)
    {
        // İki vektör arasındaki açıyı hesapla
        var v1x = start.X - center.X;
        var v1y = start.Y - center.Y;
        var v2x = end.X - center.X;
        var v2y = end.Y - center.Y;

        var dot = v1x * v2x + v1y * v2y;
        var mag1 = Math.Sqrt(v1x * v1x + v1y * v1y);
        var mag2 = Math.Sqrt(v2x * v2x + v2y * v2y);

        var cosAngle = dot / (mag1 * mag2);
        var angle = Math.Acos(Math.Clamp(cosAngle, -1.0, 1.0));

        return angle * (180.0 / Math.PI); // Radyandan dereceye çevir
    }
}
