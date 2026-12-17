using ChatbotApp.Models;
using ChatbotApp.Services;

namespace ChatbotApp
{
    public partial class Form1 : Form
    {
        private readonly AyarYonetici _ayarYonetici = new AyarYonetici();
        private readonly SohbetKaydedici _sohbetKaydedici = new SohbetKaydedici();
        private readonly ChatAyarlari _ayarlar;
        private readonly ChatServisi _chatServisi;
        private bool _istekDevamEdiyor;

        public Form1()
        {
            InitializeComponent();
            _ayarlar = _ayarYonetici.Yukle();
            _chatServisi = new ChatServisi(_ayarlar);
            OlaylariBagla();
            BaslangicDurumunuAyarla();
        }

        private void OlaylariBagla()
        {
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
            btnGonder.Click += BtnGonder_Click;
            txtMesaj.KeyDown += TxtMesaj_KeyDown;
            btnModelleriYenile.Click += BtnModelleriYenile_Click;
            btnTalimatUygula.Click += BtnTalimatUygula_Click;
            btnTemizle.Click += BtnTemizle_Click;
            btnKaydet.Click += BtnKaydet_Click;
            btnYukle.Click += BtnYukle_Click;
            cmbModel.TextChanged += CmbModel_TextChanged;
        }

        private async void Form1_Load(object? sender, EventArgs e)
        {
            await ModelleriYukleAsync(sessiz: true);
        }

        private void BaslangicDurumunuAyarla()
        {
            cmbModel.Items.Clear();
            cmbModel.Items.Add(_ayarlar.ModelAdi);
            cmbModel.Text = _ayarlar.ModelAdi;
            txtSistemTalimati.Text = _ayarlar.SistemTalimati;

            BilgiSatiriEkle($"Sohbet hazır. Sunucu: {_chatServisi.SunucuAdresi} | Model: {_chatServisi.ModelAdi}");
            BilgiCubugunuGuncelle("Hazır");
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _chatServisi.Dispose();
        }

        private async void BtnGonder_Click(object? sender, EventArgs e)
        {
            await MesajGonderAkisiAsync();
        }

