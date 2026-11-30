using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Hastane_Uygulamasi
{
    public partial class MuayeneForm : Form
    {
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("user32.dll")]
        private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;
        private const int CORNER = 12;

        // --- Renk paleti ---
        private static readonly Color BgForm       = Color.FromArgb(21, 26, 30);
        private static readonly Color BgPanel      = Color.FromArgb(26, 32, 40);
        private static readonly Color BgInput      = Color.FromArgb(17, 21, 24);
        private static readonly Color FgText       = Color.FromArgb(226, 232, 240);
        private static readonly Color FgLabel      = Color.FromArgb(148, 163, 184);
        private static readonly Color FgHeader     = Color.FromArgb(96, 165, 250);
        private static readonly Color BtnPrimary   = Color.FromArgb(59, 130, 246);
        private static readonly Color BtnPrimaryHov= Color.FromArgb(37, 99, 235);
        private static readonly Color BtnSuccess   = Color.FromArgb(34, 197, 94);
        private static readonly Color BtnSuccessHov= Color.FromArgb(22, 163, 74);
        private static readonly Color BtnDanger    = Color.FromArgb(239, 68, 68);
        private static readonly Color BtnDangerHov = Color.FromArgb(220, 38, 38);
        private static readonly Color BtnGray      = Color.FromArgb(55, 65, 81);
        private static readonly Color BtnGrayHov   = Color.FromArgb(75, 85, 99);
        private static readonly Color AlerjiBg     = Color.FromArgb(45, 20, 20);
        private static readonly Color AlerjiHeader = Color.FromArgb(239, 68, 68);
        private static readonly Color AlerjiItemBg = Color.FromArgb(55, 24, 24);
        private static readonly Color TabActive    = Color.FromArgb(37, 99, 235);
        private static readonly Color TabInactive  = Color.FromArgb(30, 40, 52);
        private static readonly Color TabHover     = Color.FromArgb(45, 55, 70);

        // --- State ---
        private readonly int _randevuId;
        private readonly int _hastaId;
        private readonly string _hastaAdSoyad;
        private readonly int _doktorId;
        private readonly Action _onComplete;
        private int _muayeneId;
        private bool _muayeneKaydedildi;

        // --- Sol panel ---
        private Panel pnlSol;
        private Panel pnlHastaBilgi;
        private Panel pnlAlerjiler;
        private Panel pnlKronik;

        // --- Sağ panel ---
        private Panel pnlSag;
        private Panel pnlTabIcerik;
        private Button btnTabMuayene, btnTabRecete, btnTabGecmis;
        private Label lblTabCizgi;

        // --- Muayene tab ---
        private Panel pnlMuayene;
        private Panel pnlSikayetKart, pnlBulgularKart, pnlTeshisKart;
        private RichTextBox rtbSikayet, rtbBulgular, rtbTeshis;
        private Button btnMuayeneKaydet;

        // --- Reçete tab ---
        private Panel pnlRecete;
        private Panel pnlReceteUst, pnlReceteListeKart;
        private Label lblReceteListeBaslik, lblAramaPlaceholder;
        private TextBox txtIlacAra;
        private DataGridView dgvIlacSonuc;
        private DataGridView dgvReceteListesi;
        private Panel pnlIlacDetay;
        private TextBox txtDozaj, txtKullanimSekli, txtKutuSayisi, txtKullanimSuresi;
        private Button btnIlacEkle;
        private Button btnReceteKaydet;
        private Label lblReceteDurum;

        // --- Geçmiş tab ---
        private Panel pnlGecmis;
        private DataGridView dgvGecmis;

        // --- Genel ---
        private Button btnKapat;

        public MuayeneForm(int randevuId, int hastaId, string hastaAdSoyad,
            int doktorId, Action onComplete)
        {
            InitializeComponent();

            _randevuId = randevuId;
            _hastaId = hastaId;
            _hastaAdSoyad = hastaAdSoyad;
            _doktorId = doktorId;
            _onComplete = onComplete;

            KapatButonuYarat();
            FormDragYap();
        }

        private void MuayeneForm_Load(object sender, EventArgs e)
        {
            var screen = Screen.FromControl(this).WorkingArea;
            Width = (int)(screen.Width * 0.80);
            Height = (int)(screen.Height * 0.80);
            StartPosition = FormStartPosition.CenterScreen;

            SolPaneliYarat();
            SagPaneliYarat();
            VerileriYukle();
            TabSec(btnTabMuayene);
            OrtalaIcerik();
        }

        private void MuayeneForm_Resize(object sender, EventArgs e)
        {
            OrtalaIcerik();
        }

        // ======================== KAPAT BUTONU ========================

        private void KapatButonuYarat()
        {
            btnKapat = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = BtnDanger,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(38, 38),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, ev) => Close();
            btnKapat.MouseEnter += (s, ev) => btnKapat.BackColor = BtnDangerHov;
            btnKapat.MouseLeave += (s, ev) => btnKapat.BackColor = BtnDanger;
            btnKapat.HandleCreated += (s, ev) => Yuvarlat(btnKapat, 16);
            Controls.Add(btnKapat);
        }

        private void FormDragYap()
        {
            MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
                }
            };
        }

        // ======================== SOL PANEL (%35) ========================

        private void SolPaneliYarat()
        {
            pnlSol = new Panel
            {
                BackColor = Color.Transparent
            };
            Controls.Add(pnlSol);

            HastaBilgiPaneliYarat();
            AlerjiPaneliYarat();
            KronikPaneliYarat();
        }

        private void HastaBilgiPaneliYarat()
        {
            pnlHastaBilgi = PanelOlustur(BgPanel);
            pnlSol.Controls.Add(pnlHastaBilgi);

            var lblBaslik = new Label
            {
                Text = "HASTA BİLGİLERİ",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = FgHeader,
                BackColor = Color.Transparent,
                Location = new Point(14, 14),
                AutoSize = true
            };
            pnlHastaBilgi.Controls.Add(lblBaslik);
        }

        private void AlerjiPaneliYarat()
        {
            pnlAlerjiler = PanelOlustur(BgPanel);
            pnlSol.Controls.Add(pnlAlerjiler);
        }

        private void KronikPaneliYarat()
        {
            pnlKronik = PanelOlustur(BgPanel);
            pnlSol.Controls.Add(pnlKronik);

            var lblBaslik = new Label
            {
                Text = "KRONİK HASTALIKLAR",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = FgHeader,
                BackColor = Color.Transparent,
                Location = new Point(14, 14),
                AutoSize = true
            };
            pnlKronik.Controls.Add(lblBaslik);
        }

        // ======================== SAĞ PANEL (%65) ========================

        private void SagPaneliYarat()
        {
            pnlSag = new Panel
            {
                BackColor = Color.Transparent
            };
            Controls.Add(pnlSag);

            TabButonlariYarat();
            TabIcerikPanelleriYarat();
        }

        private void TabButonlariYarat()
        {
            btnTabMuayene = TabButonu("Muayene", 0);
            btnTabMuayene.Click += (s, e) => TabSec(btnTabMuayene);
            pnlSag.Controls.Add(btnTabMuayene);

            btnTabRecete = TabButonu("Reçete", 1);
            btnTabRecete.Click += (s, e) => TabSec(btnTabRecete);
            pnlSag.Controls.Add(btnTabRecete);

            btnTabGecmis = TabButonu("Geçmiş İşlemler", 2);
            btnTabGecmis.Click += (s, e) => TabSec(btnTabGecmis);
            pnlSag.Controls.Add(btnTabGecmis);

            lblTabCizgi = new Label
            {
                BackColor = TabActive,
                Height = 3
            };
            pnlSag.Controls.Add(lblTabCizgi);

            pnlTabIcerik = new Panel
            {
                BackColor = Color.Transparent
            };
            pnlSag.Controls.Add(pnlTabIcerik);
        }

        private Button TabButonu(string metin, int index)
        {
            var btn = new Button
            {
                Text = metin,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = FgLabel,
                BackColor = TabInactive,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(index == 2 ? 170 : 120, 44),
                Cursor = Cursors.Hand,
                Tag = index
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) =>
            {
                if (btn.BackColor != TabActive)
                    btn.BackColor = TabHover;
            };
            btn.MouseLeave += (s, e) =>
            {
                if (btn.BackColor != TabActive)
                    btn.BackColor = TabInactive;
            };
            btn.HandleCreated += (s, ev) => Yuvarlat(btn, CORNER);
            return btn;
        }

        private void TabIcerikPanelleriYarat()
        {
            MuayeneTabYarat();
            ReceteTabYarat();
            GecmisTabYarat();
        }

        // ======================== MUAYENE TAB ========================

        private void MuayeneTabYarat()
        {
            pnlMuayene = new Panel
            {
                BackColor = Color.Transparent,
                Visible = false,
                AutoScroll = false
            };
            pnlTabIcerik.Controls.Add(pnlMuayene);

            // --- Sayfa başlığı ---
            var lblSayfaBaslik = new Label
            {
                Text = "MUAYENE",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = FgHeader,
                BackColor = Color.Transparent,
                AutoSize = true
            };
            pnlMuayene.Controls.Add(lblSayfaBaslik);

            var lblAltBaslik = new Label
            {
                Text = "Hastanın şikayetini, bulgularını ve teşhisinizi giriniz.",
                Font = new Font("Segoe UI", 11F),
                ForeColor = FgLabel,
                BackColor = Color.Transparent,
                AutoSize = true
            };
            pnlMuayene.Controls.Add(lblAltBaslik);

            // --- Şikayet kartı ---
            pnlSikayetKart = SectionKartOlustur("ŞİKAYET", "Hastanın başvuru şikayetini yazın",
                Color.FromArgb(249, 115, 22)); // turuncu
            pnlMuayene.Controls.Add(pnlSikayetKart);

            rtbSikayet = new RichTextBox
            {
                Font = new Font("Segoe UI", 13F),
                ForeColor = FgText,
                BackColor = BgInput,
                BorderStyle = BorderStyle.None,
                MaxLength = 2000
            };
            pnlSikayetKart.Controls.Add(rtbSikayet);

            // --- Bulgular kartı ---
            pnlBulgularKart = SectionKartOlustur("BULGULAR", "Fiziki muayene bulgularını yazın",
                Color.FromArgb(59, 130, 246)); // mavi
            pnlMuayene.Controls.Add(pnlBulgularKart);

            rtbBulgular = new RichTextBox
            {
                Font = new Font("Segoe UI", 13F),
                ForeColor = FgText,
                BackColor = BgInput,
                BorderStyle = BorderStyle.None,
                MaxLength = 2000
            };
            pnlBulgularKart.Controls.Add(rtbBulgular);

            // --- Teşhis kartı ---
            pnlTeshisKart = SectionKartOlustur("TEŞHİS", "Koyduğunuz teşhisi yazın (zorunlu)",
                Color.FromArgb(239, 68, 68)); // kırmızı
            pnlMuayene.Controls.Add(pnlTeshisKart);

            rtbTeshis = new RichTextBox
            {
                Font = new Font("Segoe UI", 13F),
                ForeColor = FgText,
                BackColor = BgInput,
                BorderStyle = BorderStyle.None,
                MaxLength = 1000
            };
            pnlTeshisKart.Controls.Add(rtbTeshis);

            // --- Kaydet butonu ---
            btnMuayeneKaydet = new Button
            {
                Text = "MUAYENEYİ KAYDET",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = BtnSuccess,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnMuayeneKaydet.FlatAppearance.BorderSize = 0;
            btnMuayeneKaydet.Click += btnMuayeneKaydet_Click;
            btnMuayeneKaydet.MouseEnter += (s, e) => btnMuayeneKaydet.BackColor = BtnSuccessHov;
            btnMuayeneKaydet.MouseLeave += (s, e) => btnMuayeneKaydet.BackColor = BtnSuccess;
            btnMuayeneKaydet.HandleCreated += (s, e) => Yuvarlat(btnMuayeneKaydet, CORNER);
            pnlMuayene.Controls.Add(btnMuayeneKaydet);
        }

        private static Panel SectionKartOlustur(string baslik, string altBaslik, Color renk)
        {
            var kart = new Panel
            {
                BackColor = BgPanel,
                BorderStyle = BorderStyle.None
            };

            // Sol renkli çubuk
            var cubuk = new Panel
            {
                BackColor = renk,
                Width = 5,
                Dock = DockStyle.Left
            };
            kart.Controls.Add(cubuk);

            // Başlık alanı (üstte sabit)
            var pnlBaslik = new Panel
            {
                Height = 42,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(30, 36, 45),
                Padding = new Padding(10, 0, 0, 0)
            };

            var lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = renk,
                BackColor = Color.Transparent,
                Location = new Point(10, 6),
                AutoSize = true
            };
            pnlBaslik.Controls.Add(lblBaslik);

            var lblAlt = new Label
            {
                Text = altBaslik,
                Font = new Font("Segoe UI", 8F),
                ForeColor = FgLabel,
                BackColor = Color.Transparent,
                Location = new Point(10, 24),
                AutoSize = true
            };
            pnlBaslik.Controls.Add(lblAlt);

            kart.Controls.Add(pnlBaslik);

            return kart;
        }

        // ======================== REÇETE TAB ========================

        private void ReceteTabYarat()
        {
            pnlRecete = new Panel
            {
                BackColor = Color.Transparent,
                Visible = false,
                AutoScroll = false
            };
            pnlTabIcerik.Controls.Add(pnlRecete);

            // --- Sayfa başlığı ---
            var lblSayfaBaslik = new Label
            {
                Text = "REÇETE YAZ",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = FgHeader,
                BackColor = Color.Transparent,
                AutoSize = true
            };
            pnlRecete.Controls.Add(lblSayfaBaslik);

            // --- Üst alan: Arama + İlaç Sonuçları ---
            pnlReceteUst = new Panel
            {
                BackColor = BgPanel
            };
            pnlRecete.Controls.Add(pnlReceteUst);

            // Arama kutusu kartı
            var pnlAramaKart = new Panel
            {
                BackColor = BgInput,
                Height = 46,
                Dock = DockStyle.Top
            };
            pnlReceteUst.Controls.Add(pnlAramaKart);

            // Arama ikonu
            var lblAramaIcon = new Label
            {
                Text = "🔍",
                Font = new Font("Segoe UI", 14F),
                ForeColor = FgLabel,
                BackColor = Color.Transparent,
                Location = new Point(14, 10),
                AutoSize = true
            };
            pnlAramaKart.Controls.Add(lblAramaIcon);

            txtIlacAra = new TextBox
            {
                Font = new Font("Segoe UI", 13F),
                ForeColor = FgText,
                BackColor = BgInput,
                BorderStyle = BorderStyle.None,
                Location = new Point(49, 11),
                Size = new Size(pnlReceteUst.Width - 65, 28)
            };
            txtIlacAra.TextChanged += txtIlacAra_TextChanged;
            pnlAramaKart.Controls.Add(txtIlacAra);

            lblAramaPlaceholder = new Label
            {
                Text = "İlaç adı yazın (en az 2 harf)...",
                Font = new Font("Segoe UI", 13F),
                ForeColor = FgLabel,
                BackColor = Color.Transparent,
                Location = new Point(49, 11),
                AutoSize = true
            };
            txtIlacAra.Enter += (s, e) => lblAramaPlaceholder.Visible = false;
            txtIlacAra.Leave += (s, e) => lblAramaPlaceholder.Visible = string.IsNullOrEmpty(txtIlacAra.Text);
            pnlAramaKart.Controls.Add(lblAramaPlaceholder);

            // İlaç sonuç grid
            dgvIlacSonuc = new DataGridView
            {
                BackgroundColor = BgInput,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            GridStyle(dgvIlacSonuc);
            dgvIlacSonuc.ColumnHeadersHeight = 40;
            dgvIlacSonuc.RowTemplate.Height = 36;
            dgvIlacSonuc.SelectionChanged += dgvIlacSonuc_SelectionChanged;
            pnlReceteUst.Controls.Add(dgvIlacSonuc);

            // --- İlaç detay kartı ---
            pnlIlacDetay = new Panel
            {
                BackColor = BgPanel,
                Visible = false
            };
            pnlRecete.Controls.Add(pnlIlacDetay);

            var detayUstCubuk = new Panel
            {
                BackColor = BtnPrimary,
                Height = 4,
                Dock = DockStyle.Top
            };
            pnlIlacDetay.Controls.Add(detayUstCubuk);

            var detayBaslik = new Label
            {
                Text = "İLAÇ DETAYI",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = FgHeader,
                BackColor = Color.Transparent,
                Location = new Point(14, 12),
                AutoSize = true
            };
            pnlIlacDetay.Controls.Add(detayBaslik);

            int dx = 14, dy = 42;

            txtDozaj = ReceteInputOlustur("Dozaj", "örn: 2x1", dx, dy);
            pnlIlacDetay.Controls.Add(txtDozaj);

            txtKullanimSekli = ReceteInputOlustur("Kullanım Şekli", "örn: Aç karnına", dx + 200, dy);
            pnlIlacDetay.Controls.Add(txtKullanimSekli);

            txtKutuSayisi = ReceteInputOlustur("Kutu Sayısı", "örn: 1", dx, dy + 52);
            pnlIlacDetay.Controls.Add(txtKutuSayisi);

            txtKullanimSuresi = ReceteInputOlustur("Kullanım Süresi (gün)", "örn: 7", dx + 200, dy + 52);
            pnlIlacDetay.Controls.Add(txtKullanimSuresi);

            btnIlacEkle = new Button
            {
                Text = "+ Reçeteye Ekle",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = BtnPrimary,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(180, 42),
                Location = new Point(dx + 420, dy + 52),
                Cursor = Cursors.Hand
            };
            btnIlacEkle.FlatAppearance.BorderSize = 0;
            btnIlacEkle.Click += btnIlacEkle_Click;
            btnIlacEkle.MouseEnter += (s, e) => btnIlacEkle.BackColor = BtnPrimaryHov;
            btnIlacEkle.MouseLeave += (s, e) => btnIlacEkle.BackColor = BtnPrimary;
            btnIlacEkle.HandleCreated += (s, e) => Yuvarlat(btnIlacEkle, CORNER);
            pnlIlacDetay.Controls.Add(btnIlacEkle);

            // --- Reçete listesi kartı ---
            pnlReceteListeKart = new Panel
            {
                BackColor = BgPanel
            };
            pnlRecete.Controls.Add(pnlReceteListeKart);

            var listeUstCubuk = new Panel
            {
                BackColor = BtnSuccess,
                Height = 4,
                Dock = DockStyle.Top
            };
            pnlReceteListeKart.Controls.Add(listeUstCubuk);

            lblReceteListeBaslik = new Label
            {
                Text = "REÇETEYE EKLENEN İLAÇLAR",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = FgHeader,
                BackColor = Color.Transparent,
                Height = 36,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0)
            };
            pnlReceteListeKart.Controls.Add(lblReceteListeBaslik);

            dgvReceteListesi = new DataGridView
            {
                BackgroundColor = BgInput,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = true,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            GridStyle(dgvReceteListesi);
            dgvReceteListesi.ColumnHeadersHeight = 38;
            dgvReceteListesi.RowTemplate.Height = 34;
            dgvReceteListesi.UserDeletedRow += (s, e) => ReceteButonDurumGuncelle();
            dgvReceteListesi.RowsAdded += (s, e) => ReceteButonDurumGuncelle();
            dgvReceteListesi.RowsRemoved += (s, e) => ReceteButonDurumGuncelle();
            pnlReceteListeKart.Controls.Add(dgvReceteListesi);

            ReceteListesiKolonlariHazirla();

            // --- Alt bilgi ve kaydet ---
            lblReceteDurum = new Label
            {
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(249, 115, 22),
                BackColor = Color.Transparent,
                AutoSize = true,
                Text = ""
            };
            pnlRecete.Controls.Add(lblReceteDurum);

            btnReceteKaydet = new Button
            {
                Text = "REÇETEYİ KAYDET",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = BtnGray,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnReceteKaydet.FlatAppearance.BorderSize = 0;
            btnReceteKaydet.Click += btnReceteKaydet_Click;
            btnReceteKaydet.MouseEnter += (s, e) =>
            {
                if (btnReceteKaydet.Enabled)
                    btnReceteKaydet.BackColor = BtnPrimaryHov;
            };
            btnReceteKaydet.MouseLeave += (s, e) =>
            {
                if (btnReceteKaydet.Enabled)
                    btnReceteKaydet.BackColor = BtnPrimary;
            };
            btnReceteKaydet.HandleCreated += (s, e) => Yuvarlat(btnReceteKaydet, CORNER);
            pnlRecete.Controls.Add(btnReceteKaydet);
        }

        private TextBox ReceteInputOlustur(string etiket, string placeholder, int x, int y)
        {
            var lbl = new Label
            {
                Text = etiket,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = FgLabel,
                BackColor = Color.Transparent,
                Location = new Point(x, y),
                AutoSize = true
            };
            pnlIlacDetay.Controls.Add(lbl);

            var tb = new TextBox
            {
                Location = new Point(x, y + 22),
                Size = new Size(175, 30),
                Font = new Font("Segoe UI", 12F),
                ForeColor = FgText,
                BackColor = BgInput,
                BorderStyle = BorderStyle.FixedSingle
            };
            return tb;
        }

        private void ReceteListesiKolonlariHazirla()
        {
            dgvReceteListesi.Columns.Clear();
            dgvReceteListesi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IlacID", HeaderText = "ID", Visible = false
            });
            dgvReceteListesi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IlacAdi", HeaderText = "İlaç Adı", Width = 180
            });
            dgvReceteListesi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Dozaj", HeaderText = "Dozaj", Width = 90
            });
            dgvReceteListesi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "KullanimSekli", HeaderText = "Kullanım Şekli", Width = 130
            });
            dgvReceteListesi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "KutuSayisi", HeaderText = "Kutu", Width = 55
            });
            dgvReceteListesi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "KullanimSuresi", HeaderText = "Süre (gün)", Width = 80
            });
        }

        // ======================== GEÇMİŞ TAB ========================

        private void GecmisTabYarat()
        {
            pnlGecmis = new Panel
            {
                BackColor = Color.Transparent,
                Visible = false
            };
            pnlTabIcerik.Controls.Add(pnlGecmis);

            var lblSayfaBaslik = new Label
            {
                Text = "GEÇMİŞ İŞLEMLER",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = FgHeader,
                BackColor = Color.Transparent,
                AutoSize = true
            };
            pnlGecmis.Controls.Add(lblSayfaBaslik);

            var lblAltBaslik = new Label
            {
                Text = "Hastanın daha önceki muayene, laboratuvar ve görüntüleme kayıtları.",
                Font = new Font("Segoe UI", 11F),
                ForeColor = FgLabel,
                BackColor = Color.Transparent,
                AutoSize = true
            };
            pnlGecmis.Controls.Add(lblAltBaslik);

            var kart = new Panel
            {
                BackColor = BgPanel
            };
            pnlGecmis.Controls.Add(kart);

            var cubuk = new Panel
            {
                BackColor = Color.FromArgb(59, 130, 246),
                Height = 4,
                Dock = DockStyle.Top
            };
            kart.Controls.Add(cubuk);

            dgvGecmis = new DataGridView
            {
                BackgroundColor = BgInput,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            GridStyle(dgvGecmis);
            dgvGecmis.ColumnHeadersHeight = 42;
            dgvGecmis.RowTemplate.Height = 38;
            kart.Controls.Add(dgvGecmis);
        }

        // ======================== VERİ YÜKLEME ========================

        private void VerileriYukle()
        {
            HastaBilgileriniYukle();
            AlerjileriYukle();
            KronikHastaliklariYukle();
            GecmisiYukle();
        }

        private void HastaBilgileriniYukle()
        {
            try
            {
                DataTable dt = DatabaseManager.HastaProfilGetir(_hastaId);
                if (dt.Rows.Count == 0) return;
                DataRow row = dt.Rows[0];

                // Bilgi satırları
                int y = 42;
                BilgiSatiriEkle($"Ad Soyad: {row["ad"]} {row["soyad"]}", ref y);
                BilgiSatiriEkle($"TC Kimlik: {row["tc_no"]}", ref y);

                DateTime dogum = Convert.ToDateTime(row["dogum_tarihi"]);
                int yas = YasHesapla(dogum);
                BilgiSatiriEkle($"Doğum: {dogum:dd.MM.yyyy} ({yas})", ref y);

                BilgiSatiriEkle($"Cinsiyet: {row["cinsiyet"]}", ref y);
                string kan = row["kan_grubu"] == DBNull.Value ? "-" : row["kan_grubu"].ToString();
                BilgiSatiriEkle($"Kan Grubu: {kan}", ref y);
                BilgiSatiriEkle($"Telefon: {row["telefon"]}", ref y);

                // Boy, Kilo, VKİ
                double? boyCm = null;
                if (row["boy"] != DBNull.Value)
                {
                    double raw = Convert.ToDouble(row["boy"]);
                    boyCm = raw < 3 ? raw * 100 : raw; // metre geleni cm'e çevir
                }
                string boyStr = boyCm.HasValue ? $"{boyCm:F0} cm" : "-";
                string kiloStr = row["kilo"] == DBNull.Value ? "-" : $"{row["kilo"]} kg";
                BilgiSatiriEkle($"Boy: {boyStr}", ref y);
                BilgiSatiriEkle($"Kilo: {kiloStr}", ref y);

                if (boyCm.HasValue && row["kilo"] != DBNull.Value)
                {
                    double boy = boyCm.Value / 100.0;
                    double kilo = Convert.ToDouble(row["kilo"]);
                    double vki = kilo / (boy * boy);
                    string vkiKategori = VkiKategori(vki);
                    Color vkiRenk = VkiRenk(vki);

                    var lblVki = new Label
                    {
                        Text = $"VKİ: {vki:F1} — {vkiKategori}",
                        Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                        ForeColor = vkiRenk,
                        BackColor = Color.Transparent,
                        Location = new Point(14, y),
                        AutoSize = true
                    };
                    pnlHastaBilgi.Controls.Add(lblVki);
                    y += 32;
                }
            }
            catch { }
        }

        private void BilgiSatiriEkle(string metin, ref int y)
        {
            var lbl = new Label
            {
                Text = metin,
                Font = new Font("Segoe UI", 12F),
                ForeColor = FgText,
                BackColor = Color.Transparent,
                Location = new Point(14, y),
                AutoSize = true
            };
            pnlHastaBilgi.Controls.Add(lbl);
            y += 32;
        }

        private void AlerjileriYukle()
        {
            pnlAlerjiler.Controls.Clear();

            DataTable dt;
            try { dt = DatabaseManager.HastaAlerjileriGetir(_hastaId); }
            catch { dt = new DataTable(); }

            bool varMi = dt.Rows.Count > 0;

            // Header
            var pnlHeader = new Panel
            {
                BackColor = varMi ? AlerjiHeader : BgPanel,
                Location = new Point(0, 0),
                Height = 42
            };

            string baslik = varMi ? $"⚠ ALERJİLER ({dt.Rows.Count}) — DİKKAT!" : "ALERJİLER";
            var lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = varMi ? Color.White : FgHeader,
                BackColor = Color.Transparent,
                Location = new Point(14, 9),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblBaslik);
            pnlAlerjiler.Controls.Add(pnlHeader);

            if (!varMi)
            {
                var lblYok = new Label
                {
                    Text = "Bilinen alerji kaydı yok.",
                    Font = new Font("Segoe UI", 11F),
                    ForeColor = FgLabel,
                    BackColor = Color.Transparent,
                    Location = new Point(14, 52),
                    AutoSize = true
                };
                pnlAlerjiler.Controls.Add(lblYok);
                return;
            }

            int y = 50;
            foreach (DataRow row in dt.Rows)
            {
                string alerjen = row["alerjen_adi"].ToString();
                string reaksiyon = row["reaksiyon"] == DBNull.Value ? "" : row["reaksiyon"].ToString();
                string siddet = row["siddet"] == DBNull.Value ? "" : row["siddet"].ToString();

                var kart = new Panel
                {
                    BackColor = AlerjiItemBg,
                    Location = new Point(8, y),
                    Size = new Size(pnlAlerjiler.Width - 22, 52),
                    BorderStyle = BorderStyle.FixedSingle
                };
                kart.Paint += (s, e) =>
                {
                    ControlPaint.DrawBorder(e.Graphics, kart.ClientRectangle,
                        Color.FromArgb(239, 68, 68), ButtonBorderStyle.Solid);
                };

                var lblAd = new Label
                {
                    Text = alerjen,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(252, 165, 165),
                    BackColor = Color.Transparent,
                    Location = new Point(10, 4),
                    AutoSize = true
                };
                kart.Controls.Add(lblAd);

                string altMetin = reaksiyon;
                if (!string.IsNullOrEmpty(siddet))
                    altMetin = string.IsNullOrEmpty(altMetin) ? siddet : $"{siddet} — {altMetin}";

                var lblAlt = new Label
                {
                    Text = altMetin,
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(248, 180, 180),
                    BackColor = Color.Transparent,
                    Location = new Point(10, 26),
                    AutoSize = true
                };
                kart.Controls.Add(lblAlt);

                pnlAlerjiler.Controls.Add(kart);
                y += 58;
            }
        }

        private void KronikHastaliklariYukle()
        {
            // Remove previous items (keep header)
            var toRemove = new List<Control>();
            foreach (Control c in pnlKronik.Controls)
                if (c is Label l && l.Text != "KRONİK HASTALIKLAR" && l.Font.SizeInPoints > 12)
                    toRemove.Add(c);
                else if (c is Panel && !(c is Label))
                    toRemove.Add(c);

            foreach (var c in toRemove)
                pnlKronik.Controls.Remove(c);

            DataTable dt;
            try { dt = DatabaseManager.HastaKronikHastaliklariGetir(_hastaId); }
            catch { dt = new DataTable(); }

            if (dt.Rows.Count == 0)
            {
                var lblYok = new Label
                {
                    Text = "Kronik hastalık kaydı yok.",
                    Font = new Font("Segoe UI", 11F),
                    ForeColor = FgLabel,
                    BackColor = Color.Transparent,
                    Location = new Point(14, 48),
                    AutoSize = true
                };
                pnlKronik.Controls.Add(lblYok);
                return;
            }

            int y = 48;
            foreach (DataRow row in dt.Rows)
            {
                string hastalik = row["hastalik_adi"].ToString();
                string teshis = row["teshis_tarihi"] == DBNull.Value ? "" :
                    Convert.ToDateTime(row["teshis_tarihi"]).ToString("yyyy");
                string aciklama = row["aciklama"] == DBNull.Value ? "" : row["aciklama"].ToString();

                var lblAd = new Label
                {
                    Text = $"• {hastalik}" + (string.IsNullOrEmpty(teshis) ? "" : $" ({teshis})"),
                    Font = new Font("Segoe UI", 11F),
                    ForeColor = FgText,
                    BackColor = Color.Transparent,
                    Location = new Point(14, y),
                    AutoSize = true
                };
                pnlKronik.Controls.Add(lblAd);
                y += 26;

                if (!string.IsNullOrEmpty(aciklama))
                {
                    var lblAciklama = new Label
                    {
                        Text = aciklama,
                        Font = new Font("Segoe UI", 9F),
                        ForeColor = FgLabel,
                        BackColor = Color.Transparent,
                        Location = new Point(28, y),
                        MaximumSize = new Size(pnlKronik.Width - 40, 0),
                        AutoSize = true
                    };
                    pnlKronik.Controls.Add(lblAciklama);
                    y += lblAciklama.PreferredHeight + 6;
                }
                y += 6;
            }
        }

        private void GecmisiYukle()
        {
            try
            {
                DataTable dt = DatabaseManager.HastaGecmisiGetir(_hastaId);
                dgvGecmis.DataSource = dt;

                if (dt.Columns.Count > 0)
                {
                    dgvGecmis.Columns["KayitTuru"].HeaderText = "Tür";
                    dgvGecmis.Columns["KayitTuru"].Width = 100;
                    dgvGecmis.Columns["Tarih"].HeaderText = "Tarih";
                    dgvGecmis.Columns["Tarih"].Width = 150;
                    dgvGecmis.Columns["Doktor"].HeaderText = "Doktor";
                    dgvGecmis.Columns["Doktor"].Width = 180;
                    dgvGecmis.Columns["Aciklama"].HeaderText = "Açıklama";
                    dgvGecmis.Columns["Aciklama"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
            catch { dgvGecmis.DataSource = null; }
        }

        // ======================== TAB GEÇİŞİ ========================

        private void TabSec(Button aktifTab)
        {
            foreach (var btn in new[] { btnTabMuayene, btnTabRecete, btnTabGecmis })
            {
                bool aktif = btn == aktifTab;
                btn.BackColor = aktif ? TabActive : TabInactive;
                btn.ForeColor = aktif ? Color.White : FgLabel;
                btn.Font = new Font(btn.Font, aktif ? FontStyle.Bold : FontStyle.Regular);
            }

            pnlMuayene.Visible = aktifTab == btnTabMuayene;
            pnlRecete.Visible = aktifTab == btnTabRecete;
            pnlGecmis.Visible = aktifTab == btnTabGecmis;

            if (aktifTab == btnTabRecete)
                ReceteButonDurumGuncelle();

            OrtalaIcerik();
        }

        // ======================== MUAYENE KAYDET ========================

        private void btnMuayeneKaydet_Click(object sender, EventArgs e)
        {
            string teshis = rtbTeshis.Text.Trim();
            if (string.IsNullOrWhiteSpace(teshis))
            {
                MessageBox.Show("Teşhis alanı zorunludur.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                rtbTeshis.Focus();
                return;
            }

            try
            {
                string sikayet = rtbSikayet.Text.Trim();
                string bulgular = rtbBulgular.Text.Trim();

                _muayeneId = DatabaseManager.MuayeneKaydet(
                    _randevuId, sikayet, bulgular, teshis, _doktorId);

                _muayeneKaydedildi = true;

                MessageBox.Show("Muayene başarıyla kaydedildi. Artık reçete yazabilirsiniz.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnMuayeneKaydet.Enabled = false;
                btnMuayeneKaydet.Text = "✓ Muayene Kaydedildi";
                btnMuayeneKaydet.BackColor = BtnGray;
                ReceteButonDurumGuncelle();
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Bu randevu için zaten bir muayene kaydı bulunmaktadır.",
                    "Mükerrer Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Muayene kaydedilirken hata oluştu:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======================== İLAÇ ARAMA ========================

        private void txtIlacAra_TextChanged(object sender, EventArgs e)
        {
            string ara = txtIlacAra.Text.Trim();
            if (ara.Length < 2)
            {
                dgvIlacSonuc.DataSource = null;
                return;
            }

            try
            {
                DataTable dt = DatabaseManager.IlacArama(ara);
                dgvIlacSonuc.DataSource = dt;

                if (dt.Columns.Count > 0)
                {
                    dgvIlacSonuc.Columns["id"].Visible = false;
                    dgvIlacSonuc.Columns["ilac_adi"].HeaderText = "İlaç Adı";
                    dgvIlacSonuc.Columns["ilac_adi"].Width = 280;
                    if (dgvIlacSonuc.Columns.Contains("barkod_no"))
                    {
                        dgvIlacSonuc.Columns["barkod_no"].HeaderText = "Barkod";
                        dgvIlacSonuc.Columns["barkod_no"].Width = 150;
                    }
                }
            }
            catch { dgvIlacSonuc.DataSource = null; }
        }

        private void dgvIlacSonuc_SelectionChanged(object sender, EventArgs e)
        {
            pnlIlacDetay.Visible = dgvIlacSonuc.SelectedRows.Count > 0;
            OrtalaIcerik();
        }

        private void btnIlacEkle_Click(object sender, EventArgs e)
        {
            if (dgvIlacSonuc.SelectedRows.Count == 0) return;

            var row = dgvIlacSonuc.SelectedRows[0];
            int ilacId = Convert.ToInt32(row.Cells["id"].Value);
            string ilacAdi = row.Cells["ilac_adi"].Value.ToString();

            string dozaj = txtDozaj.Text.Trim();
            string kullanimSekli = txtKullanimSekli.Text.Trim();

            if (!int.TryParse(txtKutuSayisi.Text.Trim(), out int kutu) || kutu < 1)
            {
                MessageBox.Show("Geçerli bir kutu sayısı giriniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKutuSayisi.Focus();
                return;
            }

            int? kullanimSuresi = null;
            if (!string.IsNullOrWhiteSpace(txtKullanimSuresi.Text))
            {
                if (int.TryParse(txtKullanimSuresi.Text.Trim(), out int sure) && sure > 0)
                    kullanimSuresi = sure;
            }

            int rowIndex = dgvReceteListesi.Rows.Add(
                ilacId, ilacAdi, dozaj, kullanimSekli, kutu, kullanimSuresi);

            // Temizle
            txtDozaj.Clear();
            txtKullanimSekli.Clear();
            txtKutuSayisi.Clear();
            txtKullanimSuresi.Clear();
            txtIlacAra.Clear();
            dgvIlacSonuc.DataSource = null;
            pnlIlacDetay.Visible = false;

            ReceteButonDurumGuncelle();
        }

        private void ReceteButonDurumGuncelle()
        {
            bool ilacVar = dgvReceteListesi.Rows.Count > 0;

            if (!_muayeneKaydedildi)
            {
                btnReceteKaydet.Enabled = false;
                btnReceteKaydet.BackColor = BtnGray;
                lblReceteDurum.Text = "Önce muayeneyi kaydetmelisiniz.";
            }
            else if (!ilacVar)
            {
                btnReceteKaydet.Enabled = false;
                btnReceteKaydet.BackColor = BtnGray;
                lblReceteDurum.Text = "";
            }
            else
            {
                btnReceteKaydet.Enabled = true;
                btnReceteKaydet.BackColor = BtnPrimary;
                lblReceteDurum.Text = "";
            }
        }

        private void btnReceteKaydet_Click(object sender, EventArgs e)
        {
            if (!_muayeneKaydedildi)
            {
                MessageBox.Show("Lütfen önce muayeneyi kaydedin.",
                    "Eksik Adım", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TabSec(btnTabMuayene);
                return;
            }

            if (dgvReceteListesi.Rows.Count == 0)
            {
                MessageBox.Show("Reçeteye en az bir ilaç ekleyin.",
                    "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int receteId = DatabaseManager.ReceteKaydet(_muayeneId, _doktorId);

                foreach (DataGridViewRow row in dgvReceteListesi.Rows)
                {
                    if (row.IsNewRow) continue;

                    int ilacId = Convert.ToInt32(row.Cells["IlacID"].Value);
                    string dozaj = row.Cells["Dozaj"].Value?.ToString() ?? "";
                    string kullanimSekli = row.Cells["KullanimSekli"].Value?.ToString() ?? "";
                    int kutuSayisi = Convert.ToInt32(row.Cells["KutuSayisi"].Value);
                    int? kullanimSuresi = null;
                    if (row.Cells["KullanimSuresi"].Value != null &&
                        int.TryParse(row.Cells["KullanimSuresi"].Value.ToString(), out int sure))
                        kullanimSuresi = sure;

                    DatabaseManager.ReceteDetayEkle(receteId, ilacId, dozaj,
                        kullanimSekli, kutuSayisi, kullanimSuresi, _doktorId);
                }

                MessageBox.Show($"Reçete başarıyla kaydedildi.\nReçete Kodu: RN-{DateTime.Now:yyyyMMdd}-{_muayeneId:D6}",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgvReceteListesi.Rows.Clear();
                btnReceteKaydet.Enabled = false;
                btnReceteKaydet.BackColor = BtnGray;
                _onComplete?.Invoke();
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1644)
            {
                MessageBox.Show(ex.Message, "Stok Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Reçete kaydedilirken hata oluştu:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======================== YERLEŞİM ========================

        private void OrtalaIcerik()
        {
            if (pnlSol == null || pnlSag == null) return;

            int formW = ClientSize.Width;
            int formH = ClientSize.Height;
            int pad = 14;

            // Kapat butonu
            btnKapat.Left = formW - btnKapat.Width - 12;
            btnKapat.Top = 12;

            // Sol panel %35, sağ panel %65
            int sidebarW = (int)((formW - pad * 3) * 0.35);
            int sagW = formW - sidebarW - pad * 3;

            pnlSol.Location = new Point(pad, pad + 40);
            pnlSol.Size = new Size(sidebarW, formH - pad * 2 - 40);

            // Sol panel içi
            int solY = 0;

            // Hasta Bilgi
            int bilgiH = 320;
            pnlHastaBilgi.Location = new Point(0, solY);
            pnlHastaBilgi.Size = new Size(sidebarW, bilgiH);
            solY += bilgiH + pad;

            // Alerjiler - dinamik yükseklik
            int alerjiH = Math.Max(120, 50 + (pnlAlerjiler.Controls.Count - 1) * 58 + 14);
            pnlAlerjiler.Location = new Point(0, solY);
            pnlAlerjiler.Size = new Size(sidebarW, alerjiH);
            solY += alerjiH + pad;

            // Kronik - kalan alan
            int kronikH = pnlSol.Height - solY;
            if (kronikH < 120) kronikH = 120;
            pnlKronik.Location = new Point(0, solY);
            pnlKronik.Size = new Size(sidebarW, kronikH);

            // Sağ panel
            pnlSag.Location = new Point(pad * 2 + sidebarW, pad + 40);
            pnlSag.Size = new Size(sagW, formH - pad * 2 - 40);

            // Tab butonları
            int tabX = 0;
            btnTabMuayene.Location = new Point(tabX, 0);
            tabX += btnTabMuayene.Width + 6;
            btnTabRecete.Location = new Point(tabX, 0);
            tabX += btnTabRecete.Width + 6;
            btnTabGecmis.Location = new Point(tabX, 0);

            // Tab alt çizgisi
            Button aktif = btnTabMuayene.BackColor == TabActive ? btnTabMuayene :
                          btnTabRecete.BackColor == TabActive ? btnTabRecete : btnTabGecmis;
            lblTabCizgi.Location = new Point(aktif.Location.X, aktif.Height - 2);
            lblTabCizgi.Size = new Size(aktif.Width, 3);

            // Tab içerik
            int tabAlt = btnTabMuayene.Height + 8;
            pnlTabIcerik.Location = new Point(0, tabAlt);
            pnlTabIcerik.Size = new Size(sagW, pnlSag.Height - tabAlt);

            int mw = pnlTabIcerik.Width;
            int mh = pnlTabIcerik.Height;
            pnlMuayene.Size = new Size(mw, mh);
            pnlRecete.Size = new Size(mw, mh);
            pnlGecmis.Size = new Size(mw, mh);

            MuayeneLayout(mw, mh);
            ReceteLayout(mw, mh);
            GecmisLayout(mw, mh);
        }

        private void MuayeneLayout(int mw, int mh)
        {
            int gap = 8;
            int kartHeaderH = 42;
            int btnH = 60;

            var ctrls = pnlMuayene.Controls;
            int basY = 0;
            if (ctrls.Count >= 2)
            {
                ctrls[0].Location = new Point(0, basY);
                basY = ctrls[0].Bottom + 2;
                ctrls[1].Location = new Point(0, basY);
                basY = ctrls[1].Bottom + 14;
            }

            int fixedH = basY + kartHeaderH * 3 + gap * 3 + btnH + 4;
            int kalan = mh - fixedH;
            if (kalan < 90) kalan = 90;
            int eachH = kalan / 3;

            pnlSikayetKart.Location = new Point(0, basY);
            pnlSikayetKart.Size = new Size(mw, kartHeaderH + eachH);
            rtbSikayet.Location = new Point(10, kartHeaderH);
            rtbSikayet.Size = new Size(mw - 15, eachH - 6);
            basY = pnlSikayetKart.Bottom + gap;

            pnlBulgularKart.Location = new Point(0, basY);
            pnlBulgularKart.Size = new Size(mw, kartHeaderH + eachH);
            rtbBulgular.Location = new Point(10, kartHeaderH);
            rtbBulgular.Size = new Size(mw - 15, eachH - 6);
            basY = pnlBulgularKart.Bottom + gap;

            pnlTeshisKart.Location = new Point(0, basY);
            pnlTeshisKart.Size = new Size(mw, kartHeaderH + eachH);
            rtbTeshis.Location = new Point(10, kartHeaderH);
            rtbTeshis.Size = new Size(mw - 15, eachH - 6);
            basY = pnlTeshisKart.Bottom + gap;

            int btnW = Math.Min(420, mw - 30);
            btnMuayeneKaydet.Size = new Size(btnW, btnH);
            btnMuayeneKaydet.Location = new Point((mw - btnW) / 2, basY + 4);
        }

        private void ReceteLayout(int rw, int rh)
        {
            int gap = 8;
            int btnH = 56;

            int basY = 0;
            var lblBaslik = pnlRecete.Controls[0] as Label;
            if (lblBaslik != null)
            {
                lblBaslik.Location = new Point(0, basY);
                basY = lblBaslik.Bottom + 10;
            }

            int detayH = pnlIlacDetay.Visible ? 152 : 0;
            int ustH = Math.Min(280, rh - detayH - 200);
            if (!pnlIlacDetay.Visible) ustH = Math.Min(350, rh - 200);
            if (ustH < 140) ustH = 140;

            pnlReceteUst.Location = new Point(0, basY);
            pnlReceteUst.Size = new Size(rw, ustH);
            basY = pnlReceteUst.Bottom + gap;

            dgvIlacSonuc.Size = new Size(rw, ustH - 52);
            txtIlacAra.Width = rw - 60;

            if (pnlIlacDetay.Visible)
            {
                pnlIlacDetay.Location = new Point(0, basY);
                pnlIlacDetay.Size = new Size(rw, detayH);
                basY = pnlIlacDetay.Bottom + gap;
            }

            int listeBaslikH = 40;
            int listeGridH = rh - basY - listeBaslikH - btnH - gap * 3 - 10;
            if (listeGridH < 80) listeGridH = 80;

            pnlReceteListeKart.Location = new Point(0, basY);
            pnlReceteListeKart.Size = new Size(rw, listeBaslikH + listeGridH);
            basY = pnlReceteListeKart.Bottom + gap;

            dgvReceteListesi.Location = new Point(0, listeBaslikH);
            dgvReceteListesi.Size = new Size(rw, listeGridH);

            lblReceteDurum.Location = new Point(4, basY + 10);
            int btnW = Math.Min(340, rw - 30);
            btnReceteKaydet.Size = new Size(btnW, btnH);
            btnReceteKaydet.Location = new Point(rw - btnW, basY);
        }

        private void GecmisLayout(int gw, int gh)
        {
            int basY = 0;
            var ctrls = pnlGecmis.Controls;
            if (ctrls.Count >= 2)
            {
                ctrls[0].Location = new Point(0, basY);
                basY = ctrls[0].Bottom + 2;
                ctrls[1].Location = new Point(0, basY);
                basY = ctrls[1].Bottom + 14;
            }

            var kart = ctrls[ctrls.Count - 1] as Panel;
            if (kart != null)
            {
                kart.Location = new Point(0, basY);
                kart.Size = new Size(gw, gh - basY - 4);
                dgvGecmis.Dock = DockStyle.Fill;
            }
        }

        // ======================== YARDIMCI METODLAR ========================

        private static Panel PanelOlustur(Color back)
        {
            return new Panel
            {
                BackColor = back,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private static void GridStyle(DataGridView dgv)
        {
            var headerBg = Color.FromArgb(21, 26, 33);
            var headerFg = Color.FromArgb(148, 163, 184);
            var cellBg = Color.FromArgb(17, 21, 24);
            var cellFg = Color.FromArgb(226, 232, 240);
            var altRowBg = Color.FromArgb(22, 28, 34);
            var selBg = Color.FromArgb(37, 99, 235);
            var selFg = Color.White;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = headerBg,
                ForeColor = headerFg,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                SelectionBackColor = headerBg,
                SelectionForeColor = headerFg,
                Padding = new Padding(12, 0, 0, 0)
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = cellBg,
                ForeColor = cellFg,
                Font = new Font("Segoe UI", 10F),
                SelectionBackColor = selBg,
                SelectionForeColor = selFg,
                Padding = new Padding(12, 0, 0, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = altRowBg,
                ForeColor = cellFg,
                Font = new Font("Segoe UI", 10F),
                SelectionBackColor = selBg,
                SelectionForeColor = selFg,
                Padding = new Padding(12, 0, 0, 0)
            };

            dgv.GridColor = Color.FromArgb(30, 40, 52);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        }

        private static void Yuvarlat(Control control, int corner)
        {
            if (control.Width > 0 && control.Height > 0 && control.IsHandleCreated)
            {
                int d = corner * 2;
                IntPtr region = CreateRoundRectRgn(0, 0, control.Width + 1, control.Height + 1, d, d);
                SetWindowRgn(control.Handle, region, true);
            }
            else if (!control.IsHandleCreated)
            {
                control.HandleCreated += (s, e) =>
                {
                    int d = corner * 2;
                    IntPtr region = CreateRoundRectRgn(0, 0, control.Width + 1, control.Height + 1, d, d);
                    SetWindowRgn(control.Handle, region, true);
                };
            }
        }

        private static int YasHesapla(DateTime dogumTarihi)
        {
            var bugun = DateTime.Today;
            int yas = bugun.Year - dogumTarihi.Year;
            if (dogumTarihi.Date > bugun.AddYears(-yas))
                yas--;
            return yas;
        }

        private static string VkiKategori(double vki)
        {
            if (vki < 18.5) return "Zayıf";
            if (vki < 25.0) return "Normal";
            if (vki < 30.0) return "Fazla Kilolu";
            if (vki < 40.0) return "Obez";
            return "Morbid Obez";
        }

        private static Color VkiRenk(double vki)
        {
            if (vki < 18.5) return Color.FromArgb(59, 130, 246);   // mavi
            if (vki < 25.0) return Color.FromArgb(34, 197, 94);    // yeşil
            if (vki < 30.0) return Color.FromArgb(249, 115, 22);   // turuncu
            if (vki < 40.0) return Color.FromArgb(239, 68, 68);    // kırmızı
            return Color.FromArgb(168, 85, 247);                    // mor
        }
    }
}
