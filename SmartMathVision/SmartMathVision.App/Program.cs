using System;
using System.Windows.Forms;

namespace SmartMathVision.App
{
    /// <summary>
    /// Uygulamanın giriş noktası.
    /// Program sınıfı, Windows Forms uygulamasını başlatır.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın başlangıç noktası.
        /// Bu metot CLR (Common Language Runtime) tarafından ilk olarak çağrılır.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Windows Forms için gerekli başlatma ayarları

            // Görsel stilleri etkinleştir (modern görünüm için)
            Application.EnableVisualStyles();

            // GDI+ yerine GDI kullan (bazı kontroller için uyumluluk)
            Application.SetCompatibleTextRenderingDefault(false);

            // .NET 6+ için yüksek DPI desteği
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            // Ana formu oluştur ve çalıştır
            Application.Run(new MainForm());
        }
    }
}
