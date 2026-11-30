using System;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Hastane_Uygulamasi
{
    public partial class DoktorPaneliAnasayfa : Form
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

        public event Action<int, int, string> MuayeneyeAlIstegi; // randevuId, hastaId, hastaAdSoyad

        private readonly Panel[] _statCards;
        private readonly Label[] _statNumbers;
        private readonly Label[] _statTitles;

        private int _seciliRandevuId;
        private int _seciliHastaId;

        public DoktorPaneliAnasayfa()
        {
            InitializeComponent();
            _statCards = new Panel[3];
            _statNumbers = new Label[3];
            _statTitles = new Label[3];

            CreateStatCards();
            StyleDataGridView();
        }

        private void DoktorPaneliAnasayfa_Load(object sender, EventArgs e)
        {
            if (AktifKullanici.GirisYapilmisMi)
                lbl_hosgeldin.Text = $"İyi çalışmalar, Dr. {AktifKullanici.AdSoyad}";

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
            var colors = new[] { CardBlue, CardOrange, CardGreen };
            var titles = new[] { "Toplam Randevu", "Bekleyen Hasta", "Tamamlanan" };

            for (int i = 0; i < 3; i++)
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

                card.Resize += (s, ev) =>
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
            try
            {
                var dt = DatabaseManager.DoktorGunlukRandevular(AktifKullanici.Id);
                dgv_randevular.DataSource = dt;

                int toplam = 0, bekleyen = 0, tamamlanan = 0;

                foreach (DataRow row in dt.Rows)
                {
                    toplam++;
                    string durum = row["Durum"].ToString();
                    if (durum == "Onaylandi" || durum == "Bekliyor")
                        bekleyen++;
                    else if (durum == "Tamamlandi")
                        tamamlanan++;
                }

                _statNumbers[0].Text = toplam.ToString();
                _statNumbers[1].Text = bekleyen.ToString();
                _statNumbers[2].Text = tamamlanan.ToString();

                if (dt.Columns.Count > 0)
                {
                    dgv_randevular.Columns["RandevuID"].Visible = false;
                    dgv_randevular.Columns["HastaID"].Visible = false;

                    dgv_randevular.Columns["Saat"].HeaderText = "Saat";
                    dgv_randevular.Columns["Saat"].Width = 100;

                    dgv_randevular.Columns["Ad"].HeaderText = "Ad";
                    dgv_randevular.Columns["Ad"].Width = 180;

                    dgv_randevular.Columns["Soyad"].HeaderText = "Soyad";
                    dgv_randevular.Columns["Soyad"].Width = 180;

                    dgv_randevular.Columns["Durum"].HeaderText = "Durum";

                    dgv_randevular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch
            {
                foreach (var lbl in _statNumbers)
                    lbl.Text = "-";
                dgv_randevular.DataSource = null;
            }
        }

        private void StyleDataGridView()
        {
            var headerBg = Color.FromArgb(21, 26, 33);
            var headerFg = Color.FromArgb(148, 163, 184);
            var cellBg = Color.FromArgb(17, 21, 24);
            var cellFg = Color.FromArgb(226, 232, 240);
            var altRowBg = Color.FromArgb(22, 28, 34);
            var selBg = Color.FromArgb(37, 99, 235);
            var selFg = Color.White;
            var gridColor = Color.FromArgb(30, 40, 52);

            dgv_randevular.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = headerBg,
                ForeColor = headerFg,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                SelectionBackColor = headerBg,
                SelectionForeColor = headerFg,
                Padding = new Padding(12, 0, 0, 0)
            };

            dgv_randevular.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = cellBg,
                ForeColor = cellFg,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                SelectionBackColor = selBg,
                SelectionForeColor = selFg,
                Padding = new Padding(12, 0, 0, 0)
            };

            dgv_randevular.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = altRowBg,
                ForeColor = cellFg,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                SelectionBackColor = selBg,
                SelectionForeColor = selFg,
                Padding = new Padding(12, 0, 0, 0)
            };

            dgv_randevular.GridColor = gridColor;
            dgv_randevular.CellFormatting += dgv_randevular_CellFormatting;
            dgv_randevular.SelectionChanged += dgv_randevular_SelectionChanged;
            dgv_randevular.CellDoubleClick += dgv_randevular_CellDoubleClick;
        }

        private static void dgv_randevular_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dgv = (DataGridView)sender;
            if (dgv.Columns[e.ColumnIndex].Name != "Durum") return;

            string durum = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();
            Color renk;
            switch (durum)
            {
                case "Bekliyor":    renk = Color.FromArgb(249, 115, 22); break;
                case "Onaylandi":   renk = Color.FromArgb(34, 197, 94);  break;
                case "Iptal":       renk = Color.FromArgb(239, 68, 68);  break;
                case "Tamamlandi":  renk = Color.FromArgb(59, 130, 246); break;
                default:            return;
            }

            e.CellStyle.ForeColor = renk;
            e.CellStyle.Font = new Font(dgv.DefaultCellStyle.Font, FontStyle.Bold);
        }

        private void dgv_randevular_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_randevular.SelectedRows.Count > 0)
            {
                var row = dgv_randevular.SelectedRows[0];
                _seciliRandevuId = Convert.ToInt32(row.Cells["RandevuID"].Value);
                _seciliHastaId = Convert.ToInt32(row.Cells["HastaID"].Value);
            }
            else
            {
                _seciliRandevuId = 0;
                _seciliHastaId = 0;
            }
        }

        private void dgv_randevular_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            MuayeneyeAl();
        }

        private void MuayeneyeAl()
        {
            if (_seciliRandevuId == 0 || _seciliHastaId == 0) return;

            var row = dgv_randevular.SelectedRows[0];
            string durum = row.Cells["Durum"].Value?.ToString() ?? "";

            if (durum != "Onaylandi")
            {
                MessageBox.Show(
                    "Sadece \"Onaylandı\" durumundaki randevular muayeneye alınabilir.",
                    "Geçersiz Durum", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string adSoyad = $"{row.Cells["Ad"].Value} {row.Cells["Soyad"].Value}";
            MuayeneyeAlIstegi?.Invoke(_seciliRandevuId, _seciliHastaId, adSoyad);
        }

        public void YenidenYukle()
        {
            VerileriYukle();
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
    }
}
