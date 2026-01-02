using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SmartMathVision.Core.Common;
using SmartMathVision.Core.ImageProcessing;
using SmartMathVision.Core.Math;
using SmartMathVision.Core.ML;

namespace SmartMathVision.App
{
    /// <summary>
    /// Ana uygulama formu.
    /// Bu form, SmartMathVision uygulamasının tüm kullanıcı arayüzünü içerir.
    /// 
    /// OOP Prensibi: Bu form sadece UI mantığını yönetir.
    /// Tüm iş mantığı (image processing, ML, math) Core katmanındaki sınıflara delege edilir.
    /// Bu, Separation of Concerns (Endişelerin Ayrılması) prensibine uygundur.
    /// </summary>
    public partial class MainForm : Form
    {
        #region Fields (Alanlar)

        // Bağımlılıklar - Arayüzler üzerinden çalışıyoruz (Dependency Inversion)
        private readonly IImagePreprocessor _imagePreprocessor;
        private readonly ISymbolClassifier _symbolClassifier;
        private readonly ExpressionBuilder _expressionBuilder;
        private readonly MathEvaluator _mathEvaluator;

        // Görüntü durumu
        private Bitmap? _originalImage;      // Orijinal yüklenen görüntü
        private Bitmap? _processedImage;     // Ön işlem uygulanmış görüntü
        private List<Rectangle>? _symbolRegions;  // Bulunan sembol bölgeleri

        #endregion

        #region UI Controls (Arayüz Kontrolleri)

        // Sol panel kontrolleri
        private PictureBox pbImage = null!;
        private Button btnLoadImage = null!;
        private Button btnPreprocess = null!;
        private Button btnDetectSymbols = null!;
        private Button btnSolve = null!;
        private Button btnClear = null!;

        // Sağ panel kontrolleri
        private ListBox lstSymbols = null!;
        private TextBox txtExpression = null!;
        private TextBox txtResult = null!;
        private TextBox txtLog = null!;

        // Dosya diyaloğu
        private OpenFileDialog openFileDialog = null!;

        #endregion

        #region Constructor (Yapıcı Metot)

        /// <summary>
        /// MainForm yapıcı metodu.
        /// Burada bağımlılıklar oluşturulur ve UI başlatılır.
        /// </summary>
        public MainForm()
        {
            // Bağımlılıkları oluştur (Dependency Injection - manuel)
            _imagePreprocessor = new BasicImagePreprocessor();
            _symbolClassifier = new BasicSymbolClassifier();
            _expressionBuilder = new ExpressionBuilder();
            _mathEvaluator = new MathEvaluator();

            // Log olaylarını bağla
            ((BasicImagePreprocessor)_imagePreprocessor).OnLogMessage += AppendLog;
            ((BasicSymbolClassifier)_symbolClassifier).OnLogMessage += AppendLog;
            _expressionBuilder.OnLogMessage += AppendLog;
            _mathEvaluator.OnLogMessage += AppendLog;

            // UI bileşenlerini oluştur
            InitializeComponent();
        }

        #endregion

        #region InitializeComponent (UI Oluşturma)

        /// <summary>
        /// Form üzerindeki tüm kontrolleri oluşturur ve yapılandırır.
        /// Bu metot normalde Designer tarafından otomatik oluşturulur,
        /// ancak eğitim amaçlı elle yazılmıştır.
        /// </summary>
        private void InitializeComponent()
        {
            // Form ayarları
            this.Text = "SmartMathVision - Görsel Matematik Çözücü";
            this.Size = new Size(1000, 700);
            this.MinimumSize = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9F);

            // OpenFileDialog oluştur
            openFileDialog = new OpenFileDialog
            {
                Title = "Resim Dosyası Seç",
                Filter = "Resim Dosyaları|*.png;*.jpg;*.jpeg;*.bmp|Tüm Dosyalar|*.*",
                FilterIndex = 1
            };

            // === SOL PANEL ===
            Panel leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 550,
                Padding = new Padding(10)
            };

