using System;
using System.Collections.Generic;
using System.Drawing;

namespace SmartMathVision.Core.ImageProcessing
{
    /// <summary>
    /// Görüntü ön işleme arayüzü.
    /// Bu arayüz, farklı görüntü işleme stratejilerinin uygulanmasını sağlar.
    /// SOLID prensiplerinden Interface Segregation ve Dependency Inversion'a uygundur.
    /// </summary>
    public interface IImagePreprocessor
    {
        /// <summary>
        /// Renkli bir görüntüyü gri tonlamalı görüntüye dönüştürür.
        /// Gri tonlama, karakter tanıma için gereksiz renk bilgisini ortadan kaldırır.
        /// </summary>
        /// <param name="input">Orijinal renkli görüntü</param>
        /// <returns>Gri tonlamalı görüntü</returns>
        Bitmap ToGray(Bitmap input);

        /// <summary>
        /// Görüntüye eşik (threshold) uygulamasıyla ikili (binary) görüntü oluşturur.
        /// Piksel değeri eşik değerinden büyükse beyaz (255), değilse siyah (0) olur.
        /// </summary>
        /// <param name="input">Gri tonlamalı görüntü</param>
        /// <param name="threshold">Eşik değeri (0-255 arası, varsayılan: 128)</param>
        /// <returns>İkili (siyah-beyaz) görüntü</returns>
        Bitmap ApplyThreshold(Bitmap input, byte threshold = 128);

        /// <summary>
        /// İkili görüntüde birbirinden ayrık sembol bölgelerini bulur.
        /// Connected component veya basit tarama algoritması kullanarak
        /// her bir sembolün dikdörtgen sınırlarını tespit eder.
        /// </summary>
        /// <param name="input">İkili (threshold uygulanmış) görüntü</param>
        /// <returns>Bulunan sembol bölgelerinin dikdörtgen listesi</returns>
        List<Rectangle> FindSymbolRegions(Bitmap input);
    }
}