        private async void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await MesajGonderAkisiAsync();
            }
        }

        private async Task MesajGonderAkisiAsync()
        {
            if (_istekDevamEdiyor)
            {
                return;
            }

            string kullaniciMetni = txtMesaj.Text.Trim();
            if (string.IsNullOrWhiteSpace(kullaniciMetni))
            {
                BilgiCubugunuGuncelle("Boş mesaj gönderilemez.");
                txtMesaj.Focus();
                return;
            }

            if (kullaniciMetni.Equals("/temizle", StringComparison.OrdinalIgnoreCase))
            {
                txtMesaj.Clear();
                SohbetGecmisiniTemizle();
                return;
            }

            string seciliModel = cmbModel.Text.Trim();
            if (string.IsNullOrWhiteSpace(seciliModel))
            {
                MessageBox.Show(
                    "Lütfen geçerli bir model adı girin veya seçin.",
                    "Model Eksik",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbModel.Focus();
                return;
            }

            _chatServisi.ModelAdi = seciliModel;
            _chatServisi.SistemTalimati = txtSistemTalimati.Text.Trim();

            _istekDevamEdiyor = true;
            KontrolleriGuncelle();
            Cursor = Cursors.WaitCursor;
            BilgiCubugunuGuncelle("Bot yazıyor...");

            try
            {
                Mesaj botYaniti = await _chatServisi.MesajGonderAsync(kullaniciMetni);

                txtMesaj.Clear();
                MesajEkranaYaz(new Mesaj("user", kullaniciMetni));
                MesajEkranaYaz(botYaniti);

                BilgiCubugunuGuncelle("Yanıt alındı.");
            }
            catch (Exception ex)
            {
                HataSatiriEkle($"Hata: {ex.Message}");
                BilgiCubugunuGuncelle($"Hata: {ex.Message}");
                MessageBox.Show(
                    ex.Message,
                    "Sohbet Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _istekDevamEdiyor = false;
                Cursor = Cursors.Default;
                KontrolleriGuncelle();
                txtMesaj.Focus();
            }
        }

        private void MesajEkranaYaz(Mesaj mesaj)
        {
            bool kullaniciMi = mesaj.Rol == "user";
            string baslik = kullaniciMi
                ? $"Sen [{mesaj.Zaman:HH:mm}]"
                : $"Bot ({_chatServisi.ModelAdi}) [{mesaj.Zaman:HH:mm}]";
            Color baslikRengi = kullaniciMi
                ? Color.FromArgb(27, 79, 156)
                : Color.FromArgb(27, 122, 70);

            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;

            rtbSohbet.SelectionFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            rtbSohbet.SelectionColor = baslikRengi;
            rtbSohbet.AppendText(baslik + Environment.NewLine);

            rtbSohbet.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Regular);
            rtbSohbet.SelectionColor = Color.FromArgb(31, 31, 31);
            rtbSohbet.AppendText(mesaj.Icerik + Environment.NewLine + Environment.NewLine);

            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.ScrollToCaret();
        }

        private void BilgiSatiriEkle(string metin)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionFont = new Font("Segoe UI", 9F, FontStyle.Italic);
            rtbSohbet.SelectionColor = Color.DimGray;
            rtbSohbet.AppendText(metin + Environment.NewLine + Environment.NewLine);
            rtbSohbet.ScrollToCaret();
        }

        private void HataSatiriEkle(string metin)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            rtbSohbet.SelectionColor = Color.FromArgb(165, 30, 30);
            rtbSohbet.AppendText(metin + Environment.NewLine + Environment.NewLine);
            rtbSohbet.ScrollToCaret();
        }

        private void BilgiCubugunuGuncelle(string durum)
        {
            lblDurum.Text = durum;
            lblBilgi.Text = $"Model: {_chatServisi.ModelAdi} | Mesaj: {_chatServisi.Gecmis.Count}";
        }

        private void KontrolleriGuncelle()
        {
            bool etkin = !_istekDevamEdiyor;
            btnGonder.Enabled = etkin;
            txtMesaj.Enabled = etkin;
            cmbModel.Enabled = etkin;
            btnModelleriYenile.Enabled = etkin;
            btnTalimatUygula.Enabled = etkin;
            txtSistemTalimati.Enabled = etkin;
            btnKaydet.Enabled = etkin;
            btnYukle.Enabled = etkin;
            btnTemizle.Enabled = etkin;
        }

        private void CmbModel_TextChanged(object? sender, EventArgs e)
        {
            string model = cmbModel.Text.Trim();
            if (!string.IsNullOrWhiteSpace(model))
            {
                _chatServisi.ModelAdi = model;
                lblBilgi.Text = $"Model: {_chatServisi.ModelAdi} | Mesaj: {_chatServisi.Gecmis.Count}";
            }
        }

        private async void BtnModelleriYenile_Click(object? sender, EventArgs e)
        {
            if (_istekDevamEdiyor)
            {
                return;
            }

            await ModelleriYukleAsync(sessiz: false);
        }

        private async Task ModelleriYukleAsync(bool sessiz)
        {
            _istekDevamEdiyor = true;
            KontrolleriGuncelle();
            BilgiCubugunuGuncelle("Kurulu Ollama modelleri alınıyor...");

            try
            {
                List<string> modeller = await _chatServisi.KuruluModelleriGetirAsync();
                string mevcutSecim = cmbModel.Text.Trim();

                cmbModel.BeginUpdate();
                cmbModel.Items.Clear();
                foreach (string model in modeller)
                {
                    cmbModel.Items.Add(model);
                }

                if (!string.IsNullOrWhiteSpace(mevcutSecim) &&
                    !modeller.Contains(mevcutSecim, StringComparer.OrdinalIgnoreCase))
                {
                    cmbModel.Items.Add(mevcutSecim);
                }
                cmbModel.EndUpdate();

                if (!string.IsNullOrWhiteSpace(mevcutSecim))
                {
                    cmbModel.Text = mevcutSecim;
                }
                else if (modeller.Count > 0)
                {
                    cmbModel.SelectedIndex = 0;
                }

                BilgiCubugunuGuncelle(modeller.Count > 0
                    ? $"Ollama bağlandı. {modeller.Count} model listelendi."
                    : "Ollama bağlı ancak kurulu model bulunamadı.");
            }
            catch (Exception ex)
            {
                BilgiCubugunuGuncelle(sessiz
                    ? "Uyarı: Ollama servisi şu an kapalı. Başlattıktan sonra mesaj gönderebilirsiniz."
                    : $"Hata: {ex.Message}");

                if (!sessiz)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Ollama Bağlantı Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            finally
            {
                _istekDevamEdiyor = false;
                KontrolleriGuncelle();
            }
        }

        private void BtnTalimatUygula_Click(object? sender, EventArgs e)
        {
            if (_istekDevamEdiyor)
            {
                return;
            }

            _chatServisi.SistemTalimati = txtSistemTalimati.Text.Trim();
            _chatServisi.ModelAdi = cmbModel.Text.Trim();
            _ayarlar.SistemTalimati = _chatServisi.SistemTalimati;
            if (!string.IsNullOrWhiteSpace(_chatServisi.ModelAdi))
            {
                _ayarlar.ModelAdi = _chatServisi.ModelAdi;
            }

            try
            {
                _ayarYonetici.Kaydet(_ayarlar);
                BilgiSatiriEkle("Sistem talimatı ve model ayarı güncellendi.");
                BilgiCubugunuGuncelle("Ayarlar kaydedildi.");
            }
            catch (Exception ex)
            {
                BilgiCubugunuGuncelle($"Ayarlar bellek içinde güncellendi (dosya hatası: {ex.Message}).");
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            if (_istekDevamEdiyor)
            {
                return;
            }

            SohbetGecmisiniTemizle();
        }

        private void SohbetGecmisiniTemizle()
        {
            _chatServisi.GecmisiTemizle();
            rtbSohbet.Clear();
            BilgiSatiriEkle($"Sohbet geçmişi temizlendi. Model: {_chatServisi.ModelAdi}");
            BilgiCubugunuGuncelle("Geçmiş temizlendi.");
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (_istekDevamEdiyor)
            {
                return;
            }

            if (_chatServisi.Gecmis.Count == 0)
            {
                MessageBox.Show(
                    "Kaydedilecek sohbet geçmişi bulunmuyor.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog diyalog = new SaveFileDialog
            {
                Title = "Sohbet Geçmişini Kaydet",
                Filter = "JSON Sohbet Dosyası (*.json)|*.json|Metin Dosyası (*.txt)|*.txt",
                FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.json"
            };

            if (diyalog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _sohbetKaydedici.Kaydet(_chatServisi.Gecmis, diyalog.FileName, _chatServisi.ModelAdi);
                BilgiCubugunuGuncelle($"Sohbet kaydedildi: {Path.GetFileName(diyalog.FileName)}");
                MessageBox.Show(
                    $"Sohbet geçmişi başarıyla kaydedildi:\n{diyalog.FileName}",
                    "Kayıt Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                BilgiCubugunuGuncelle($"Hata: {ex.Message}");
                MessageBox.Show(
                    $"Sohbet kaydedilirken hata oluştu:\n{ex.Message}",
                    "Kayıt Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnYukle_Click(object? sender, EventArgs e)
        {
            if (_istekDevamEdiyor)
            {
                return;
            }

            using OpenFileDialog diyalog = new OpenFileDialog
            {
                Title = "Sohbet Geçmişi Yükle",
                Filter = "JSON Sohbet Dosyası (*.json)|*.json",
                CheckFileExists = true
            };

            if (diyalog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                List<Mesaj> mesajlar = _sohbetKaydedici.Yukle(diyalog.FileName);
                _chatServisi.GecmisiYukle(mesajlar);
                rtbSohbet.Clear();
                BilgiSatiriEkle($"Sohbet geçmişi yüklendi: {Path.GetFileName(diyalog.FileName)}");

                foreach (Mesaj mesaj in _chatServisi.Gecmis)
                {
                    MesajEkranaYaz(mesaj);
                }

                BilgiCubugunuGuncelle($"Sohbet geçmişi yüklendi ({_chatServisi.Gecmis.Count} mesaj).");
            }
            catch (Exception ex)
            {
                BilgiCubugunuGuncelle($"Hata: {ex.Message}");
                MessageBox.Show(
                    $"Sohbet dosyası yüklenemedi:\n{ex.Message}",
                    "Yükleme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
