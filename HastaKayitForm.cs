using System;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Hastane_Uygulamasi
{
    public partial class HastaKayitForm : Form
    {
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("user32.dll")]
        private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

        private const int CORNER_RADIUS = 12;

        private static readonly Color ButtonNormal = Color.FromArgb(59, 130, 246);
        private static readonly Color ButtonHover  = Color.FromArgb(37, 99, 235);

        private const int SOL_KOLON_X = 70;
        private const int SAG_KOLON_X = 720;
        private const int ICERIK_GENISLIK = 1300;

        public HastaKayitForm()
        {
            InitializeComponent();
        }

        private void HastaKayitForm_Resize(object sender, EventArgs e)
        {
            OrtalaIcerik();
        }

        private void OrtalaIcerik()
        {
            int formGenislik = ClientSize.Width;
            int offsetX = (formGenislik - ICERIK_GENISLIK) / 2;
            if (offsetX < 0) offsetX = 0;

            lblBaslik.Left = SOL_KOLON_X + offsetX;
            lblTcNo.Left = SOL_KOLON_X + offsetX;
            txtTcNo.Left = SOL_KOLON_X + offsetX;
            lblAd.Left = SOL_KOLON_X + offsetX;
            txtAd.Left = SOL_KOLON_X + offsetX;
            lblSoyad.Left = SOL_KOLON_X + offsetX;
            txtSoyad.Left = SOL_KOLON_X + offsetX;
            lblCinsiyet.Left = SOL_KOLON_X + offsetX;
            cmbCinsiyet.Left = SOL_KOLON_X + offsetX;
            lblKanGrubu.Left = SOL_KOLON_X + offsetX;
            cmbKanGrubu.Left = SOL_KOLON_X + offsetX;
            lblDogumTarihi.Left = SOL_KOLON_X + offsetX;
            dtpDogumTarihi.Left = SOL_KOLON_X + offsetX;
            lblIlce.Left = SOL_KOLON_X + offsetX;
            cmbIlce.Left = SOL_KOLON_X + offsetX;
            lblAdres.Left = SOL_KOLON_X + offsetX;
            rtbAdres.Left = SOL_KOLON_X + offsetX;
            lblHastaNotlari.Left = SOL_KOLON_X + offsetX;
            rtbHastaNotlari.Left = SOL_KOLON_X + offsetX;

            lblTelefon.Left = SAG_KOLON_X + offsetX;
            txtTelefon.Left = SAG_KOLON_X + offsetX;
            lblYakinTel.Left = SAG_KOLON_X + offsetX;
            txtYakinTel.Left = SAG_KOLON_X + offsetX;
            lblEposta.Left = SAG_KOLON_X + offsetX;
            txtEposta.Left = SAG_KOLON_X + offsetX;
            lblBoy.Left = SAG_KOLON_X + offsetX;
            txtBoy.Left = SAG_KOLON_X + offsetX;
            lblKilo.Left = SAG_KOLON_X + offsetX;
            txtKilo.Left = SAG_KOLON_X + offsetX;
            lblSehir.Left = SAG_KOLON_X + offsetX;
            cmbSehir.Left = SAG_KOLON_X + offsetX;

            btnKaydet.Left = (SAG_KOLON_X + 590 - btnKaydet.Width) + offsetX;
        }

        private void HastaKayitForm_Load(object sender, EventArgs e)
        {
            cmbCinsiyet.Items.Clear();
            cmbCinsiyet.Items.AddRange(new[] { "Erkek", "Kadin" });

            cmbKanGrubu.Items.Clear();
            cmbKanGrubu.Items.AddRange(new[] {
                "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-"
            });

            SehirleriYukle();

            if (btnKaydet.IsHandleCreated)
                ApplyRoundedRegion(btnKaydet);
            else
                btnKaydet.HandleCreated += (s, ev) => ApplyRoundedRegion(btnKaydet);

            OrtalaIcerik();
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

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (!FormuDogrula())
                return;

            if (!DatabaseManager.BaglantiyiTestEt())
            {
                MessageBox.Show("Sunucuya bağlanılamadı. Lütfen ağ bağlantınızı kontrol edin.",
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string tcNo = txtTcNo.Text.Trim();
                string ad = txtAd.Text.Trim();
                string soyad = txtSoyad.Text.Trim();
                string cinsiyet = cmbCinsiyet.SelectedItem.ToString();
                string kanGrubu = cmbKanGrubu.SelectedIndex >= 0 ? cmbKanGrubu.SelectedItem.ToString() : null;
                DateTime dogumTarihi = dtpDogumTarihi.Value;
                decimal? boy = string.IsNullOrWhiteSpace(txtBoy.Text)
                    ? (decimal?)null : decimal.Parse(txtBoy.Text.Replace('.', ',')) / 100;
                int? kilo = string.IsNullOrWhiteSpace(txtKilo.Text)
                    ? (int?)null : int.Parse(txtKilo.Text);
                string telefon = txtTelefon.Text.Trim();
                string yakinTel = txtYakinTel.Text.Trim();
                string eposta = txtEposta.Text.Trim();
                string adres = rtbAdres.Text.Trim();
                int ilceId = Convert.ToInt32(((DataRowView)cmbIlce.SelectedItem)["id"]);
                string hastaNotlari = rtbHastaNotlari.Text.Trim();

                int sonuc = DatabaseManager.HastaKaydet(tcNo, ad, soyad, cinsiyet, kanGrubu,
                    dogumTarihi, boy, kilo, telefon, yakinTel, eposta, adres, ilceId, hastaNotlari);

                if (sonuc > 0)
                {
                    MessageBox.Show($"Hasta kaydı başarıyla oluşturuldu.\nKayıt No: {sonuc}",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormuTemizle();
                }
                else if (sonuc == -1)
                {
                    MessageBox.Show("Bu TC Kimlik No veya telefon numarası ile daha önce kayıt yapılmış.",
                        "Mükerrer Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Kayıt sırasında bir hata oluştu. Lütfen tekrar deneyin.",
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Beklenmeyen bir hata oluştu:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormuTemizle()
        {
            txtTcNo.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            cmbCinsiyet.SelectedIndex = -1;
            cmbKanGrubu.SelectedIndex = -1;
            dtpDogumTarihi.Value = new DateTime(1990, 1, 1);
            txtBoy.Clear();
            txtKilo.Clear();
            txtTelefon.Clear();
            txtYakinTel.Clear();
            txtEposta.Clear();
            cmbSehir.SelectedIndex = -1;
            rtbAdres.Clear();
            rtbHastaNotlari.Clear();
            txtTcNo.Focus();
        }

        private bool FormuDogrula()
        {
            string tc = txtTcNo.Text.Trim();

            if (string.IsNullOrWhiteSpace(tc))
            {
                HataGoster("TC Kimlik No zorunludur.", txtTcNo);
                return false;
            }

            if (tc.Length != 11 || !long.TryParse(tc, out _))
            {
                HataGoster("TC Kimlik No 11 haneli ve sadece rakamlardan oluşmalıdır.", txtTcNo);
                return false;
            }

            if (!TcKimlikGecerli(tc))
            {
                HataGoster("Geçerli bir TC Kimlik No giriniz.", txtTcNo);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                HataGoster("Ad alanı zorunludur.", txtAd);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                HataGoster("Soyad alanı zorunludur.", txtSoyad);
                return false;
            }

            if (cmbCinsiyet.SelectedIndex == -1)
            {
                HataGoster("Cinsiyet seçimi zorunludur.", cmbCinsiyet);
                return false;
            }

            if (dtpDogumTarihi.Value > DateTime.Today)
            {
                HataGoster("Doğum tarihi bugünden sonraki bir tarih olamaz.", dtpDogumTarihi);
                return false;
            }

            if (dtpDogumTarihi.Value.Year < 1900)
            {
                HataGoster("Geçerli bir doğum tarihi giriniz.", dtpDogumTarihi);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                HataGoster("Telefon numarası zorunludur.", txtTelefon);
                return false;
            }

            if (cmbSehir.SelectedIndex == -1)
            {
                HataGoster("Şehir seçimi zorunludur.", cmbSehir);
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

        private void ApplyRoundedRegion(Control control)
        {
            if (control.Width > 0 && control.Height > 0)
            {
                IntPtr region = CreateRoundRectRgn(0, 0, control.Width + 1, control.Height + 1,
                    CORNER_RADIUS * 2, CORNER_RADIUS * 2);
                SetWindowRgn(control.Handle, region, true);
            }
        }

        private void btnKaydet_MouseEnter(object sender, EventArgs e)
        {
            btnKaydet.BackColor = ButtonHover;
        }

        private void btnKaydet_MouseLeave(object sender, EventArgs e)
        {
            btnKaydet.BackColor = ButtonNormal;
        }
    }
}
