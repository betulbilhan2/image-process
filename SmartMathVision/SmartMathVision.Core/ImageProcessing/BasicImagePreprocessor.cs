using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace SmartMathVision.Core.ImageProcessing
{
    /// <summary>
    /// Temel görüntü ön işleme sınıfı.
    /// System.Drawing kütüphanesi kullanılarak gri tonlama, eşikleme ve
    /// sembol bölgesi tespiti işlemlerini gerçekleştirir.
    /// 
    /// NOT: Bu sınıf eğitim amaçlı basit algoritmalar kullanmaktadır.
    /// Gerçek dünya uygulamalarında OpenCV veya Emgu.CV tercih edilebilir.
    /// </summary>
    public class BasicImagePreprocessor : IImagePreprocessor
    {
        // Minimum sembol boyutu - gürültüyü filtrelemek için kullanılır
        private const int MIN_SYMBOL_WIDTH = 5;
        private const int MIN_SYMBOL_HEIGHT = 5;

        /// <summary>
        /// Log mesajı gönderildiğinde tetiklenen olay
        /// </summary>
        public event Action<string>? OnLogMessage;

        /// <summary>
        /// Renkli bir görüntüyü gri tonlamalı görüntüye dönüştürür.
        /// Her piksel için: Gray = 0.299*R + 0.587*G + 0.114*B formülü uygulanır.
        /// Bu ağırlıklar insan gözünün renk hassasiyetini yansıtır.
        /// </summary>
        /// <param name="input">Orijinal renkli görüntü</param>
        /// <returns>Gri tonlamalı görüntü</returns>
        public Bitmap ToGray(Bitmap input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input), "Giriş görüntüsü null olamaz.");

            Log("Gri tonlamaya dönüştürme başlatıldı...");

            // Yeni bir bitmap oluştur (aynı boyutta)
            Bitmap grayImage = new Bitmap(input.Width, input.Height);

            // Her piksel için gri tonlama hesapla
            for (int y = 0; y < input.Height; y++)
            {
                for (int x = 0; x < input.Width; x++)
                {
                    // Orijinal piksel rengini al
                    Color originalColor = input.GetPixel(x, y);

                    // Gri değeri hesapla (ağırlıklı ortalama formülü)
                    // İnsan gözü yeşile daha hassas olduğu için farklı ağırlıklar kullanılır
                    int grayValue = (int)(0.299 * originalColor.R +
                                          0.587 * originalColor.G +
                                          0.114 * originalColor.B);

                    // Değerin 0-255 aralığında kalmasını sağla
                    grayValue = System.Math.Clamp(grayValue, 0, 255);

                    // Gri renk oluştur (R=G=B=grayValue)
                    Color grayColor = Color.FromArgb(grayValue, grayValue, grayValue);

                    // Pikseli ayarla
                    grayImage.SetPixel(x, y, grayColor);
                }
            }

            Log($"Gri tonlama tamamlandı. Boyut: {grayImage.Width}x{grayImage.Height}");
            return grayImage;
        }

        /// <summary>
        /// Görüntüye global eşik (threshold) uygular.
        /// Piksel değeri eşik değerinden büyükse beyaz (255), değilse siyah (0) olur.
        /// Bu işlem görüntüyü ikili (binary) formata dönüştürür.
        /// 
        /// Varsayım: Beyaz zemin, siyah semboller
        /// </summary>
        /// <param name="input">Gri tonlamalı görüntü</param>
        /// <param name="threshold">Eşik değeri (0-255 arası)</param>
        /// <returns>İkili (binary) görüntü</returns>
        public Bitmap ApplyThreshold(Bitmap input, byte threshold = 128)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input), "Giriş görüntüsü null olamaz.");

            Log($"Eşik uygulaması başlatıldı (threshold = {threshold})...");

            Bitmap binaryImage = new Bitmap(input.Width, input.Height);

            for (int y = 0; y < input.Height; y++)
            {
                for (int x = 0; x < input.Width; x++)
                {
                    // Piksel rengini al
                    Color pixelColor = input.GetPixel(x, y);

                    // Gri değeri al (R, G, B aynı olmalı ama yine de ortalama alalım)
                    int grayValue = (pixelColor.R + pixelColor.G + pixelColor.B) / 3;

                    // Eşik karşılaştırması: büyükse beyaz, değilse siyah
                    Color newColor = grayValue > threshold ? Color.White : Color.Black;

                    binaryImage.SetPixel(x, y, newColor);
                }
            }

            Log($"Eşik uygulaması tamamlandı. Threshold değeri: {threshold}");
            return binaryImage;
        }

        /// <summary>
        /// İkili görüntüde sembol bölgelerini bulur.
        /// Basit bir satır/sütun tarama algoritması kullanılır:
        /// 1. Yatayda siyah pikselleri ara
        /// 2. Dikey projeksiyon ile sütun sınırlarını bul
        /// 3. Her bölge için bounding box hesapla
        /// 
        /// Bu algoritma "beyaz zemin, siyah semboller" varsayımına dayanır.
        /// </summary>
        /// <param name="input">İkili (threshold uygulanmış) görüntü</param>
        /// <returns>Sembol bölgelerinin dikdörtgen listesi (soldan sağa sıralı)</returns>
        public List<Rectangle> FindSymbolRegions(Bitmap input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input), "Giriş görüntüsü null olamaz.");

            Log("Sembol bölgeleri aranıyor...");

            List<Rectangle> regions = new List<Rectangle>();

            // Her sütun için dikey projeksiyon hesapla
            // (sütundaki siyah piksel sayısı)
            int[] verticalProjection = new int[input.Width];

            for (int x = 0; x < input.Width; x++)
            {
                int blackPixelCount = 0;
                for (int y = 0; y < input.Height; y++)
                {
                    Color pixel = input.GetPixel(x, y);
                    // Siyah piksel kontrolü (R=G=B=0)
                    if (pixel.R == 0 && pixel.G == 0 && pixel.B == 0)
                    {
                        blackPixelCount++;
                    }
                }
                verticalProjection[x] = blackPixelCount;
            }

            // Sütun projeksiyon analizi ile sembol sınırlarını bul
            bool inSymbol = false;
            int symbolStart = 0;

            for (int x = 0; x < input.Width; x++)
            {
                if (!inSymbol && verticalProjection[x] > 0)
                {
                    // Yeni bir sembol başlangıcı bulundu
                    inSymbol = true;
                    symbolStart = x;
                }
                else if (inSymbol && (verticalProjection[x] == 0 || x == input.Width - 1))
                {
                    // Sembol sonu bulundu
                    inSymbol = false;
                    int symbolEnd = (verticalProjection[x] > 0) ? x : x - 1;

                    // Bu sütun aralığındaki dikey sınırları bul
                    int minY = input.Height;
                    int maxY = 0;

                    for (int col = symbolStart; col <= symbolEnd; col++)
                    {
                        for (int row = 0; row < input.Height; row++)
                        {
                            Color pixel = input.GetPixel(col, row);
                            if (pixel.R == 0 && pixel.G == 0 && pixel.B == 0)
                            {
                                if (row < minY) minY = row;
                                if (row > maxY) maxY = row;
                            }
                        }
                    }

                    // Minimum boyut kontrolü (gürültü filtresi)
                    int width = symbolEnd - symbolStart + 1;
                    int height = maxY - minY + 1;

                    if (width >= MIN_SYMBOL_WIDTH && height >= MIN_SYMBOL_HEIGHT)
                    {
                        Rectangle region = new Rectangle(symbolStart, minY, width, height);
                        regions.Add(region);
                        Log($"  Sembol bölgesi bulundu: x={symbolStart}, y={minY}, w={width}, h={height}");
                    }
                }
            }

            Log($"Toplam {regions.Count} sembol bölgesi bulundu.");
            return regions;
        }

        /// <summary>
        /// Log mesajı gönderir
        /// </summary>
        /// <param name="message">Log mesajı</param>
        private void Log(string message)
        {
            OnLogMessage?.Invoke($"[ImagePreprocessor] {message}");
        }
    }
}
