using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Hastane_Uygulamasi
{
    public partial class RandevuYonetimi : Form
    {
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("user32.dll")]
        private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

        private const int CORNER = 12;

        // --- Renkler ---
        private static readonly Color BgDark     = Color.FromArgb(21, 26, 33);
        private static readonly Color BgInput    = Color.FromArgb(17, 21, 24);
        private static readonly Color FgLabel    = Color.FromArgb(148, 163, 184);
        private static readonly Color FgText     = Color.FromArgb(226, 232, 240);
        private static readonly Color BtnBlue    = Color.FromArgb(59, 130, 246);
        private static readonly Color BtnBlueHov = Color.FromArgb(37, 99, 235);
        private static readonly Color BtnGray    = Color.FromArgb(55, 65, 81);
        private static readonly Color BtnGrayHov = Color.FromArgb(75, 85, 99);
        private static readonly Color BtnRed     = Color.FromArgb(239, 68, 68);
        private static readonly Color BtnRedHov  = Color.FromArgb(220, 38, 38);
        private static readonly Color DurumBekliyor    = Color.FromArgb(249, 115, 22);
        private static readonly Color DurumOnaylandi   = Color.FromArgb(34, 197, 94);
        private static readonly Color DurumIptal       = Color.FromArgb(239, 68, 68);
        private static readonly Color DurumTamamlandi  = Color.FromArgb(59, 130, 246);

        // --- Kontroller ---
        private Label lblFiltreBaslik, lblPoliklinik, lblDoktor, lblDurum, lblBaslangic, lblBitis;
        private Label lblDoktorBilgi;
        private DateTimePicker dtpBaslangic, dtpBitis;
        private ComboBox cmbPoliklinik, cmbDoktor, cmbDurum;
        private Button btnFiltrele, btnSifirla;
        private DataGridView dgvRandevular;
        private Button btnIptalEt, btnOnayla, btnHastaProfil;
        private Panel pnlFiltre, pnlButonlar;

        private int _seciliRandevuId;
        private int _seciliHastaId;
        private readonly bool _isDoktor;

        public RandevuYonetimi()
        {
            InitializeComponent();
            _isDoktor = AktifKullanici.Rol == "Doktor";
            FiltrePaneliniYarat();
            DataGridViewYarat();
            ButonPaneliniYarat();
        }

        private void RandevuYonetimi_Load(object sender, EventArgs e)
        {
            PoliklinikleriYukle();
            DurumlariYukle();
            TabloyuYukle();
            OrtalaIcerik();
        }

        private void RandevuYonetimi_Resize(object sender, EventArgs e)
        {
            OrtalaIcerik();
        }

        // ======================== FİLTRE PANELİ ========================

        private void FiltrePaneliniYarat()
        {
            pnlFiltre = new Panel
            {
                BackColor = BgDark,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(pnlFiltre);

            lblFiltreBaslik = new Label
            {
                Text = "Filtreleme",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 22)
            };
            pnlFiltre.Controls.Add(lblFiltreBaslik);

            lblBaslangic = FiltreLabel("Başlangıç", 20, 60);
            pnlFiltre.Controls.Add(lblBaslangic);

            dtpBaslangic = new DateTimePicker
            {
                Location = new Point(20, 84),
                Size = new Size(170, 30),
                Font = new Font("Segoe UI", 11F),
                Format = DateTimePickerFormat.Short,
                BackColor = BgInput,
                ForeColor = FgText
            };
            dtpBaslangic.Value = DateTime.Today.AddDays(-7);
            pnlFiltre.Controls.Add(dtpBaslangic);

            lblBitis = FiltreLabel("Bitiş", 210, 60);
            pnlFiltre.Controls.Add(lblBitis);

            dtpBitis = new DateTimePicker
            {
                Location = new Point(210, 84),
                Size = new Size(170, 30),
                Font = new Font("Segoe UI", 11F),
                Format = DateTimePickerFormat.Short,
                BackColor = BgInput,
                ForeColor = FgText
            };
            dtpBitis.Value = DateTime.Today.AddDays(30);
            pnlFiltre.Controls.Add(dtpBitis);

            lblPoliklinik = FiltreLabel("Poliklinik", 400, 60);
            pnlFiltre.Controls.Add(lblPoliklinik);

            cmbPoliklinik = FiltreCombo(400, 84, 200);
            cmbPoliklinik.SelectedIndexChanged += cmbPoliklinik_SelectedIndexChanged;
            pnlFiltre.Controls.Add(cmbPoliklinik);

            lblDoktor = FiltreLabel("Doktor", 620, 60);
            pnlFiltre.Controls.Add(lblDoktor);

            cmbDoktor = FiltreCombo(620, 84, 200);
            pnlFiltre.Controls.Add(cmbDoktor);

            lblDurum = FiltreLabel("Durum", 840, 60);
            pnlFiltre.Controls.Add(lblDurum);

            cmbDurum = FiltreCombo(840, 84, 140);
            pnlFiltre.Controls.Add(cmbDurum);

            btnSifirla = new Button
            {
                Text = "Sıfırla",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(226, 232, 240),
                BackColor = BtnGray,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(100, 38),
                Location = new Point(1000, 82),
                Cursor = Cursors.Hand
            };
            btnSifirla.FlatAppearance.BorderSize = 0;
            btnSifirla.Click += btnSifirla_Click;
            btnSifirla.MouseEnter += (s, ev) => btnSifirla.BackColor = BtnGrayHov;
            btnSifirla.MouseLeave += (s, ev) => btnSifirla.BackColor = BtnGray;
            btnSifirla.HandleCreated += (s, ev) => Yuvarlat(btnSifirla);
            pnlFiltre.Controls.Add(btnSifirla);

            btnFiltrele = new Button
            {
                Text = "Filtrele",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = BtnBlue,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(100, 38),
                Location = new Point(1110, 82),
                Cursor = Cursors.Hand
            };
            btnFiltrele.FlatAppearance.BorderSize = 0;
            btnFiltrele.Click += btnFiltrele_Click;
            btnFiltrele.MouseEnter += (s, ev) => btnFiltrele.BackColor = BtnBlueHov;
            btnFiltrele.MouseLeave += (s, ev) => btnFiltrele.BackColor = BtnBlue;
            btnFiltrele.HandleCreated += (s, ev) => Yuvarlat(btnFiltrele);
            pnlFiltre.Controls.Add(btnFiltrele);

            if (_isDoktor)
            {
                lblPoliklinik.Visible = false;
                cmbPoliklinik.Visible = false;
                lblDoktor.Visible = false;
                cmbDoktor.Visible = false;

                lblDoktorBilgi = new Label
                {
                    Text = $"Doktor: Dr. {AktifKullanici.AdSoyad}",
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    AutoSize = true,
                    Location = new Point(400, 84)
                };
                pnlFiltre.Controls.Add(lblDoktorBilgi);
            }
        }

        private static Label FiltreLabel(string metin, int x, int y)
        {
            return new Label
            {
                Text = metin,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = FgLabel,
                BackColor = Color.Transparent
            };
        }

        private static ComboBox FiltreCombo(int x, int y, int w)
        {
            return new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 30),
                Font = new Font("Segoe UI", 11F),
                ForeColor = FgText,
                BackColor = BgInput,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
        }

        // ======================== DATA GRID VIEW ========================

        private void DataGridViewYarat()
        {
            dgvRandevular = new DataGridView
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

            var headerBg = Color.FromArgb(21, 26, 33);
            var headerFg = Color.FromArgb(148, 163, 184);
            var cellBg = Color.FromArgb(17, 21, 24);
            var cellFg = Color.FromArgb(226, 232, 240);
            var altRowBg = Color.FromArgb(22, 28, 34);
            var selBg = Color.FromArgb(37, 99, 235);
            var selFg = Color.White;

            dgvRandevular.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = headerBg,
                ForeColor = headerFg,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                SelectionBackColor = headerBg,
                SelectionForeColor = headerFg,
                Padding = new Padding(12, 0, 0, 0)
            };
            dgvRandevular.ColumnHeadersHeight = 42;

            dgvRandevular.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = cellBg,
                ForeColor = cellFg,
                Font = new Font("Segoe UI", 10F),
                SelectionBackColor = selBg,
                SelectionForeColor = selFg,
                Padding = new Padding(12, 0, 0, 0)
            };

            dgvRandevular.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = altRowBg,
                ForeColor = cellFg,
                Font = new Font("Segoe UI", 10F),
                SelectionBackColor = selBg,
                SelectionForeColor = selFg,
                Padding = new Padding(12, 0, 0, 0)
            };

            dgvRandevular.RowTemplate.Height = 38;
            dgvRandevular.GridColor = Color.FromArgb(30, 40, 52);
            dgvRandevular.CellFormatting += dgvRandevular_CellFormatting;
            dgvRandevular.SelectionChanged += dgvRandevular_SelectionChanged;
            dgvRandevular.CellDoubleClick += dgvRandevular_CellDoubleClick;

            Controls.Add(dgvRandevular);
        }

        // ======================== BUTON PANELİ ========================

        private void ButonPaneliniYarat()
        {
            pnlButonlar = new Panel
            {
                BackColor = Color.Transparent
            };
            Controls.Add(pnlButonlar);

            btnIptalEt = new Button
            {
                Text = "İptal Et",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = BtnRed,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(180, 46),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnIptalEt.FlatAppearance.BorderSize = 0;
            btnIptalEt.Click += btnIptalEt_Click;
            btnIptalEt.MouseEnter += (s, e) => btnIptalEt.BackColor = BtnRedHov;
            btnIptalEt.MouseLeave += (s, e) => btnIptalEt.BackColor = BtnRed;
            btnIptalEt.HandleCreated += (s, e) => Yuvarlat(btnIptalEt);
            pnlButonlar.Controls.Add(btnIptalEt);

            btnOnayla = new Button
            {
                Text = "Onayla",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(34, 197, 94),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(180, 46),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnOnayla.FlatAppearance.BorderSize = 0;
            btnOnayla.Click += btnOnayla_Click;
            btnOnayla.MouseEnter += (s, e) => btnOnayla.BackColor = Color.FromArgb(22, 163, 74);
            btnOnayla.MouseLeave += (s, e) => btnOnayla.BackColor = Color.FromArgb(34, 197, 94);
            btnOnayla.HandleCreated += (s, e) => Yuvarlat(btnOnayla);
            pnlButonlar.Controls.Add(btnOnayla);

            btnHastaProfil = new Button
            {
                Text = "Hasta Profili",
                Font = new Font("Segoe UI", 13F),
                ForeColor = Color.FromArgb(226, 232, 240),
                BackColor = BtnGray,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(180, 46),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnHastaProfil.FlatAppearance.BorderSize = 0;
            btnHastaProfil.Click += btnHastaProfil_Click;
            btnHastaProfil.MouseEnter += (s, e) => btnHastaProfil.BackColor = BtnGrayHov;
            btnHastaProfil.MouseLeave += (s, e) => btnHastaProfil.BackColor = BtnGray;
            btnHastaProfil.HandleCreated += (s, e) => Yuvarlat(btnHastaProfil);
            pnlButonlar.Controls.Add(btnHastaProfil);
        }

        // ======================== YERLEŞİM ========================

        private void OrtalaIcerik()
        {
            int formW = ClientSize.Width;
            int formH = ClientSize.Height;
            int pad = 25;

            // Başlık
            lblBaslik.Location = new Point(pad, 18);

            // Filtre paneli
            pnlFiltre.Location = new Point(pad, 55);
            pnlFiltre.Size = new Size(formW - pad * 2, 140);

            // Grid
            int gridY = pnlFiltre.Bottom + 15;
            int butonPanelH = 60;
            dgvRandevular.Location = new Point(pad, gridY);
            dgvRandevular.Size = new Size(formW - pad * 2, formH - gridY - butonPanelH - pad);

            // Buton paneli
            pnlButonlar.Location = new Point(pad, dgvRandevular.Bottom + 8);
            pnlButonlar.Size = new Size(formW - pad * 2, butonPanelH);

            int toplamGenislik = btnIptalEt.Width + btnOnayla.Width + btnHastaProfil.Width + 30;
            int baslangicX = (pnlButonlar.Width - toplamGenislik) / 2;
            btnIptalEt.Location = new Point(baslangicX, 5);
            btnOnayla.Location = new Point(btnIptalEt.Right + 15, 5);
            btnHastaProfil.Location = new Point(btnOnayla.Right + 15, 5);
        }

        // ======================== VERİ YÜKLEME ========================

        private void PoliklinikleriYukle()
        {
            if (_isDoktor) return;
            try
            {
                DataTable dt = DatabaseManager.TumPoliklinikler(AktifKullanici.SubeId);
                DataRow tumuRow = dt.NewRow();
                tumuRow["id"] = DBNull.Value;
                tumuRow["ad"] = "Tümü";
                dt.Rows.InsertAt(tumuRow, 0);

                cmbPoliklinik.DataSource = dt;
                cmbPoliklinik.DisplayMember = "ad";
                cmbPoliklinik.ValueMember = "id";
                cmbPoliklinik.SelectedIndex = 0;
            }
            catch { cmbPoliklinik.DataSource = null; }
        }

        private void cmbPoliklinik_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPoliklinik.SelectedIndex <= 0 ||
                cmbPoliklinik.SelectedValue == null ||
                cmbPoliklinik.SelectedValue == DBNull.Value ||
                cmbPoliklinik.SelectedValue is DataRowView)
            {
                TumDoktorlariYukle(null, AktifKullanici.SubeId);
                return;
            }
            try
            {
                int poliklinikId = Convert.ToInt32(cmbPoliklinik.SelectedValue);
                TumDoktorlariYukle(poliklinikId, AktifKullanici.SubeId);
            }
            catch
            {
                TumDoktorlariYukle(null, AktifKullanici.SubeId);
            }
        }

        private void TumDoktorlariYukle(int? poliklinikId, int? subeId)
        {
            try
            {
                DataTable dt = DatabaseManager.TumDoktorlar(poliklinikId, subeId);
                DataRow tumuRow = dt.NewRow();
                tumuRow["id"] = DBNull.Value;
                tumuRow["adsoyad"] = "Tümü";
                dt.Rows.InsertAt(tumuRow, 0);

                cmbDoktor.DataSource = dt;
                cmbDoktor.DisplayMember = "adsoyad";
                cmbDoktor.ValueMember = "id";
                cmbDoktor.SelectedIndex = 0;
            }
            catch { cmbDoktor.DataSource = null; }
        }

        private void DurumlariYukle()
        {
            cmbDurum.Items.Clear();
            cmbDurum.Items.AddRange(new[] { "Tümü", "Bekliyor", "Onaylandi", "Iptal", "Tamamlandi" });
            cmbDurum.SelectedIndex = 0;
        }

        private void TabloyuYukle()
        {
            try
            {
                int? poliklinikId = _isDoktor ? null : GuvenliSeciliDeger(cmbPoliklinik);
                int? doktorId = _isDoktor ? AktifKullanici.Id : GuvenliSeciliDeger(cmbDoktor);
                string durum = cmbDurum.SelectedItem?.ToString();

                DataTable dt = DatabaseManager.RandevuYonetimiListesi(
                    dtpBaslangic.Value.Date, dtpBitis.Value.Date,
                    poliklinikId, doktorId, durum);

                dgvRandevular.DataSource = dt;

                if (dt.Columns.Count > 0)
                {
                    dgvRandevular.Columns["RandevuID"].Visible = false;
                    dgvRandevular.Columns["HastaID"].Visible = false;

                    dgvRandevular.Columns["Tarih"].HeaderText = "Tarih";
                    dgvRandevular.Columns["Tarih"].FillWeight = 11;

                    dgvRandevular.Columns["Saat"].HeaderText = "Saat";
                    dgvRandevular.Columns["Saat"].FillWeight = 7;

                    dgvRandevular.Columns["HastaAdSoyad"].HeaderText = "Adı Soyadı";
                    dgvRandevular.Columns["HastaAdSoyad"].FillWeight = 17;

                    dgvRandevular.Columns["Telefon"].HeaderText = "Telefon";
                    dgvRandevular.Columns["Telefon"].FillWeight = 12;

                    dgvRandevular.Columns["Poliklinik"].HeaderText = "Poliklinik";
                    dgvRandevular.Columns["Poliklinik"].FillWeight = 14;

                    dgvRandevular.Columns["Doktor"].HeaderText = "Doktor";
                    dgvRandevular.Columns["Doktor"].FillWeight = 15;

                    dgvRandevular.Columns["Durum"].HeaderText = "Durum";
                    dgvRandevular.Columns["Durum"].FillWeight = 10;

                    dgvRandevular.Columns["Olusturulma"].HeaderText = "Oluşturulma";
                    dgvRandevular.Columns["Olusturulma"].FillWeight = 13;

                    dgvRandevular.Columns["SonIslem"].HeaderText = "Son İşlem";
                    dgvRandevular.Columns["SonIslem"].FillWeight = 13;

                    dgvRandevular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch { dgvRandevular.DataSource = null; }
        }

        // ======================== FİLTRE BUTONLARI ========================

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            TabloyuYukle();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            dtpBaslangic.Value = DateTime.Today.AddDays(-7);
            dtpBitis.Value = DateTime.Today.AddDays(30);
            if (!_isDoktor)
            {
                cmbPoliklinik.SelectedIndex = 0;
                cmbDoktor.SelectedIndex = 0;
            }
            cmbDurum.SelectedIndex = 0;
            TabloyuYukle();
        }

        // ======================== DURUM RENKLENDİRME ========================

        private static void dgvRandevular_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dgv = (DataGridView)sender;
            if (dgv.Columns[e.ColumnIndex].Name != "Durum") return;

            string durum = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();
            Color renk;
            switch (durum)
            {
                case "Bekliyor":    renk = DurumBekliyor;   break;
                case "Onaylandi":   renk = DurumOnaylandi;  break;
                case "Iptal":       renk = DurumIptal;      break;
                case "Tamamlandi":  renk = DurumTamamlandi; break;
                default:            return;
            }

            e.CellStyle.ForeColor = renk;
            e.CellStyle.Font = new Font(dgv.DefaultCellStyle.Font, FontStyle.Bold);
        }

        // ======================== SEÇİM ========================

        private void dgvRandevular_SelectionChanged(object sender, EventArgs e)
        {
            bool satirSecili = dgvRandevular.SelectedRows.Count > 0;
            btnIptalEt.Enabled = false;
            btnOnayla.Enabled = false;
            btnHastaProfil.Enabled = satirSecili;

            if (satirSecili)
            {
                var row = dgvRandevular.SelectedRows[0];
                _seciliRandevuId = Convert.ToInt32(row.Cells["RandevuID"].Value);
                _seciliHastaId = Convert.ToInt32(row.Cells["HastaID"].Value);

                string durum = row.Cells["Durum"].Value?.ToString();
                btnIptalEt.Enabled = durum == "Bekliyor" || durum == "Onaylandi";
                btnOnayla.Enabled = durum == "Bekliyor";
            }
            else
            {
                _seciliRandevuId = 0;
                _seciliHastaId = 0;
            }
        }

        private void dgvRandevular_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            HastaProfilAc();
        }

        // ======================== AKSİYON BUTONLARI ========================

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            if (_seciliRandevuId == 0) return;

            var sonuc = MessageBox.Show(
                "Randevuyu onaylamak istediğinize emin misiniz?",
                "Randevu Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (sonuc != DialogResult.Yes) return;

            bool basarili = DatabaseManager.RandevuOnayla(_seciliRandevuId, AktifKullanici.Id);

            if (basarili)
            {
                MessageBox.Show("Randevu başarıyla onaylandı.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TabloyuYukle();
            }
            else
            {
                MessageBox.Show("Randevu onaylanırken bir hata oluştu.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIptalEt_Click(object sender, EventArgs e)
        {
            if (_seciliRandevuId == 0) return;

            var sonuc = MessageBox.Show(
                "Randevuyu iptal etmek istediğinize emin misiniz?\n\n" +
                "İptal edilen randevu bir daha aktif edilemez.",
                "Randevu İptal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (sonuc != DialogResult.Yes) return;

            bool basarili = DatabaseManager.RandevuIptalEt(_seciliRandevuId, AktifKullanici.Id, out string hataMesaji);

            if (basarili)
            {
                MessageBox.Show("Randevu başarıyla iptal edildi.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TabloyuYukle();
            }
            else
            {
                string mesaj = string.IsNullOrEmpty(hataMesaji)
                    ? "Randevu iptal edilirken bir hata oluştu."
                    : $"İptal başarısız:\n\n{hataMesaji}";
                MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHastaProfil_Click(object sender, EventArgs e)
        {
            if (_seciliHastaId == 0) return;
            HastaProfilAc();
        }

        private void HastaProfilAc()
        {
            if (_seciliHastaId == 0) return;
            using (var frm = new HastaProfilForm(_seciliHastaId))
            {
                var screen = Screen.FromControl(this).WorkingArea;
                frm.Width = (int)(screen.Width * 0.75);
                frm.Height = (int)(screen.Height * 0.85);
                frm.ShowDialog(this);
            }
        }

        // ======================== YARDIMCI ========================

        private static int? GuvenliSeciliDeger(ComboBox cmb)
        {
            try
            {
                object val = cmb.SelectedValue;
                if (val == null || val == DBNull.Value || val is DataRowView)
                    return null;
                return Convert.ToInt32(val);
            }
            catch
            {
                return null;
            }
        }

        private static void Yuvarlat(Control control)
        {
            if (control.Width > 0 && control.Height > 0 && control.IsHandleCreated)
            {
                int d = CORNER * 2;
                IntPtr region = CreateRoundRectRgn(0, 0, control.Width + 1, control.Height + 1, d, d);
                SetWindowRgn(control.Handle, region, true);
            }
            else if (!control.IsHandleCreated)
            {
                control.HandleCreated += (s, e) =>
                {
                    int d = CORNER * 2;
                    IntPtr region = CreateRoundRectRgn(0, 0, control.Width + 1, control.Height + 1, d, d);
                    SetWindowRgn(control.Handle, region, true);
                };
            }
        }
    }
}
