using ChatbotApp.Models;
using ChatbotApp.Services;

namespace ChatbotApp
{
    public partial class Form1 : Form
    {
        private readonly AyarYonetici _ayarYonetici = new AyarYonetici();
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
            FormClosing += Form1_FormClosing;
            btnGonder.Click += BtnGonder_Click;
            txtMesaj.KeyDown += TxtMesaj_KeyDown;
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
    }
}
