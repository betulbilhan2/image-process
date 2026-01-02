using System;
using System.Drawing;

namespace SmartMathVision.Core.ML
{
    /// <summary>
    /// Sembol sınıflandırma arayüzü.
    /// Bu arayüz, farklı ML modellerinin veya sınıflandırma stratejilerinin
    /// kolayca değiştirilebilmesini sağlar.
    /// 
    /// SOLID: Dependency Inversion Principle - Üst seviye modüller (UI) bu
    /// arayüze bağımlı olacak, somut implementasyona değil.
    /// </summary>
    public interface ISymbolClassifier
    {
        /// <summary>
        /// Verilen sembol görüntüsünü analiz eder ve tahmin edilen karakteri döndürür.
        /// </summary>
        /// <param name="symbolImage">Kırpılmış sembol görüntüsü (tek karakter)</param>
        /// <returns>Tahmin edilen karakter ('0'-'9', '+', '-', '*', '/')</returns>
        char PredictSymbol(Bitmap symbolImage);
    }
}
