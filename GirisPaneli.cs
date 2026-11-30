using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Hastane_Uygulamasi
{
    public partial class GirisPaneli : Form
    {
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("user32.dll")]
        private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, IntPtr lp);

        private const int EM_SETMARGINS = 0xD3;
        private const int EC_LEFTMARGIN = 0x0001;
        private const int EC_RIGHTMARGIN = 0x0002;
        private const int CORNER_RADIUS = 12;

        private static readonly Color ButtonNormal = Color.FromArgb(59, 130, 246);
        private static readonly Color ButtonHover  = Color.FromArgb(37, 99, 235);
        private static readonly Color FocusBorder  = Color.FromArgb(96, 165, 250);

        public GirisPaneli()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyRoundedRegion(tc_kimlik_text);
            ApplyRoundedRegion(parola_text);
            ApplyRoundedRegion(giris_button);
            SetTextPadding(tc_kimlik_text);
            SetTextPadding(parola_text);
            giris_button.BackColor = ButtonNormal;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (tc_kimlik_text.Focused)
                DrawFocusBorder(e.Graphics, tc_kimlik_text);
            if (parola_text.Focused)
                DrawFocusBorder(e.Graphics, parola_text);
        }

        private static void DrawFocusBorder(Graphics g, TextBox tb)
        {
            const int t = 1;
            var rect = new Rectangle(
                tb.Left - t, tb.Top - t,
                tb.Width + t * 2 - 1, tb.Height + t * 2 - 1);

            int r = CORNER_RADIUS + t;
            int d = r * 2;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(FocusBorder, t))
            using (var path = new GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                g.DrawPath(pen, path);
            }
        }

        private void TextBox_EnterLeave(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void giris_button_MouseEnter(object sender, EventArgs e)
        {
            giris_button.BackColor = ButtonHover;
        }

        private void giris_button_MouseLeave(object sender, EventArgs e)
        {
            giris_button.BackColor = ButtonNormal;
        }

        private void giris_button_GotFocus(object sender, EventArgs e)
        {
            tc_kimlik_text.Focus();
        }

        private static void ApplyRoundedRegion(Control control)
        {
            if (control.Width > 0 && control.Height > 0)
            {
                IntPtr region = CreateRoundRectRgn(0, 0, control.Width + 1, control.Height + 1,
                    CORNER_RADIUS * 2, CORNER_RADIUS * 2);
                SetWindowRgn(control.Handle, region, true);
            }
        }

        private static void SetTextPadding(TextBox textBox)
        {
            const int pad = 12;
            SendMessage(textBox.Handle, EM_SETMARGINS, (IntPtr)(EC_LEFTMARGIN | EC_RIGHTMARGIN),
                (IntPtr)((pad << 16) | pad));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string tcKimlik = tc_kimlik_text.Text.Trim();
            string parola = parola_text.Text;

            if (string.IsNullOrWhiteSpace(tcKimlik) || string.IsNullOrWhiteSpace(parola))
            {
                MessageBox.Show("Lütfen TC Kimlik No ve parola alanlarını doldurun.",
                    "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (tcKimlik.Length != 11 || !long.TryParse(tcKimlik, out _))
            {
                MessageBox.Show("TC Kimlik No 11 haneli ve sadece rakamlardan oluşmalıdır.",
                    "Geçersiz TC Kimlik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tc_kimlik_text.Focus();
                tc_kimlik_text.SelectAll();
                return;
            }

            if (!TcKimlikGecerli(tcKimlik))
            {
                MessageBox.Show("Geçerli bir TC Kimlik No giriniz.",
                    "Geçersiz TC Kimlik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tc_kimlik_text.Focus();
                tc_kimlik_text.SelectAll();
                return;
            }

            if (parola.Length < 8)
            {
                MessageBox.Show("Parola en az 8 karakter olmalıdır.",
                    "Geçersiz Parola", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                parola_text.Focus();
                parola_text.SelectAll();
                return;
            }

            if (!DatabaseManager.BaglantiyiTestEt())
            {
                MessageBox.Show("Sunucuya bağlanılamadı. Lütfen ağ bağlantınızı kontrol edin.",
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (DatabaseManager.KullaniciDogrula(tcKimlik, parola,
                out int kullaniciId, out string ad, out string soyad, out string rol))
            {
                int subeId = rol != "Hasta" ? DatabaseManager.PersonelSubeId(kullaniciId) : 0;
                AktifKullanici.OturumBaslat(kullaniciId, tcKimlik, ad, soyad, rol, subeId);

                switch (rol)
                {
                    case "Doktor":
                        Hide();
                        new DoktorPaneli().ShowDialog();
                        Show();
                        break;

                    case "Yonetici":
                        MessageBox.Show($"Hoş geldiniz, {ad} {soyad} (Yönetici)",
                            "Yönetici Paneli", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;

                    case "Sekreter":
                        Hide();
                        new SekreterPaneli().ShowDialog();
                        Show();
                        break;

                    case "Hemsire":
                        MessageBox.Show($"Hoş geldiniz, {ad} {soyad} (Hemşire)",
                            "Hemşire Paneli", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;

                    case "Mudur":
                        MessageBox.Show($"Hoş geldiniz, {ad} {soyad} (Müdür)",
                            "Müdür Paneli", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                }
            }
            else
            {
                MessageBox.Show("TC Kimlik No veya parola hatalı.",
                    "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                parola_text.Clear();
                parola_text.Focus();
            }
        }

        private static bool TcKimlikGecerli(string tc)
        {
            if (tc.Length != 11 || tc[0] == '0')
                return false;

            int[] hane = new int[11];
            for (int i = 0; i < 11; i++)
            {
                if (!int.TryParse(tc[i].ToString(), out hane[i]))
                    return false;
            }

            int tekToplam = hane[0] + hane[2] + hane[4] + hane[6] + hane[8];
            int ciftToplam = hane[1] + hane[3] + hane[5] + hane[7];
            int onuncuHane = (tekToplam * 7 - ciftToplam) % 10;

            if (hane[9] != onuncuHane)
                return false;

            int onBirinciHane = (tekToplam + ciftToplam + hane[9]) % 10;

            return hane[10] == onBirinciHane;
        }
    }
}
