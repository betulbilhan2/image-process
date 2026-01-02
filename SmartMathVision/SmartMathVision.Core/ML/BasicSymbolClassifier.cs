using System;
using System.Drawing;

namespace SmartMathVision.Core.ML
{
    /// <summary>
    /// Basit sembol sınıflandırıcı.
    /// Görüntü özelliklerine dayalı karakter tahmini yapar.
    /// </summary>
    public class BasicSymbolClassifier : ISymbolClassifier
    {
        // Desteklenen semboller
        private static readonly char[] DIGITS = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        private static readonly char[] OPERATORS = { '+', '-', '*', '/' };

        /// <summary>
        /// Log mesajı gönderildiğinde tetiklenen olay
        /// </summary>
        public event Action<string>? OnLogMessage;

        /// <summary>
        /// Verilen sembol görüntüsünü analiz ederek karakter tahmini yapar.
        /// Görüntünün en-boy oranı, piksel yoğunluğu ve merkez analizi kullanılır.
        /// </summary>
        /// <param name="symbolImage">Kırpılmış sembol görüntüsü</param>
        /// <returns>Tahmin edilen karakter</returns>
        public char PredictSymbol(Bitmap symbolImage)
        {
            if (symbolImage == null)
                throw new ArgumentNullException(nameof(symbolImage), "Sembol görüntüsü null olamaz.");

            // Görüntü özelliklerini hesapla
            double aspectRatio = (double)symbolImage.Width / symbolImage.Height;
            double blackPixelRatio = CalculateBlackPixelRatio(symbolImage);
            int centerBlackCount = CountCenterBlackPixels(symbolImage);

            Log($"  Analiz: En-Boy Oranı={aspectRatio:F2}, Siyah Piksel Oranı={blackPixelRatio:P0}, Merkez Siyah={centerBlackCount}");

            // Kurallara dayalı tahmin
            char predictedSymbol = ApplyClassificationRules(aspectRatio, blackPixelRatio, centerBlackCount);

            Log($"  Tahmin: '{predictedSymbol}'");
            return predictedSymbol;
        }

        /// <summary>
        /// Görüntüdeki siyah piksel oranını hesaplar.
        /// </summary>
        /// <param name="image">Analiz edilecek görüntü</param>
        /// <returns>Siyah piksel oranı (0.0 - 1.0 arası)</returns>
        private double CalculateBlackPixelRatio(Bitmap image)
        {
            int blackCount = 0;
            int totalPixels = image.Width * image.Height;

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Color pixel = image.GetPixel(x, y);
                    // Pikselin karanlık olup olmadığını kontrol et
                    int brightness = (pixel.R + pixel.G + pixel.B) / 3;
                    if (brightness < 128)
                    {
                        blackCount++;
                    }
                }
            }

            return (double)blackCount / totalPixels;
        }

        /// <summary>
        /// Görüntünün merkez bölgesindeki siyah piksel sayısını hesaplar.
        /// Bu, bazı sembollerin (örn. '0', '8') merkez yapısını analiz etmeye yarar.
        /// </summary>
        /// <param name="image">Analiz edilecek görüntü</param>
        /// <returns>Merkez bölgedeki siyah piksel sayısı</returns>
        private int CountCenterBlackPixels(Bitmap image)
        {
            int blackCount = 0;

            // Merkez bölgeyi tanımla (görüntünün %40-60'ı)
            int startX = (int)(image.Width * 0.4);
            int endX = (int)(image.Width * 0.6);
            int startY = (int)(image.Height * 0.4);
            int endY = (int)(image.Height * 0.6);

            for (int y = startY; y < endY; y++)
            {
                for (int x = startX; x < endX; x++)
                {
                    Color pixel = image.GetPixel(x, y);
                    int brightness = (pixel.R + pixel.G + pixel.B) / 3;
                    if (brightness < 128)
                    {
                        blackCount++;
                    }
                }
            }

            return blackCount;
        }

        /// <summary>
        /// Hesaplanan özelliklere göre sınıflandırma kuralları uygular.
        /// Görüntü özelliklerine dayalı basit bir kural tabanlı sistem kullanır.
        /// </summary>
        private char ApplyClassificationRules(double aspectRatio, double blackPixelRatio, int centerBlackCount)
        {
            // Çok geniş semboller genellikle operatörlerdir (-, =, vb.)
            if (aspectRatio > 2.0)
            {
                return '-'; // Yatay çizgi benzeri
            }

            // En-boy oranı 1'e yakın ve merkezi boş ise '0' veya '+' olabilir
            if (aspectRatio >= 0.8 && aspectRatio <= 1.2)
            {
                if (centerBlackCount > 5)
                {
                    return '+'; // Merkezi dolu, artı işareti
                }
                else
                {
                    return '0'; // Merkezi boş, sıfır
                }
            }

            // Siyah piksel oranına göre rakam tahmini
            if (blackPixelRatio < 0.15)
            {
                return '1'; // Az siyah, ince sembol
            }
            else if (blackPixelRatio < 0.25)
            {
                return '7';
            }
            else if (blackPixelRatio < 0.35)
            {
                return '4';
            }
            else if (blackPixelRatio < 0.45)
            {
                return '2';
            }
            else if (blackPixelRatio < 0.55)
            {
                return '3';
            }
            else
            {
                return '8'; // Çok yoğun sembol
            }
        }

        /// <summary>
        /// Log mesajı gönderir
        /// </summary>
        /// <param name="message">Log mesajı</param>
        private void Log(string message)
        {
            OnLogMessage?.Invoke($"[SymbolClassifier] {message}");
        }
    }
}
