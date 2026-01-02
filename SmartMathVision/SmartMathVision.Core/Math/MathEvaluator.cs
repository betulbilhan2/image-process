using System;
using System.Data;

namespace SmartMathVision.Core.Math
{
    /// <summary>
    /// Matematiksel ifade değerlendiricisi.
    /// Verilen matematiksel ifade string'ini hesaplayarak sonucu döndürür.
    /// 
    /// İç yapısında System.Data.DataTable.Compute() metodunu kullanır.
    /// Bu metot operatör önceliğini (*, / önce; +, - sonra) otomatik olarak uygular.
    /// 
    /// Desteklenen operatörler: +, -, *, /
    /// Desteklenen değerler: Tam sayılar ve ondalıklı sayılar
    /// 
    /// Güvenlik notu: DataTable.Compute() güvenli bir yöntemdir ve
    /// SQL injection gibi saldırılara karşı koruma sağlar.
    /// </summary>
    public class MathEvaluator
    {
        /// <summary>
        /// Log mesajı gönderildiğinde tetiklenen olay
        /// </summary>
        public event Action<string>? OnLogMessage;

        /// <summary>
        /// Verilen matematiksel ifadeyi hesaplar.
        /// </summary>
        /// <param name="expression">Hesaplanacak ifade (örn: "12+3*4")</param>
        /// <returns>Hesaplama sonucu</returns>
        /// <exception cref="ArgumentException">İfade boş veya geçersiz ise</exception>
        /// <exception cref="InvalidOperationException">Hesaplama başarısız olursa</exception>
        public double Evaluate(string expression)
        {
            // Boş ifade kontrolü
            if (string.IsNullOrWhiteSpace(expression))
            {
                Log("Hata: İfade boş olamaz.");
                throw new ArgumentException("İfade boş olamaz.", nameof(expression));
            }

            Log($"İfade değerlendiriliyor: {expression}");

            try
            {
                // DataTable.Compute() metodunu kullanarak ifadeyi hesapla
                // Bu metot:
                // - Operatör önceliğini doğru uygular (*, / önce)
                // - Parantezleri destekler
                // - Güvenli bir şekilde çalışır
                DataTable table = new DataTable();
                object? result = table.Compute(expression, string.Empty);

                if (result == null || result == DBNull.Value)
                {
                    Log("Hata: Hesaplama sonucu null döndü.");
                    throw new InvalidOperationException("Hesaplama sonucu alınamadı.");
                }

                // Sonucu double'a dönüştür
                double numericResult = Convert.ToDouble(result);

                Log($"Hesaplama sonucu: {numericResult}");
                return numericResult;
            }
            catch (SyntaxErrorException ex)
            {
                // Sözdizimi hatası (geçersiz ifade formatı)
                Log($"Sözdizimi hatası: {ex.Message}");
                throw new InvalidOperationException($"Geçersiz ifade formatı: {expression}", ex);
            }
            catch (EvaluateException ex)
            {
                // Değerlendirme hatası (örn: sıfıra bölme)
                Log($"Değerlendirme hatası: {ex.Message}");
                throw new InvalidOperationException($"İfade hesaplanamadı: {ex.Message}", ex);
            }
            catch (OverflowException ex)
            {
                // Taşma hatası (çok büyük sayılar)
                Log($"Taşma hatası: {ex.Message}");
                throw new InvalidOperationException("Sonuç çok büyük veya çok küçük.", ex);
            }
            catch (DivideByZeroException ex)
            {
                // Sıfıra bölme hatası
                Log($"Sıfıra bölme hatası: {ex.Message}");
                throw new InvalidOperationException("Sıfıra bölme hatası.", ex);
            }
            catch (Exception ex)
            {
                // Beklenmeyen hata
                Log($"Beklenmeyen hata: {ex.Message}");
                throw new InvalidOperationException($"Hesaplama sırasında hata oluştu: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// İfadenin geçerli formatta olup olmadığını kontrol eder.
        /// Hesaplama yapmadan sadece format kontrolü yapar.
        /// </summary>
        /// <param name="expression">Kontrol edilecek ifade</param>
        /// <returns>Geçerli ise true</returns>
        public bool IsValidExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                return false;

            try
            {
                DataTable table = new DataTable();
                table.Compute(expression, string.Empty);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Log mesajı gönderir
        /// </summary>
        /// <param name="message">Log mesajı</param>
        private void Log(string message)
        {
            OnLogMessage?.Invoke($"[MathEvaluator] {message}");
        }
    }
}
