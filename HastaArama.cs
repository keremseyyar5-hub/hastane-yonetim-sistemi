using System;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Hastane_Uygulamasi
{
    public partial class HastaArama : Form
    {
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("user32.dll")]
        private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam,
            [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        private const int EM_SETCUEBANNER = 0x1501;
        private const int CORNER_SEARCH = 28;
        private const int CORNER_BUTTON = 14;
        private const int SEARCH_BAR_WIDTH = 590;
        private const int BTN_YENI_WIDTH = 115;
        private const int GAP = 14;

        public event EventHandler YeniHastaIstegi;
        public event Action<int, string> RandevuOlusturIstegi;

        private readonly Timer _aramaTimer;
        private int _seciliHastaId;

        public HastaArama()
        {
            InitializeComponent();

            _aramaTimer = new Timer { Interval = 300 };
            _aramaTimer.Tick += (s, e) =>
            {
                _aramaTimer.Stop();
                AramayiGuncelle();
            };
        }

        private void HastaArama_Load(object sender, EventArgs e)
        {
            SendMessage(txtArama.Handle, EM_SETCUEBANNER, 0,
                "TC Kimlik, Ad, Soyad veya Telefon giriniz...");

            txtArama.TextChanged += (s, ev) =>
            {
                _aramaTimer.Stop();
                _aramaTimer.Start();
            };

            StyleDataGridView();
            OrtalaVeYuvarlat();
            AramayiGuncelle();

            Resize += (s, ev) => OrtalaVeYuvarlat();
        }

        private void OrtalaVeYuvarlat()
        {
            int formGenislik = ClientSize.Width;
            int aramaToplamGenislik = SEARCH_BAR_WIDTH + GAP + BTN_YENI_WIDTH;
            int baslangicX = (formGenislik - aramaToplamGenislik) / 2;

            pnlAramaKutusu.Location = new Point(baslangicX, 130);
            btnYeniHasta.Location = new Point(baslangicX + SEARCH_BAR_WIDTH + GAP, 130);

            int altButonToplam = btnRandevuOlustur.Width + 15 + btnProfilGoruntule.Width;
            int altBaslangicX = (formGenislik - altButonToplam) / 2;
            btnRandevuOlustur.Location = new Point(altBaslangicX, btnRandevuOlustur.Location.Y);
            btnProfilGoruntule.Location = new Point(altBaslangicX + btnRandevuOlustur.Width + 15, btnProfilGoruntule.Location.Y);

            ApplyRoundedRegion(pnlAramaKutusu, CORNER_SEARCH);
            ApplyRoundedRegion(btnYeniHasta, CORNER_BUTTON);
            ApplyRoundedRegion(btnRandevuOlustur, CORNER_BUTTON);
            ApplyRoundedRegion(btnProfilGoruntule, CORNER_BUTTON);
        }

        private void ApplyRoundedRegion(Control control, int corner)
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

        private void AramayiGuncelle()
        {
            string ara = txtArama.Text.Trim();

            var dt = DatabaseManager.HastaArama(ara);
            dgvHastalar.DataSource = dt;

            if (dt.Columns.Count > 0)
            {
                dgvHastalar.Columns["id"].Visible = false;
                dgvHastalar.Columns["tc_no"].HeaderText = "TC Kimlik No";
                dgvHastalar.Columns["tc_no"].Width = 140;
                dgvHastalar.Columns["ad"].HeaderText = "Ad";
                dgvHastalar.Columns["ad"].Width = 150;
                dgvHastalar.Columns["soyad"].HeaderText = "Soyad";
                dgvHastalar.Columns["soyad"].Width = 150;
                dgvHastalar.Columns["telefon"].HeaderText = "Telefon";
                dgvHastalar.Columns["telefon"].Width = 150;
                dgvHastalar.Columns["dogum_tarihi"].HeaderText = "Doğum Tarihi";
                dgvHastalar.Columns["dogum_tarihi"].Width = 140;
                dgvHastalar.Columns["cinsiyet"].HeaderText = "Cinsiyet";
                dgvHastalar.Columns["cinsiyet"].Width = 100;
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

            dgvHastalar.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = headerBg,
                ForeColor = headerFg,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                SelectionBackColor = headerBg,
                SelectionForeColor = headerFg
            };
            dgvHastalar.ColumnHeadersHeight = 42;
            dgvHastalar.ColumnHeadersDefaultCellStyle.Padding = new Padding(14, 0, 0, 0);

            dgvHastalar.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = cellBg,
                ForeColor = cellFg,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                SelectionBackColor = selBg,
                SelectionForeColor = selFg,
                Padding = new Padding(14, 0, 0, 0)
            };

            dgvHastalar.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = altRowBg,
                ForeColor = cellFg,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                SelectionBackColor = selBg,
                SelectionForeColor = selFg,
                Padding = new Padding(14, 0, 0, 0)
            };

            dgvHastalar.RowTemplate.Height = 38;
            dgvHastalar.GridColor = Color.FromArgb(30, 40, 52);
            dgvHastalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dgvHastalar_SelectionChanged(object sender, EventArgs e)
        {
            bool satirSecili = dgvHastalar.SelectedRows.Count > 0;

            btnRandevuOlustur.Enabled = satirSecili;
            btnProfilGoruntule.Enabled = satirSecili;

            if (satirSecili)
            {
                var row = dgvHastalar.SelectedRows[0];
                _seciliHastaId = Convert.ToInt32(row.Cells["id"].Value);
            }
            else
            {
                _seciliHastaId = 0;
            }
        }

        private void dgvHastalar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            RandevuOlustur();
        }

        private void btnRandevuOlustur_Click(object sender, EventArgs e)
        {
            RandevuOlustur();
        }

        private string SeciliHastaAdSoyad()
        {
            if (dgvHastalar.SelectedRows.Count == 0) return string.Empty;
            var row = dgvHastalar.SelectedRows[0];
            return $"{row.Cells["ad"].Value} {row.Cells["soyad"].Value}";
        }

        private void RandevuOlustur()
        {
            if (_seciliHastaId == 0) return;
            RandevuOlusturIstegi?.Invoke(_seciliHastaId, SeciliHastaAdSoyad());
        }

        private void btnProfilGoruntule_Click(object sender, EventArgs e)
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

        private void btnYeniHasta_Click(object sender, EventArgs e)
        {
            YeniHastaIstegi?.Invoke(this, EventArgs.Empty);
        }
    }
}
