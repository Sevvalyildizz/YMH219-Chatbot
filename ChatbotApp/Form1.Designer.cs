namespace ChatbotApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlUst;
        private TableLayoutPanel tlpUst;
        private FlowLayoutPanel flpModelAraclari;
        private Label lblModel;
        private ComboBox cmbModel;
        private Button btnModelleriYenile;
        private Button btnKaydet;
        private Button btnYukle;
        private Button btnTemizle;

        private TableLayoutPanel tlpSistemTalimati;
        private Label lblSistemTalimati;
        private TextBox txtSistemTalimati;
        private Button btnTalimatUygula;

        private Panel pnlSohbet;
        private RichTextBox rtbSohbet;

        private Panel pnlGiris;
        private TableLayoutPanel tlpGiris;
        private TextBox txtMesaj;
        private Button btnGonder;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
        private ToolStripStatusLabel lblBilgi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlUst = new Panel();
            tlpUst = new TableLayoutPanel();
            flpModelAraclari = new FlowLayoutPanel();
            lblModel = new Label();
            cmbModel = new ComboBox();
            btnModelleriYenile = new Button();
            btnKaydet = new Button();
            btnYukle = new Button();
            btnTemizle = new Button();

            tlpSistemTalimati = new TableLayoutPanel();
            lblSistemTalimati = new Label();
            txtSistemTalimati = new TextBox();
            btnTalimatUygula = new Button();

            pnlSohbet = new Panel();
            rtbSohbet = new RichTextBox();

            pnlGiris = new Panel();
            tlpGiris = new TableLayoutPanel();
            txtMesaj = new TextBox();
            btnGonder = new Button();

            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            lblBilgi = new ToolStripStatusLabel();

            pnlUst.SuspendLayout();
            tlpUst.SuspendLayout();
            flpModelAraclari.SuspendLayout();
            tlpSistemTalimati.SuspendLayout();
            pnlSohbet.SuspendLayout();
            pnlGiris.SuspendLayout();
            tlpGiris.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();

            pnlUst.Dock = DockStyle.Top;
            pnlUst.Height = 92;
            pnlUst.BackColor = Color.FromArgb(243, 245, 248);
            pnlUst.Padding = new Padding(12, 8, 12, 8);

            tlpUst.Dock = DockStyle.Fill;
            tlpUst.ColumnCount = 1;
            tlpUst.RowCount = 2;
            tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpUst.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            tlpUst.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));

            flpModelAraclari.Dock = DockStyle.Fill;
            flpModelAraclari.WrapContents = false;
            flpModelAraclari.FlowDirection = FlowDirection.LeftToRight;
            flpModelAraclari.Margin = new Padding(0);

            lblModel.Text = "Model:";
            lblModel.AutoSize = true;
            lblModel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblModel.ForeColor = Color.FromArgb(30, 41, 59);
            lblModel.Margin = new Padding(0, 6, 6, 0);

            cmbModel.DropDownStyle = ComboBoxStyle.DropDown;
            cmbModel.Font = new Font("Segoe UI", 9.5F);
            cmbModel.Width = 185;
            cmbModel.Margin = new Padding(0, 2, 8, 0);

            btnModelleriYenile.Text = "Modelleri Yenile";
            btnModelleriYenile.Font = new Font("Segoe UI", 9F);
            btnModelleriYenile.Size = new Size(118, 28);
            btnModelleriYenile.Margin = new Padding(0, 2, 14, 0);

            btnKaydet.Text = "Kaydet";
            btnKaydet.Font = new Font("Segoe UI", 9F);
            btnKaydet.Size = new Size(76, 28);
            btnKaydet.Margin = new Padding(0, 2, 6, 0);

            btnYukle.Text = "Yükle";
            btnYukle.Font = new Font("Segoe UI", 9F);
            btnYukle.Size = new Size(72, 28);
            btnYukle.Margin = new Padding(0, 2, 6, 0);

            btnTemizle.Text = "Geçmişi Temizle";
            btnTemizle.Font = new Font("Segoe UI", 9F);
            btnTemizle.Size = new Size(118, 28);
            btnTemizle.Margin = new Padding(0, 2, 0, 0);

            flpModelAraclari.Controls.Add(lblModel);
            flpModelAraclari.Controls.Add(cmbModel);
            flpModelAraclari.Controls.Add(btnModelleriYenile);
            flpModelAraclari.Controls.Add(btnKaydet);
            flpModelAraclari.Controls.Add(btnYukle);
            flpModelAraclari.Controls.Add(btnTemizle);

            tlpSistemTalimati.Dock = DockStyle.Fill;
            tlpSistemTalimati.ColumnCount = 3;
            tlpSistemTalimati.RowCount = 1;
            tlpSistemTalimati.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpSistemTalimati.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSistemTalimati.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));
            tlpSistemTalimati.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSistemTalimati.Margin = new Padding(0, 4, 0, 0);

            lblSistemTalimati.Text = "Sistem Talimatı:";
            lblSistemTalimati.AutoSize = true;
            lblSistemTalimati.Font = new Font("Segoe UI", 9F);
            lblSistemTalimati.ForeColor = Color.DimGray;
            lblSistemTalimati.Anchor = AnchorStyles.Left;
            lblSistemTalimati.Margin = new Padding(0, 0, 8, 0);

            txtSistemTalimati.Dock = DockStyle.Fill;
            txtSistemTalimati.Font = new Font("Segoe UI", 9F);
            txtSistemTalimati.Margin = new Padding(0, 2, 8, 2);

            btnTalimatUygula.Text = "Uygula";
            btnTalimatUygula.Dock = DockStyle.Fill;
            btnTalimatUygula.Font = new Font("Segoe UI", 9F);
            btnTalimatUygula.Margin = new Padding(0, 1, 0, 1);

            tlpSistemTalimati.Controls.Add(lblSistemTalimati, 0, 0);
            tlpSistemTalimati.Controls.Add(txtSistemTalimati, 1, 0);
            tlpSistemTalimati.Controls.Add(btnTalimatUygula, 2, 0);

            tlpUst.Controls.Add(flpModelAraclari, 0, 0);
            tlpUst.Controls.Add(tlpSistemTalimati, 0, 1);
            pnlUst.Controls.Add(tlpUst);

            pnlSohbet.Dock = DockStyle.Fill;
            pnlSohbet.BackColor = Color.FromArgb(248, 249, 251);
            pnlSohbet.Padding = new Padding(12, 10, 12, 8);

            rtbSohbet.Dock = DockStyle.Fill;
            rtbSohbet.ReadOnly = true;
            rtbSohbet.BackColor = Color.White;
            rtbSohbet.BorderStyle = BorderStyle.FixedSingle;
            rtbSohbet.Font = new Font("Segoe UI", 10F);
            rtbSohbet.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbSohbet.DetectUrls = false;
            pnlSohbet.Controls.Add(rtbSohbet);

            pnlGiris.Dock = DockStyle.Bottom;
            pnlGiris.Height = 62;
            pnlGiris.BackColor = Color.FromArgb(243, 245, 248);
            pnlGiris.Padding = new Padding(12, 10, 12, 10);

            tlpGiris.Dock = DockStyle.Fill;
            tlpGiris.ColumnCount = 2;
            tlpGiris.RowCount = 1;
            tlpGiris.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpGiris.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
            tlpGiris.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            txtMesaj.Dock = DockStyle.Fill;
            txtMesaj.Font = new Font("Segoe UI", 10.5F);
            txtMesaj.PlaceholderText = "Mesajınızı yazın ve Enter'a basın...";
            txtMesaj.Margin = new Padding(0, 5, 10, 4);

            btnGonder.Text = "Gönder";
            btnGonder.Dock = DockStyle.Fill;
            btnGonder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGonder.BackColor = Color.FromArgb(30, 95, 168);
            btnGonder.ForeColor = Color.White;
            btnGonder.FlatStyle = FlatStyle.Flat;
            btnGonder.FlatAppearance.BorderSize = 0;
            btnGonder.Margin = new Padding(0, 2, 0, 2);

            tlpGiris.Controls.Add(txtMesaj, 0, 0);
            tlpGiris.Controls.Add(btnGonder, 1, 0);
            pnlGiris.Controls.Add(tlpGiris);

            statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum, lblBilgi });
            statusStrip.SizingGrip = false;

            lblDurum.Spring = true;
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            lblDurum.Text = "Hazır";

            lblBilgi.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblBilgi.Text = "Model: - | Mesaj: 0";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 620);
            MinimumSize = new Size(760, 500);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Ollama LLM Sohbet Botu";

            Controls.Add(pnlSohbet);
            Controls.Add(pnlGiris);
            Controls.Add(pnlUst);
            Controls.Add(statusStrip);

            pnlUst.ResumeLayout(false);
            tlpUst.ResumeLayout(false);
            flpModelAraclari.ResumeLayout(false);
            flpModelAraclari.PerformLayout();
            tlpSistemTalimati.ResumeLayout(false);
            tlpSistemTalimati.PerformLayout();
            pnlSohbet.ResumeLayout(false);
            pnlGiris.ResumeLayout(false);
            tlpGiris.ResumeLayout(false);
            tlpGiris.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
