using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Hastane_Uygulamasi
{
    public partial class SekreterPaneliAnasayfa : Form
    {
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("user32.dll")]
        private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

        private const int CORNER_RADIUS = 12;

        private static readonly Color CardBlue    = Color.FromArgb(59, 130, 246);
        private static readonly Color CardOrange  = Color.FromArgb(249, 115, 22);
        private static readonly Color CardGreen   = Color.FromArgb(34, 197, 94);
        private static readonly Color CardPurple  = Color.FromArgb(139, 92, 246);

        private static readonly Color BtnOnaylaNormal = Color.FromArgb(34, 197, 94);
        private static readonly Color BtnOnaylaHover  = Color.FromArgb(22, 163, 74);
        private static readonly Color BtnReddetNormal = Color.FromArgb(239, 68, 68);
        private static readonly Color BtnReddetHover  = Color.FromArgb(220, 38, 38);

        private readonly Panel[] _statCards;
        private readonly Label[] _statNumbers;
        private readonly Label[] _statTitles;

        public SekreterPaneliAnasayfa()
        {
            InitializeComponent();
            _statCards = new Panel[4];
            _statNumbers = new Label[4];
            _statTitles = new Label[4];

            CreateStatCards();
            StyleDataGridView();
            StyleButtons();
        }

        private void SekreterPaneliAnasayfa_Load(object sender, EventArgs e)
        {
            if (AktifKullanici.GirisYapilmisMi)
                lbl_hosgeldin.Text = $"İyi çalışmalar, {AktifKullanici.AdSoyad}";

            lbl_saat.Text = TurkeyTime.ToString("HH:mm:ss");
            timer_saat.Start();

            VerileriYukle();
        }

        private static DateTime TurkeyTime => DateTime.UtcNow.AddHours(3);

        private void timer_saat_Tick(object sender, EventArgs e)
        {
            lbl_saat.Text = TurkeyTime.ToString("HH:mm:ss");
        }

        private void CreateStatCards()
        {
            var colors = new[] { CardBlue, CardOrange, CardGreen, CardPurple };
            var titles = new[] { "Onay Bekleyen", "Bekleyen Hastalar", "Aktif Doktorlar", "Toplam Hasta" };

            for (int i = 0; i < 4; i++)
            {
                var card = new Panel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(10),
                    BackColor = colors[i]
                };
                _statCards[i] = card;

                var inner = new Panel
                {
                    BackColor = Color.Transparent,
                    Width = card.ClientSize.Width,
                    Height = 115
                };
                inner.Anchor = AnchorStyles.Left | AnchorStyles.Right;

                var lblSayi = new Label
                {
                    Text = "0",
                    Font = new Font("Segoe UI", 34F, FontStyle.Bold),
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Top,
                    Height = 75
                };
                _statNumbers[i] = lblSayi;

                var lblBaslik = new Label
                {
                    Text = titles[i],
                    Font = new Font("Segoe UI", 15F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(220, 225, 235),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill
                };
                _statTitles[i] = lblBaslik;

                inner.Controls.Add(lblBaslik);
                inner.Controls.Add(lblSayi);
                card.Controls.Add(inner);

                card.Resize += (s, e) =>
                {
                    inner.Top = (card.Height - inner.Height) / 2;
                };

                card.HandleCreated += (s, ev) => ApplyRoundedRegion(card);

                pnl_kartlar.Controls.Add(card);
            }
        }

        private void ApplyRoundedRegion(Control control)
        {
            if (control.Width > 0 && control.Height > 0)
            {
                IntPtr region = CreateRoundRectRgn(0, 0, control.Width + 1, control.Height + 1,
                    CORNER_RADIUS * 2, CORNER_RADIUS * 2);
                SetWindowRgn(control.Handle, region, true);
            }
        }

        private void VerileriYukle()
        {
            if (!DatabaseManager.BaglantiyiTestEt())
            {
                foreach (var lbl in _statNumbers)
                    lbl.Text = "-";
                return;
            }

            try
            {
                _statNumbers[0].Text = DatabaseManager.OnayBekleyenRandevuSayisi().ToString();
                _statNumbers[1].Text = DatabaseManager.BekleyenHastaSayisi().ToString();
                _statNumbers[2].Text = DatabaseManager.AktifDoktorSayisi().ToString();
                _statNumbers[3].Text = DatabaseManager.ToplamHastaSayisi().ToString();

                var dt = DatabaseManager.OnayBekleyenRandevuListesi();
                dgv_randevular.DataSource = dt;

                if (dt.Columns.Count > 0)
                {
                    dgv_randevular.Columns["RandevuID"].Visible = false;
                    foreach (DataGridViewColumn col in dgv_randevular.Columns)
                    {
                        if (col.Name != "RandevuID")
                            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    }
                }
            }
            catch
            {
                foreach (var lbl in _statNumbers)
                    lbl.Text = "-";
            }
        }

        private void StyleDataGridView()
        {
            var gridColor = Color.FromArgb(30, 40, 52);
            var headerBg = Color.FromArgb(21, 26, 33);
            var headerFg = Color.FromArgb(148, 163, 184);
            var cellBg = Color.FromArgb(17, 21, 24);
            var cellFg = Color.FromArgb(226, 232, 240);
            var altRowBg = Color.FromArgb(22, 28, 34);
            var selBg = Color.FromArgb(37, 99, 235);
            var selFg = Color.White;

            dgv_randevular.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = headerBg,
                ForeColor = headerFg,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                SelectionBackColor = headerBg,
                SelectionForeColor = headerFg
            };
            dgv_randevular.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv_randevular.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 0, 0);

            dgv_randevular.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = cellBg,
                ForeColor = cellFg,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                SelectionBackColor = selBg,
                SelectionForeColor = selFg,
                Padding = new Padding(12, 0, 0, 0)
            };

            dgv_randevular.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = altRowBg,
                ForeColor = cellFg,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                SelectionBackColor = selBg,
                SelectionForeColor = selFg,
                Padding = new Padding(12, 0, 0, 0)
            };

            dgv_randevular.RowsDefaultCellStyle = dgv_randevular.DefaultCellStyle;
            dgv_randevular.GridColor = gridColor;
            dgv_randevular.ScrollBars = ScrollBars.Vertical;
            dgv_randevular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_randevular.SelectionChanged += dgv_randevular_SelectionChanged;
        }

        private void StyleButtons()
        {
            btnOnayla.HandleCreated += (s, e) =>
            {
                int d = 14;
                IntPtr region = CreateRoundRectRgn(0, 0, btnOnayla.Width + 1, btnOnayla.Height + 1, d, d);
                SetWindowRgn(btnOnayla.Handle, region, true);
            };
            btnOnayla.MouseEnter += (s, e) => btnOnayla.BackColor = BtnOnaylaHover;
            btnOnayla.MouseLeave += (s, e) => btnOnayla.BackColor = BtnOnaylaNormal;

            btnReddet.HandleCreated += (s, e) =>
            {
                int d = 14;
                IntPtr region = CreateRoundRectRgn(0, 0, btnReddet.Width + 1, btnReddet.Height + 1, d, d);
                SetWindowRgn(btnReddet.Handle, region, true);
            };
            btnReddet.MouseEnter += (s, e) => btnReddet.BackColor = BtnReddetHover;
            btnReddet.MouseLeave += (s, e) => btnReddet.BackColor = BtnReddetNormal;
        }

        private void dgv_randevular_SelectionChanged(object sender, EventArgs e)
        {
            bool satirSecili = dgv_randevular.SelectedRows.Count > 0;
            btnOnayla.Enabled = satirSecili;
            btnReddet.Enabled = satirSecili;
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            if (dgv_randevular.SelectedRows.Count == 0) return;

            var row = dgv_randevular.SelectedRows[0];
            int randevuId = Convert.ToInt32(row.Cells["RandevuID"].Value);
            string hastaAdi = row.Cells["HastaAdi"].Value.ToString();
            string doktor = row.Cells["Doktor"].Value.ToString();

            var sonuc = MessageBox.Show(
                $"Randevuyu onaylamak istediğinize emin misiniz?\n\n" +
                $"Hasta: {hastaAdi}\nDoktor: {doktor}",
                "Randevu Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (sonuc != DialogResult.Yes) return;

            bool basarili = DatabaseManager.RandevuOnayla(randevuId, AktifKullanici.Id);

            if (basarili)
            {
                MessageBox.Show("Randevu başarıyla onaylandı.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VerileriYukle();
            }
            else
            {
                MessageBox.Show("Randevu onaylanırken bir hata oluştu.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReddet_Click(object sender, EventArgs e)
        {
            if (dgv_randevular.SelectedRows.Count == 0) return;

            var row = dgv_randevular.SelectedRows[0];
            int randevuId = Convert.ToInt32(row.Cells["RandevuID"].Value);
            string hastaAdi = row.Cells["HastaAdi"].Value.ToString();
            string doktor = row.Cells["Doktor"].Value.ToString();

            var sonuc = MessageBox.Show(
                $"Randevuyu reddetmek istediğinize emin misiniz?\n\n" +
                $"Hasta: {hastaAdi}\nDoktor: {doktor}",
                "Randevu Reddi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (sonuc != DialogResult.Yes) return;

            bool basarili = DatabaseManager.RandevuReddet(randevuId, AktifKullanici.Id);

            if (basarili)
            {
                MessageBox.Show("Randevu reddedildi.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VerileriYukle();
            }
            else
            {
                MessageBox.Show("Randevu reddedilirken bir hata oluştu.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_statCards == null) return;
            foreach (var card in _statCards)
            {
                if (card != null && card.IsHandleCreated && card.Width > 0 && card.Height > 0)
                {
                    IntPtr region = CreateRoundRectRgn(0, 0, card.Width + 1, card.Height + 1,
                        CORNER_RADIUS * 2, CORNER_RADIUS * 2);
                    SetWindowRgn(card.Handle, region, true);
                }
            }
        }

        private void pnl_kartlar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
