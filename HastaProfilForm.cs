using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Hastane_Uygulamasi
{
    public partial class HastaProfilForm : Form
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

        private static readonly Color PanelBg     = Color.FromArgb(26, 32, 40);
        private static readonly Color LabelFg     = Color.FromArgb(148, 163, 184);
        private static readonly Color InputBg     = Color.FromArgb(17, 21, 24);
        private static readonly Color InputFg     = Color.FromArgb(226, 232, 240);
        private static readonly Color HeaderFg    = Color.FromArgb(96, 165, 250);
        private static readonly Color BtnSaveBg   = Color.FromArgb(34, 197, 94);
        private static readonly Color BtnSaveHov  = Color.FromArgb(22, 163, 74);
        private static readonly Color BtnCloseBg  = Color.FromArgb(55, 65, 81);
        private static readonly Color BtnCloseHov = Color.FromArgb(75, 85, 99);
        private static readonly Color BmiNormal   = Color.FromArgb(34, 197, 94);
        private static readonly Color BmiWarning  = Color.FromArgb(249, 115, 22);
        private static readonly Color BmiDanger   = Color.FromArgb(239, 68, 68);
        private static readonly Color BmiInfo     = Color.FromArgb(59, 130, 246);
        private static readonly Color BmiExtreme  = Color.FromArgb(139, 92, 246);

        private const int LEFT_X = 25;
        private const int LEFT_W = 560;
        private const int RIGHT_X = 615;
        private const int RIGHT_W = 560;
        private const int CONTENT_TOTAL_W = RIGHT_X + RIGHT_W + 25;

        private Button btnKapat;
        private Button btnKaydet;
        private Button btnKapatAlt;

        private Panel pnlKimlik;
        private Panel pnlIletisim;
        private Panel pnlTibbi;
        private Panel pnlNotlar;

        private TextBox txtTcNo, txtAd, txtSoyad, txtCinsiyet, txtDogumTarihi, txtYas, txtKayitTarihi;
        private TextBox txtTelefon, txtYakinTel, txtEposta;
        private ComboBox cmbSehir, cmbIlce;
        private RichTextBox rtbAdres;
        private ComboBox cmbKanGrubu;
        private TextBox txtBoy, txtKilo;
        private Label lblBmi;
        private RichTextBox rtbNotlar;

        private readonly int _hastaId;
        private string _hastaAdSoyad;
        private bool _tibbiDegisimIhmal;
        private Dictionary<string, object> _orijinalDegerler;

        public HastaProfilForm(int hastaId)
        {
            InitializeComponent();
            _hastaId = hastaId;

            KapatButonuYarat();
            PanelleriYarat();
            AltButonlariYarat();

            MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
                }
            };
        }

        private void KapatButonuYarat()
        {
            btnKapat = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(239, 68, 68),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(38, 38),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => Close();
            btnKapat.MouseEnter += (s, e) => btnKapat.BackColor = Color.FromArgb(220, 38, 38);
            btnKapat.MouseLeave += (s, e) => btnKapat.BackColor = Color.FromArgb(239, 68, 68);
            btnKapat.HandleCreated += (s, e) => ApplyRoundedRegion(btnKapat, 16);
            Controls.Add(btnKapat);
        }

        private void PanelleriYarat()
        {
            KimlikPaneliYarat();
            IletisimPaneliYarat();
            TibbiPaneliYarat();
            NotlarPaneliYarat();
        }

        private void KimlikPaneliYarat()
        {
            pnlKimlik = PanelOlustur();
            Controls.Add(pnlKimlik);

            var lbl = BaslikLabel("KİMLİK BİLGİLERİ", 14, 16);
            pnlKimlik.Controls.Add(lbl);

            int y = 44;
            txtTcNo      = ReadOnlyText("TC Kimlik No", y, pnlKimlik);       y += 58;
            txtAd        = ReadOnlyText("Ad", y, pnlKimlik);                 y += 58;
            txtSoyad     = ReadOnlyText("Soyad", y, pnlKimlik);              y += 58;
            txtCinsiyet  = ReadOnlyText("Cinsiyet", y, pnlKimlik);           y += 58;

            var lblDt = IcerikLabel("Doğum Tarihi", y);
            pnlKimlik.Controls.Add(lblDt);
            txtDogumTarihi = InputBox(y + 20, 340);
            txtDogumTarihi.ReadOnly = true;
            txtDogumTarihi.TabStop = false;
            pnlKimlik.Controls.Add(txtDogumTarihi);

            txtYas = new TextBox
            {
                Location = new Point(370, y + 20),
                Size = new Size(155, 32),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = BmiInfo,
                BackColor = InputBg,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                TabStop = false,
                TextAlign = HorizontalAlignment.Center
            };
            pnlKimlik.Controls.Add(txtYas);
            y += 58;

            txtKayitTarihi = ReadOnlyText("Kayıt Tarihi", y, pnlKimlik);
        }

        private TextBox ReadOnlyText(string etiket, int y, Panel panel)
        {
            var lbl = IcerikLabel(etiket, y);
            panel.Controls.Add(lbl);
            var tb = InputBox(y + 20, LEFT_W - 24);
            tb.ReadOnly = true;
            tb.TabStop = false;
            panel.Controls.Add(tb);
            return tb;
        }

        private void IletisimPaneliYarat()
        {
            pnlIletisim = PanelOlustur();
            Controls.Add(pnlIletisim);

            var lbl = BaslikLabel("İLETİŞİM BİLGİLERİ", 14, 16);
            pnlIletisim.Controls.Add(lbl);

            int y = 44;

            txtTelefon = DuzenlenebilirText("Telefon *", y, pnlIletisim);
            txtTelefon.KeyPress += SadeceRakamVeTelefon;
            y += 58;

            txtYakinTel = DuzenlenebilirText("Yakın Telefonu", y, pnlIletisim);
            txtYakinTel.KeyPress += SadeceRakamVeTelefon;
            y += 58;

            txtEposta = DuzenlenebilirText("E-posta", y, pnlIletisim);
            y += 58;

            var lblSehir = IcerikLabel("İl *", y);
            pnlIletisim.Controls.Add(lblSehir);
            cmbSehir = ComboOlustur(y + 20, LEFT_W - 24);
            cmbSehir.SelectedIndexChanged += cmbSehir_SelectedIndexChanged;
            pnlIletisim.Controls.Add(cmbSehir);
            y += 58;

            var lblIlce = IcerikLabel("İlçe *", y);
            pnlIletisim.Controls.Add(lblIlce);
            cmbIlce = ComboOlustur(y + 20, LEFT_W - 24);
            pnlIletisim.Controls.Add(cmbIlce);
            y += 64;

            var lblAdres = IcerikLabel("Açık Adres", y);
            pnlIletisim.Controls.Add(lblAdres);
            rtbAdres = new RichTextBox
            {
                Location = new Point(14, y + 20),
                Size = new Size(LEFT_W - 24, 90),
                Font = new Font("Segoe UI", 12F),
                ForeColor = InputFg,
                BackColor = InputBg,
                BorderStyle = BorderStyle.None,
                MaxLength = 255
            };
            pnlIletisim.Controls.Add(rtbAdres);
        }

        private TextBox DuzenlenebilirText(string etiket, int y, Panel panel)
        {
            var lbl = IcerikLabel(etiket, y);
            panel.Controls.Add(lbl);
            var tb = InputBox(y + 20, LEFT_W - 24);
            panel.Controls.Add(tb);
            return tb;
        }

        private static void SadeceRakamVeTelefon(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '+' && e.KeyChar != '-' && e.KeyChar != ' ' &&
                e.KeyChar != '(' && e.KeyChar != ')')
                e.Handled = true;
        }

        private void TibbiPaneliYarat()
        {
            pnlTibbi = PanelOlustur();
            Controls.Add(pnlTibbi);

            var lbl = BaslikLabel("TIBBİ & FİZİKSEL BİLGİLER", 14, 16);
            pnlTibbi.Controls.Add(lbl);

            int y = 44;

            var lblKg = IcerikLabel("Kan Grubu", y);
            pnlTibbi.Controls.Add(lblKg);
            cmbKanGrubu = ComboOlustur(y + 20, RIGHT_W - 24);
            cmbKanGrubu.Items.AddRange(new[] {
                "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-"
            });
            pnlTibbi.Controls.Add(cmbKanGrubu);
            y += 58;

            var lblBoy = IcerikLabel("Boy (cm)", y);
            pnlTibbi.Controls.Add(lblBoy);
            txtBoy = InputBox(y + 20, 160);
            txtBoy.MaxLength = 5;
            txtBoy.KeyPress += SadeceRakamVeNokta;
            txtBoy.TextChanged += TibbiDegerDegisti;
            pnlTibbi.Controls.Add(txtBoy);
            y += 58;

            var lblKilo = IcerikLabel("Kilo (kg)", y);
            pnlTibbi.Controls.Add(lblKilo);
            txtKilo = InputBox(y + 20, 160);
            txtKilo.MaxLength = 3;
            txtKilo.KeyPress += SadeceRakam;
            txtKilo.TextChanged += TibbiDegerDegisti;
            pnlTibbi.Controls.Add(txtKilo);

            lblBmi = new Label
            {
                Location = new Point(190, y + 20),
                Size = new Size(345, 32),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = LabelFg,
                BackColor = Color.Transparent,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlTibbi.Controls.Add(lblBmi);
        }

        private static void SadeceRakam(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private static void SadeceRakamVeNokta(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.' && e.KeyChar != ',')
                e.Handled = true;
        }

        private void NotlarPaneliYarat()
        {
            pnlNotlar = PanelOlustur();
            Controls.Add(pnlNotlar);

            var lbl = BaslikLabel("HASTA NOTLARI / UYARILAR", 14, 16);
            pnlNotlar.Controls.Add(lbl);

            rtbNotlar = new RichTextBox
            {
                Location = new Point(14, 44),
                Font = new Font("Segoe UI", 14F),
                ForeColor = InputFg,
                BackColor = InputBg,
                BorderStyle = BorderStyle.None
            };
            pnlNotlar.Controls.Add(rtbNotlar);
        }

        private void AltButonlariYarat()
        {
            btnKaydet = new Button
            {
                Text = "Değişiklikleri Kaydet",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = BtnSaveBg,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(240, 46),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += btnKaydet_Click;
            btnKaydet.MouseEnter += (s, e) => btnKaydet.BackColor = BtnSaveHov;
            btnKaydet.MouseLeave += (s, e) => btnKaydet.BackColor = BtnSaveBg;
            btnKaydet.HandleCreated += (s, e) => ApplyRoundedRegion(btnKaydet, CORNER);
            Controls.Add(btnKaydet);

            btnKapatAlt = new Button
            {
                Text = "Kapat",
                Font = new Font("Segoe UI", 14F),
                ForeColor = Color.FromArgb(226, 232, 240),
                BackColor = BtnCloseBg,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(120, 46),
                Cursor = Cursors.Hand
            };
            btnKapatAlt.FlatAppearance.BorderSize = 0;
            btnKapatAlt.Click += (s, e) => Close();
            btnKapatAlt.MouseEnter += (s, e) => btnKapatAlt.BackColor = BtnCloseHov;
            btnKapatAlt.MouseLeave += (s, e) => btnKapatAlt.BackColor = BtnCloseBg;
            btnKapatAlt.HandleCreated += (s, e) => ApplyRoundedRegion(btnKapatAlt, CORNER);
            Controls.Add(btnKapatAlt);
        }

        private Panel PanelOlustur()
        {
            return new Panel
            {
                BackColor = PanelBg,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private Label BaslikLabel(string metin, int x, int y)
        {
            return new Label
            {
                Text = metin,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = HeaderFg,
                BackColor = Color.Transparent
            };
        }

        private Label IcerikLabel(string metin, int y)
        {
            return new Label
            {
                Text = metin,
                Location = new Point(14, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 11F),
                ForeColor = LabelFg,
                BackColor = Color.Transparent
            };
        }

        private TextBox InputBox(int y, int w)
        {
            return new TextBox
            {
                Location = new Point(14, y),
                Size = new Size(w, 32),
                Font = new Font("Segoe UI", 13F),
                ForeColor = InputFg,
                BackColor = InputBg,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private ComboBox ComboOlustur(int y, int w)
        {
            return new ComboBox
            {
                Location = new Point(14, y),
                Size = new Size(w, 32),
                Font = new Font("Segoe UI", 13F),
                ForeColor = InputFg,
                BackColor = InputBg,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
        }

        private void HastaProfilForm_Load(object sender, EventArgs e)
        {
            KanGrubuDoldur();
            SehirleriYukle();
            VerileriYukle();
            OrtalaIcerik();
        }

        private void HastaProfilForm_Resize(object sender, EventArgs e)
        {
            OrtalaIcerik();
        }

        private void OrtalaIcerik()
        {
            if (pnlKimlik == null) return;

            int formW = ClientSize.Width;
            int offsetX = (formW - CONTENT_TOTAL_W) / 2;
            if (offsetX < 10) offsetX = 10;

            lblBaslik.Left = LEFT_X + offsetX;
            btnKapat.Left = formW - btnKapat.Width - 12;
            btnKapat.Top = 12;

            int sagPanelX = RIGHT_X + offsetX;

            // Sol kolon
            pnlKimlik.Location   = new Point(LEFT_X + offsetX, 75);
            pnlKimlik.Size       = new Size(LEFT_W, 400);

            pnlIletisim.Location = new Point(LEFT_X + offsetX, 490);
            pnlIletisim.Size     = new Size(LEFT_W, 455);

            // Sag kolon
            pnlTibbi.Location    = new Point(sagPanelX, 75);
            pnlTibbi.Size        = new Size(RIGHT_W, 260);

            // Notlar alt kenari = Iletisim alt kenari
            int altKenar = pnlIletisim.Top + pnlIletisim.Height;  // 490 + 455 = 945
            pnlNotlar.Location   = new Point(sagPanelX, pnlTibbi.Bottom + 20);
            pnlNotlar.Size       = new Size(RIGHT_W, altKenar - pnlNotlar.Top);

            rtbNotlar.Size = new Size(RIGHT_W - 24, pnlNotlar.Height - 60);

            // Alt butonlar
            int altY = altKenar + 20;
            btnKaydet.Location = new Point(
                sagPanelX + RIGHT_W - btnKaydet.Width - btnKapatAlt.Width - 20, altY);
            btnKapatAlt.Location = new Point(btnKaydet.Right + 10, altY);
        }

        private void VerileriYukle()
        {
            try
            {
                DataTable dt = DatabaseManager.HastaProfilGetir(_hastaId);
                if (dt.Rows.Count == 0) return;

                DataRow row = dt.Rows[0];

                _hastaAdSoyad = $"{row["ad"]} {row["soyad"]}";
                lblBaslik.Text = $"Hasta Profili - {_hastaAdSoyad}";

                txtTcNo.Text     = row["tc_no"].ToString();
                txtAd.Text       = row["ad"].ToString();
                txtSoyad.Text    = row["soyad"].ToString();
                txtCinsiyet.Text = row["cinsiyet"].ToString();

                DateTime dogum = Convert.ToDateTime(row["dogum_tarihi"]);
                txtDogumTarihi.Text = dogum.ToString("dd.MM.yyyy");
                txtYas.Text = YasHesapla(dogum);

                txtKayitTarihi.Text = Convert.ToDateTime(row["kayit_tarihi"]).ToString("dd.MM.yyyy HH:mm");

                txtTelefon.Text  = row["telefon"].ToString();
                txtYakinTel.Text = row["yakin_tel"] == DBNull.Value ? "" : row["yakin_tel"].ToString();
                txtEposta.Text   = row["eposta"] == DBNull.Value ? "" : row["eposta"].ToString();
                rtbAdres.Text    = row["adres"] == DBNull.Value ? "" : row["adres"].ToString();

                int sehirId = Convert.ToInt32(row["sehir_id"]);
                int ilceId  = Convert.ToInt32(row["ilce_id"]);
                cmbSehir.SelectedValue = sehirId;
                cmbIlce.SelectedValue = ilceId;

                string kan = row["kan_grubu"] == DBNull.Value ? "" : row["kan_grubu"].ToString();
                cmbKanGrubu.SelectedIndex = string.IsNullOrEmpty(kan) ? -1 : cmbKanGrubu.FindStringExact(kan);

                _tibbiDegisimIhmal = true;
                txtBoy.Text  = row["boy"] == DBNull.Value ? "" : ((int)(Convert.ToDecimal(row["boy"]) * 100)).ToString();
                txtKilo.Text = row["kilo"] == DBNull.Value ? "" : row["kilo"].ToString();
                _tibbiDegisimIhmal = false;
                BmiGuncelle();

                _orijinalDegerler = new Dictionary<string, object>
                {
                    ["kan_grubu"]     = row["kan_grubu"] == DBNull.Value ? null : row["kan_grubu"].ToString(),
                    ["boy"]           = row["boy"] == DBNull.Value ? (object)null : row["boy"],
                    ["kilo"]          = row["kilo"] == DBNull.Value ? (object)null : row["kilo"],
                    ["telefon"]       = row["telefon"].ToString(),
                    ["yakin_tel"]     = row["yakin_tel"] == DBNull.Value ? null : row["yakin_tel"].ToString(),
                    ["eposta"]        = row["eposta"] == DBNull.Value ? null : row["eposta"].ToString(),
                    ["adres"]         = row["adres"] == DBNull.Value ? null : row["adres"].ToString(),
                    ["ilce_id"]       = Convert.ToInt32(row["ilce_id"]),
                    ["hasta_notlari"] = row["hasta_notlari"] == DBNull.Value ? null : row["hasta_notlari"].ToString(),
                };

                rtbNotlar.Text = row["hasta_notlari"] == DBNull.Value ? "" : row["hasta_notlari"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Profil bilgileri yüklenirken bir hata oluştu:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KanGrubuDoldur()
        {
            cmbKanGrubu.Items.Clear();
            cmbKanGrubu.Items.AddRange(new[] {
                "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-"
            });
        }

        private void SehirleriYukle()
        {
            try
            {
                DataTable dt = DatabaseManager.SehirListesi();
                cmbSehir.DataSource = dt;
                cmbSehir.DisplayMember = "sehir_ad";
                cmbSehir.ValueMember = "id";
                cmbSehir.SelectedIndex = -1;
            }
            catch
            {
                cmbSehir.DataSource = null;
            }
        }

        private void cmbSehir_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSehir.SelectedIndex == -1 || !(cmbSehir.SelectedItem is DataRowView drv))
            {
                cmbIlce.DataSource = null;
                return;
            }

            int sehirId = Convert.ToInt32(drv["id"]);
            try
            {
                DataTable dt = DatabaseManager.IlceListesi(sehirId);
                cmbIlce.DataSource = dt;
                cmbIlce.DisplayMember = "ilce_ad";
                cmbIlce.ValueMember = "id";
                cmbIlce.SelectedIndex = -1;
            }
            catch
            {
                cmbIlce.DataSource = null;
            }
        }

        private void TibbiDegerDegisti(object sender, EventArgs e)
        {
            if (_tibbiDegisimIhmal) return;
            BmiGuncelle();
        }

        private void BmiGuncelle()
        {
            bool boyVar = decimal.TryParse(txtBoy.Text.Replace('.', ','), out decimal boy)
                          && boy >= 30 && boy <= 280;
            bool kiloVar = int.TryParse(txtKilo.Text, out int kilo)
                           && kilo >= 1 && kilo <= 500;

            if (!boyVar || !kiloVar)
            {
                lblBmi.Text = "";
                return;
            }

            decimal boyMetre = boy / 100m;
            decimal bmi = kilo / (boyMetre * boyMetre);

            string kategori;
            Color renk;
            if (bmi < 18.5m)       { kategori = "Zayıf";          renk = BmiInfo; }
            else if (bmi < 25m)    { kategori = "Normal";         renk = BmiNormal; }
            else if (bmi < 30m)    { kategori = "Fazla Kilolu";   renk = BmiWarning; }
            else if (bmi < 40m)    { kategori = "Obez";           renk = BmiDanger; }
            else                   { kategori = "Morbid Obez";    renk = BmiExtreme; }

            lblBmi.Text = $"VKİ (BMI): {bmi:F1} — {kategori}";
            lblBmi.ForeColor = renk;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (!FormuDogrula())
                return;

            if (_orijinalDegerler == null)
            {
                MessageBox.Show("Orijinal hasta verileri yüklenemedi. Lütfen formu kapatıp tekrar açın.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!DatabaseManager.BaglantiyiTestEt())
            {
                MessageBox.Show("Sunucuya bağlanılamadı.",
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string kanGrubu = cmbKanGrubu.SelectedIndex >= 0
                    ? cmbKanGrubu.SelectedItem.ToString() : null;

                decimal? boyCm = string.IsNullOrWhiteSpace(txtBoy.Text)
                    ? (decimal?)null : decimal.Parse(txtBoy.Text.Replace('.', ','));
                decimal? boy = boyCm.HasValue ? boyCm.Value / 100m : (decimal?)null;
                int? kilo = string.IsNullOrWhiteSpace(txtKilo.Text)
                    ? (int?)null : int.Parse(txtKilo.Text);

                string telefon = txtTelefon.Text.Trim();
                string yakinTel = txtYakinTel.Text.Trim();
                string eposta = txtEposta.Text.Trim();
                string adres = rtbAdres.Text.Trim();
                int ilceId = cmbIlce.SelectedIndex >= 0 && cmbIlce.SelectedItem is DataRowView drv
                    ? Convert.ToInt32(drv["id"]) : 0;
                string hastaNotlari = rtbNotlar.Text.Trim();

                var yeniDegerler = new Dictionary<string, object>
                {
                    ["kan_grubu"]     = (object)kanGrubu,
                    ["boy"]           = (object)boy,
                    ["kilo"]          = (object)kilo,
                    ["telefon"]       = telefon,
                    ["yakin_tel"]     = string.IsNullOrWhiteSpace(yakinTel) ? null : yakinTel,
                    ["eposta"]        = string.IsNullOrWhiteSpace(eposta) ? null : eposta,
                    ["adres"]         = string.IsNullOrWhiteSpace(adres) ? null : adres,
                    ["ilce_id"]       = ilceId,
                    ["hasta_notlari"] = string.IsNullOrWhiteSpace(hastaNotlari) ? null : hastaNotlari,
                };

                var degisenAlanlar = new Dictionary<string, object>();
                var eskiAlanDegerleri = new Dictionary<string, object>();
                bool telefonDegisti = false;

                foreach (var kv in yeniDegerler)
                {
                    object eski;
                    if (!_orijinalDegerler.TryGetValue(kv.Key, out eski))
                        eski = null;

                    if (!DegerlerEsit(eski, kv.Value))
                    {
                        degisenAlanlar[kv.Key] = kv.Value;
                        eskiAlanDegerleri[kv.Key] = eski;
                        if (kv.Key == "telefon")
                            telefonDegisti = true;
                    }
                }

                if (degisenAlanlar.Count == 0)
                {
                    MessageBox.Show("Herhangi bir değişiklik yapılmadı.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string eskiJson = AlanlarToJson(eskiAlanDegerleri);
                string yeniJson = AlanlarToJson(degisenAlanlar);

                bool basarili = DatabaseManager.HastaProfilGuncelle(_hastaId,
                    degisenAlanlar, eskiJson, yeniJson,
                    telefon, telefonDegisti,
                    AktifKullanici.Id, out string hataMesaji);

                if (basarili)
                {
                    MessageBox.Show("Hasta profili başarıyla güncellendi.",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    string mesaj = string.IsNullOrEmpty(hataMesaji)
                        ? "Güncelleme sırasında bilinmeyen bir hata oluştu."
                        : $"Güncelleme başarısız:\n\n{hataMesaji}";

                    MessageBox.Show(mesaj, "Güncelleme Başarısız",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Beklenmeyen bir hata oluştu:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool FormuDogrula()
        {
            if (string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                HataGoster("Telefon numarası zorunludur.", txtTelefon);
                return false;
            }

            if (cmbSehir.SelectedIndex == -1)
            {
                HataGoster("İl seçimi zorunludur.", cmbSehir);
                return false;
            }

            if (cmbIlce.SelectedIndex == -1)
            {
                HataGoster("İlçe seçimi zorunludur.", cmbIlce);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtBoy.Text))
            {
                if (!decimal.TryParse(txtBoy.Text.Replace('.', ','), out decimal boy) || boy < 30 || boy > 280)
                {
                    HataGoster("Geçerli bir boy değeri giriniz (örn: 175).", txtBoy);
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(txtKilo.Text))
            {
                if (!int.TryParse(txtKilo.Text, out int kilo) || kilo < 1 || kilo > 500)
                {
                    HataGoster("Geçerli bir kilo değeri giriniz (örn: 70).", txtKilo);
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(txtEposta.Text))
            {
                try
                {
                    var addr = new System.Net.Mail.MailAddress(txtEposta.Text.Trim());
                }
                catch
                {
                    HataGoster("Geçerli bir e-posta adresi giriniz.", txtEposta);
                    return false;
                }
            }

            return true;
        }

        private static void HataGoster(string mesaj, Control odak)
        {
            MessageBox.Show(mesaj, "Eksik / Hatalı Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            odak.Focus();
            if (odak is TextBox tb)
                tb.SelectAll();
        }

        private static string YasHesapla(DateTime dogumTarihi)
        {
            var bugun = DateTime.Today;
            int yas = bugun.Year - dogumTarihi.Year;
            if (dogumTarihi.Date > bugun.AddYears(-yas))
                yas--;
            return $"{yas} Yaşında";
        }

        private static void ApplyRoundedRegion(Control control, int corner)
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

        private static bool DegerlerEsit(object a, object b)
        {
            if (a == null && b == null) return true;
            if (a == null || b == null) return false;
            if (a is decimal da && b is decimal db) return da == db;
            if (a is int ia && b is int ib) return ia == ib;
            return a.ToString() == b.ToString();
        }

        private static string AlanlarToJson(Dictionary<string, object> alanlar)
        {
            var sb = new System.Text.StringBuilder("{");
            bool ilk = true;
            foreach (var kv in alanlar)
            {
                if (!ilk) sb.Append(',');
                sb.Append('"').Append(kv.Key).Append("\":");
                sb.Append(DegerToJson(kv.Value));
                ilk = false;
            }
            sb.Append('}');
            return sb.ToString();
        }

        private static string DegerToJson(object deger)
        {
            if (deger == null || deger == DBNull.Value) return "null";
            if (deger is string s)
            {
                string esc = s.Replace("\\", "\\\\").Replace("\"", "\\\"");
                return "\"" + esc + "\"";
            }
            if (deger is decimal d)
                return d.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (deger is int i) return i.ToString();
            if (deger is long l) return l.ToString();
            if (deger is double dd)
                return dd.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return "\"" + deger.ToString().Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        }
    }
}