            // Resim gösterme alanı
            Label lblImage = new Label
            {
                Text = "Görüntü:",
                Location = new Point(10, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            pbImage = new PictureBox
            {
                Location = new Point(10, 30),
                Size = new Size(520, 400),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };

            // Butonlar paneli
            FlowLayoutPanel buttonPanel = new FlowLayoutPanel
            {
                Location = new Point(10, 440),
                Size = new Size(520, 50),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            btnLoadImage = new Button
            {
                Text = "📂 Resim Yükle",
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLoadImage.Click += BtnLoadImage_Click;

            btnPreprocess = new Button
            {
                Text = "🔧 Ön İşleme",
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnPreprocess.Click += BtnPreprocess_Click;

            btnDetectSymbols = new Button
            {
                Text = "🔍 Sembolleri Bul",
                Size = new Size(110, 35),
                BackColor = Color.FromArgb(156, 39, 176),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnDetectSymbols.Click += BtnDetectSymbols_Click;

            btnSolve = new Button
            {
                Text = "✓ Çözdür",
                Size = new Size(80, 35),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnSolve.Click += BtnSolve_Click;

            btnClear = new Button
            {
                Text = "🗑 Temizle",
                Size = new Size(80, 35),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClear.Click += BtnClear_Click;

            buttonPanel.Controls.AddRange(new Control[] {
                btnLoadImage, btnPreprocess, btnDetectSymbols, btnSolve, btnClear
            });

            leftPanel.Controls.AddRange(new Control[] { lblImage, pbImage, buttonPanel });

            // === SAĞ PANEL ===
            Panel rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            // Semboller listesi
            Label lblSymbols = new Label
            {
                Text = "Tanınan Semboller:",
                Location = new Point(10, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            lstSymbols = new ListBox
            {
                Location = new Point(10, 30),
                Size = new Size(380, 150),
                Font = new Font("Consolas", 9F)
            };

            // İfade alanı
            Label lblExpression = new Label
            {
                Text = "Tanınan İfade:",
                Location = new Point(10, 190),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            txtExpression = new TextBox
            {
                Location = new Point(10, 210),
                Size = new Size(380, 30),
                ReadOnly = true,
                Font = new Font("Consolas", 12F),
                BackColor = Color.FromArgb(240, 240, 240)
            };

            // Sonuç alanı
            Label lblResult = new Label
            {
                Text = "Hesaplama Sonucu:",
                Location = new Point(10, 250),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            txtResult = new TextBox
            {
                Location = new Point(10, 270),
                Size = new Size(380, 35),
                ReadOnly = true,
                Font = new Font("Consolas", 14F, FontStyle.Bold),
                BackColor = Color.FromArgb(232, 245, 233),
                ForeColor = Color.FromArgb(27, 94, 32)
            };

            // Log alanı
            Label lblLog = new Label
            {
                Text = "İşlem Günlüğü:",
                Location = new Point(10, 320),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            txtLog = new TextBox
            {
                Location = new Point(10, 340),
                Size = new Size(380, 200),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 8F),
                BackColor = Color.FromArgb(250, 250, 250)
            };

            rightPanel.Controls.AddRange(new Control[] {
                lblSymbols, lstSymbols,
                lblExpression, txtExpression,
                lblResult, txtResult,
                lblLog, txtLog
            });

            // Ana forma panelleri ekle
            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);

            // Başlangıç log mesajı
            AppendLog("SmartMathVision başlatıldı. Bir resim yükleyerek başlayabilirsiniz.");
        }

        #endregion

        #region Event Handlers (Olay İşleyicileri)

        /// <summary>
        /// "Resim Yükle" butonuna tıklandığında çalışır.
        /// Kullanıcıdan bir resim dosyası seçmesini ister ve yükler.
        /// </summary>
        private void BtnLoadImage_Click(object? sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Önceki resmi temizle
                    _originalImage?.Dispose();

                    // Yeni resmi yükle
                    _originalImage = new Bitmap(openFileDialog.FileName);
                    pbImage.Image = _originalImage;

                    // Durumu güncelle
                    _processedImage = null;
                    _symbolRegions = null;

                    // Butonları etkinleştir
                    btnPreprocess.Enabled = true;
                    btnDetectSymbols.Enabled = false;
                    btnSolve.Enabled = false;

                    // Log
                    AppendLog($"Resim yüklendi: {Path.GetFileName(openFileDialog.FileName)}");
                    AppendLog($"Boyut: {_originalImage.Width}x{_originalImage.Height} piksel");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Resim yüklenirken hata oluştu:\n{ex.Message}",
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    AppendLog($"Hata: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// "Ön İşleme" butonuna tıklandığında çalışır.
        /// Resmi gri tonlamaya çevirir ve threshold uygular.
        /// </summary>
        private void BtnPreprocess_Click(object? sender, EventArgs e)
        {
            if (_originalImage == null)
            {
                MessageBox.Show("Önce bir resim yükleyin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppendLog("--- ÖN İŞLEME BAŞLADI ---");

                // Adım 1: Gri tonlamaya çevir
                Bitmap grayImage = _imagePreprocessor.ToGray(_originalImage);

                // Adım 2: Threshold uygula
                _processedImage = _imagePreprocessor.ApplyThreshold(grayImage, 128);

                // Gri görüntüyü temizle
                grayImage.Dispose();

                // İşlenmiş görüntüyü göster
                pbImage.Image = _processedImage;

                // Butonları güncelle
                btnDetectSymbols.Enabled = true;

                AppendLog("--- ÖN İŞLEME TAMAMLANDI ---");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ön işleme sırasında hata:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppendLog($"Hata: {ex.Message}");
            }
        }

        /// <summary>
        /// "Sembolleri Bul" butonuna tıklandığında çalışır.
        /// İşlenmiş görüntüden sembol bölgelerini tespit eder ve sınıflandırır.
        /// </summary>
        private void BtnDetectSymbols_Click(object? sender, EventArgs e)
        {
            if (_processedImage == null)
            {
                MessageBox.Show("Önce ön işleme yapın!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppendLog("--- SEMBOL TESPİTİ BAŞLADI ---");

                // Expression builder'ı temizle
                _expressionBuilder.Clear();
                lstSymbols.Items.Clear();

                // Sembol bölgelerini bul
                _symbolRegions = _imagePreprocessor.FindSymbolRegions(_processedImage);

                if (_symbolRegions.Count == 0)
                {
                    AppendLog("Hiç sembol bulunamadı!");
                    MessageBox.Show("Görüntüde sembol bulunamadı.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Bounding box'ları çizmek için orijinal resmin kopyasını al
                Bitmap annotatedImage = new Bitmap(_processedImage);
                using (Graphics g = Graphics.FromImage(annotatedImage))
                {
                    Pen redPen = new Pen(Color.Red, 2);

                    int index = 0;
                    foreach (Rectangle region in _symbolRegions)
                    {
                        // Bölgeyi kırp
                        Bitmap symbolBitmap = _processedImage.Clone(region, _processedImage.PixelFormat);

                        // ML ile sınıflandır
                        AppendLog($"Sembol {index} analiz ediliyor...");
                        char predictedSymbol = _symbolClassifier.PredictSymbol(symbolBitmap);

                        // RecognizedSymbol oluştur ve ekle
                        RecognizedSymbol recognized = new RecognizedSymbol(
                            predictedSymbol, region, 1.0f);
                        _expressionBuilder.AddSymbol(recognized);

                        // Listeye ekle
                        lstSymbols.Items.Add($"{index}: '{predictedSymbol}' (x={region.X}, y={region.Y})");

                        // Bounding box çiz
                        g.DrawRectangle(redPen, region);

                        // Temizlik
                        symbolBitmap.Dispose();
                        index++;
                    }

                    redPen.Dispose();
                }

                // Annotated görüntüyü göster
                pbImage.Image?.Dispose();
                pbImage.Image = annotatedImage;

                // İfadeyi oluştur
                string expression = _expressionBuilder.BuildExpression();
                txtExpression.Text = expression;

                // Butonları güncelle
                btnSolve.Enabled = !string.IsNullOrEmpty(expression);

                AppendLog("--- SEMBOL TESPİTİ TAMAMLANDI ---");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sembol tespiti sırasında hata:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppendLog($"Hata: {ex.Message}");
            }
        }

        /// <summary>
        /// "Çözdür" butonuna tıklandığında çalışır.
        /// Tanınan matematiksel ifadeyi hesaplar.
        /// </summary>
        private void BtnSolve_Click(object? sender, EventArgs e)
        {
            string expression = txtExpression.Text.Trim();

            if (string.IsNullOrEmpty(expression))
            {
                MessageBox.Show("Hesaplanacak ifade yok!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppendLog("--- HESAPLAMA BAŞLADI ---");

                // İfadeyi değerlendir
                double result = _mathEvaluator.Evaluate(expression);

                // Sonucu göster
                txtResult.Text = result.ToString();

                AppendLog("--- HESAPLAMA TAMAMLANDI ---");
                AppendLog($"Sonuç: {expression} = {result}");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show($"Hesaplama hatası:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtResult.Text = "HATA";
                AppendLog($"Hesaplama hatası: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Beklenmeyen hata:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtResult.Text = "HATA";
                AppendLog($"Hata: {ex.Message}");
            }
        }

        /// <summary>
        /// "Temizle" butonuna tıklandığında çalışır.
        /// Tüm alanları ve durumu sıfırlar.
        /// </summary>
        private void BtnClear_Click(object? sender, EventArgs e)
        {
            // Görüntüleri temizle
            _originalImage?.Dispose();
            _processedImage?.Dispose();
            _originalImage = null;
            _processedImage = null;
            _symbolRegions = null;

            // PictureBox temizle
            pbImage.Image = null;

            // Diğer kontrolleri temizle
            lstSymbols.Items.Clear();
            txtExpression.Clear();
            txtResult.Clear();
            txtLog.Clear();

            // Expression builder'ı temizle
            _expressionBuilder.Clear();

            // Butonları sıfırla
            btnPreprocess.Enabled = false;
            btnDetectSymbols.Enabled = false;
            btnSolve.Enabled = false;

            AppendLog("Tüm alanlar temizlendi. Yeni bir resim yükleyebilirsiniz.");
        }

        #endregion

        #region Helper Methods (Yardımcı Metotlar)

        /// <summary>
        /// Log alanına yeni bir mesaj ekler.
        /// Thread-safe çalışır (UI thread dışından da çağrılabilir).
        /// </summary>
        /// <param name="message">Eklenecek log mesajı</param>
        private void AppendLog(string message)
        {
            if (txtLog.InvokeRequired)
            {
                // UI thread'e geç
                txtLog.Invoke(new Action(() => AppendLog(message)));
                return;
            }

            // Zaman damgası ekle
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            txtLog.AppendText($"[{timestamp}] {message}{Environment.NewLine}");

            // Son satıra kaydır
            txtLog.ScrollToCaret();
        }

        #endregion

        #region Form Lifecycle (Form Yaşam Döngüsü)

        /// <summary>
        /// Form kapanırken kaynakları temizle
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _originalImage?.Dispose();
            _processedImage?.Dispose();
            base.OnFormClosing(e);
        }

        #endregion
    }
}
