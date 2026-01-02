using System;
using System.Collections.Generic;
using System.Linq;
using SmartMathVision.Core.Common;

namespace SmartMathVision.Core.Math
{
    /// <summary>
    /// Matematiksel ifade oluşturucu sınıf.
    /// Tanınan sembolleri sıraya dizerek geçerli bir matematik ifadesi string'i oluşturur.
    /// 
    /// Örnek: ['1', '2', '+', '3', '*', '4'] -> "12+3*4"
    /// 
    /// NOT: Semboller soldan sağa sırayla eklenir.
    /// Çok basamaklı sayılar otomatik olarak birleştirilir.
    /// </summary>
    public class ExpressionBuilder
    {
        // Desteklenen operatörler
        private static readonly HashSet<char> OPERATORS = new HashSet<char> { '+', '-', '*', '/' };

        /// <summary>
        /// Eklenen sembollerin listesi
        /// </summary>
        public List<RecognizedSymbol> Symbols { get; private set; }

        /// <summary>
        /// Log mesajı gönderildiğinde tetiklenen olay
        /// </summary>
        public event Action<string>? OnLogMessage;

        /// <summary>
        /// ExpressionBuilder sınıfının yapıcı metodu
        /// </summary>
        public ExpressionBuilder()
        {
            Symbols = new List<RecognizedSymbol>();
        }

        /// <summary>
        /// Listeye yeni bir sembol ekler.
        /// Semboller X koordinatına göre soldan sağa sıralanmalıdır.
        /// </summary>
        /// <param name="symbol">Eklenecek tanınmış sembol</param>
        public void AddSymbol(RecognizedSymbol symbol)
        {
            if (symbol == null)
                throw new ArgumentNullException(nameof(symbol), "Sembol null olamaz.");

            Symbols.Add(symbol);
            Log($"Sembol eklendi: {symbol}");
        }

        /// <summary>
        /// Birden fazla sembolü listeye ekler.
        /// Semboller X koordinatına göre sıralanır.
        /// </summary>
        /// <param name="symbols">Eklenecek semboller</param>
        public void AddSymbols(IEnumerable<RecognizedSymbol> symbols)
        {
            if (symbols == null)
                throw new ArgumentNullException(nameof(symbols), "Sembol listesi null olamaz.");

            // Sembolleri X koordinatına göre sırala (soldan sağa)
            var sortedSymbols = symbols.OrderBy(s => s.Bounds.X).ToList();

            foreach (var symbol in sortedSymbols)
            {
                Symbols.Add(symbol);
            }

            Log($"{sortedSymbols.Count} sembol eklendi (X koordinatına göre sıralı).");
        }

        /// <summary>
        /// Eklenen sembollerden matematiksel ifade string'i oluşturur.
        /// </summary>
        /// <returns>Matematiksel ifade (örn: "12+3*4")</returns>
        public string BuildExpression()
        {
            if (Symbols.Count == 0)
            {
                Log("Sembol listesi boş, ifade oluşturulamadı.");
                return string.Empty;
            }

            // Sembolleri X koordinatına göre sırala
            var sortedSymbols = Symbols.OrderBy(s => s.Bounds.X).ToList();

            // Karakterleri birleştir
            string expression = string.Concat(sortedSymbols.Select(s => s.Symbol));

            Log($"İfade oluşturuldu: {expression}");
            return expression;
        }

        /// <summary>
        /// Sembol listesini temizler
        /// </summary>
        public void Clear()
        {
            Symbols.Clear();
            Log("Sembol listesi temizlendi.");
        }

        /// <summary>
        /// Verilen karakterin operatör olup olmadığını kontrol eder
        /// </summary>
        /// <param name="c">Kontrol edilecek karakter</param>
        /// <returns>Operatör ise true</returns>
        public static bool IsOperator(char c)
        {
            return OPERATORS.Contains(c);
        }

        /// <summary>
        /// Verilen karakterin rakam olup olmadığını kontrol eder
        /// </summary>
        /// <param name="c">Kontrol edilecek karakter</param>
        /// <returns>Rakam ise true</returns>
        public static bool IsDigit(char c)
        {
            return c >= '0' && c <= '9';
        }

        /// <summary>
        /// Log mesajı gönderir
        /// </summary>
        /// <param name="message">Log mesajı</param>
        private void Log(string message)
        {
            OnLogMessage?.Invoke($"[ExpressionBuilder] {message}");
        }
    }
}
