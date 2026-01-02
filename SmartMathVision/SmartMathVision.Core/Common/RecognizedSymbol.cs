using System;
using System.Drawing;

namespace SmartMathVision.Core.Common
{
    /// <summary>
    /// Tanınan bir sembolü temsil eden sınıf.
    /// Her sembol için karakter, konum ve güven skoru bilgilerini tutar.
    /// </summary>
    public class RecognizedSymbol
    {
        /// <summary>
        /// Tanınan karakter (örneğin: '1', '+', '*' vb.)
        /// </summary>
        public char Symbol { get; set; }

        /// <summary>
        /// Sembolün orijinal görüntüdeki konumu (dikdörtgen sınırları)
        /// </summary>
        public Rectangle Bounds { get; set; }

        /// <summary>
        /// ML modelinin bu tahmine olan güven skoru (0.0 - 1.0 arası)
        /// Dummy classifier için genellikle 1.0f kullanılır
        /// </summary>
        public float Confidence { get; set; }

        /// <summary>
        /// RecognizedSymbol sınıfının yapıcı metodu
        /// </summary>
        /// <param name="symbol">Tanınan karakter</param>
        /// <param name="bounds">Sembolün konum sınırları</param>
        /// <param name="confidence">Güven skoru (varsayılan: 1.0)</param>
        public RecognizedSymbol(char symbol, Rectangle bounds, float confidence = 1.0f)
        {
            Symbol = symbol;
            Bounds = bounds;
            Confidence = confidence;
        }

        /// <summary>
        /// Varsayılan yapıcı metot
        /// </summary>
        public RecognizedSymbol()
        {
            Symbol = ' ';
            Bounds = Rectangle.Empty;
            Confidence = 0.0f;
        }

        /// <summary>
        /// Sembol bilgilerini okunabilir formatta döndürür
        /// </summary>
        public override string ToString()
        {
            return $"'{Symbol}' (x={Bounds.X}, y={Bounds.Y}, w={Bounds.Width}, h={Bounds.Height}) [Güven: {Confidence:P0}]";
        }
    }
}
