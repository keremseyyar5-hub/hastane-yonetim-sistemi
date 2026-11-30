using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Hastane_Uygulamasi
{
    public partial class RandevuForm : Form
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

        private Button btnKapat;

        private readonly int _hastaId;
        private readonly string _hastaAdSoyad;
        private bool _tarihGuncelleniyor;
        private readonly bool _isDoktor;

        private static readonly string[] GunAdlari =
            { "", "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz" };

        private const int LABEL_X = 70;
        private const int CONTROL_X = 220;
        private const int CONTROL_WIDTH = 580;

        private const int SLOT_CORNER = 14;

        private static readonly Color SlotAvailableBg     = Color.FromArgb(59, 130, 246);
        private static readonly Color SlotAvailableHover  = Color.FromArgb(37, 99, 235);
        private static readonly Color SlotAvailableText   = Color.White;
        private static readonly Color SlotTakenBack       = Color.FromArgb(30, 35, 40);
        private static readonly Color SlotTakenBorder     = Color.FromArgb(50, 55, 60);
        private static readonly Color SlotTakenText       = Color.FromArgb(80, 85, 90);
        private static readonly Color SlotPastBack        = Color.FromArgb(24, 28, 32);
        private static readonly Color SlotPastText        = Color.FromArgb(60, 65, 70);

        private static readonly TimeSpan IlkSaat = new TimeSpan(9, 0, 0);
        private static readonly TimeSpan SonSaat = new TimeSpan(16, 30, 0);
        private static readonly TimeSpan Aralik = TimeSpan.FromMinutes(30);

        public RandevuForm(int hastaId, string hastaAdSoyad)
        {
            InitializeComponent();
            _hastaId = hastaId;
            _hastaAdSoyad = hastaAdSoyad;
            _isDoktor = AktifKullanici.Rol == "Doktor";

            btnKapat = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(239, 68, 68),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(38, 38),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => Close();
            btnKapat.MouseEnter += (s, e) => btnKapat.BackColor = Color.FromArgb(220, 38, 38);
            btnKapat.MouseLeave += (s, e) => btnKapat.BackColor = Color.FromArgb(239, 68, 68);
            btnKapat.HandleCreated += (s, e) =>
            {
                int d = 16;
                IntPtr region = CreateRoundRectRgn(0, 0, btnKapat.Width + 1, btnKapat.Height + 1, d, d);
                SetWindowRgn(btnKapat.Handle, region, true);
            };
            Controls.Add(btnKapat);
            btnKapat.BringToFront();

            MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
                }
            };
        }

        private void RandevuForm_Resize(object sender, EventArgs e)
        {
            OrtalaIcerik();
        }

        private void OrtalaIcerik()
        {
            int formGenislik = ClientSize.Width;
            int icerikGenislik = CONTROL_X + CONTROL_WIDTH + 70;
            int offsetX = (formGenislik - icerikGenislik) / 2;
            if (offsetX < 0) offsetX = 0;

            lblBaslik.Left = LABEL_X + offsetX;
            lblHasta.Left = LABEL_X + offsetX;
            lblSube.Left = LABEL_X + offsetX;
            cmbSube.Left = CONTROL_X + offsetX;
            lblPoliklinik.Left = LABEL_X + offsetX;
            cmbPoliklinik.Left = CONTROL_X + offsetX;
            lblDoktor.Left = LABEL_X + offsetX;
            cmbDoktor.Left = CONTROL_X + offsetX;
            lblTarih.Left = LABEL_X + offsetX;
            dtpTarih.Left = CONTROL_X + offsetX;
            lblCalismaGunleri.Left = CONTROL_X + offsetX;
            lblSikayet.Left = LABEL_X + offsetX;
            rtbSikayet.Left = CONTROL_X + offsetX;
            lblSlotBaslik.Left = LABEL_X + offsetX;
            pnlSlotlar.Left = CONTROL_X + offsetX;

            btnKapat.Left = ClientSize.Width - btnKapat.Width - 12;
            btnKapat.Top = 12;
        }

        private void RandevuForm_Load(object sender, EventArgs e)
        {
            lblHasta.Text = $"Hasta: {_hastaAdSoyad}";

            dtpTarih.MinDate = DateTime.Today;
            dtpTarih.Value = DateTime.Today;

            if (_isDoktor)
            {
                DoktorModuYukle();
            }
            else
            {
                SubeleriYukle();
            }

            OrtalaIcerik();
        }

        private void DoktorModuYukle()
        {
            int subeId = DatabaseManager.PersonelSubeId(AktifKullanici.Id);
            int klinikId = DatabaseManager.DoktorKlinikId(AktifKullanici.Id);

            // Sube combosu (tek secenek)
            if (subeId > 0)
            {
                var dtSube = new DataTable();
                dtSube.Columns.Add("id", typeof(int));
                dtSube.Columns.Add("ad", typeof(string));
                dtSube.Rows.Add(subeId, DatabaseManager.SubeAdi(subeId));
                cmbSube.DataSource = dtSube;
                cmbSube.DisplayMember = "ad";
                cmbSube.ValueMember = "id";
                cmbSube.SelectedIndex = 0;
            }
            cmbSube.Enabled = false;

            // Poliklinik combosu (tek secenek)
            if (klinikId > 0)
            {
                var dtPol = new DataTable();
                dtPol.Columns.Add("id", typeof(int));
                dtPol.Columns.Add("ad", typeof(string));
                dtPol.Rows.Add(klinikId, DatabaseManager.PoliklinikAdi(klinikId));
                cmbPoliklinik.DataSource = dtPol;
                cmbPoliklinik.DisplayMember = "ad";
                cmbPoliklinik.ValueMember = "id";
                cmbPoliklinik.SelectedIndex = 0;
            }
            cmbPoliklinik.Enabled = false;

            // Doktor combosu (tek secenek - kendisi) - her zaman calisir
            var dtDoktor = new DataTable();
            dtDoktor.Columns.Add("id", typeof(int));
            dtDoktor.Columns.Add("adsoyad", typeof(string));
            dtDoktor.Rows.Add(AktifKullanici.Id, AktifKullanici.AdSoyad);
            cmbDoktor.DataSource = dtDoktor;
            cmbDoktor.DisplayMember = "adsoyad";
            cmbDoktor.ValueMember = "id";
            cmbDoktor.SelectedIndex = 0;
            cmbDoktor.Enabled = false;
        }

        private void SubeleriYukle()
        {
            try
            {
                DataTable dt = DatabaseManager.SubeListesi();
                cmbSube.DataSource = dt;
                cmbSube.DisplayMember = "ad";
                cmbSube.ValueMember = "id";
                cmbSube.SelectedIndex = -1;
            }
            catch
            {
                cmbSube.DataSource = null;
            }
        }

        private void cmbSube_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isDoktor) return;
            if (cmbSube.SelectedIndex == -1 || !(cmbSube.SelectedItem is DataRowView drv))
            {
                cmbPoliklinik.DataSource = null;
                cmbDoktor.DataSource = null;
                SlotlariTemizle();
                return;
            }

            int subeId = Convert.ToInt32(drv["id"]);
            try
            {
                DataTable dt = DatabaseManager.PoliklinikListesi(subeId);
                cmbPoliklinik.DataSource = dt;
                cmbPoliklinik.DisplayMember = "ad";
                cmbPoliklinik.ValueMember = "id";
                cmbPoliklinik.SelectedIndex = -1;
            }
            catch
            {
                cmbPoliklinik.DataSource = null;
            }

            cmbDoktor.DataSource = null;
            SlotlariTemizle();
        }

        private void cmbPoliklinik_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isDoktor) return;
            if (cmbPoliklinik.SelectedIndex == -1 || !(cmbPoliklinik.SelectedItem is DataRowView drv))
            {
                cmbDoktor.DataSource = null;
                SlotlariTemizle();
                return;
            }

            int poliklinikId = Convert.ToInt32(drv["id"]);
            try
            {
                DataTable dt = DatabaseManager.DoktorListesi(poliklinikId);
                cmbDoktor.DataSource = dt;
                cmbDoktor.DisplayMember = "adsoyad";
                cmbDoktor.ValueMember = "id";
                cmbDoktor.SelectedIndex = -1;
            }
            catch
            {
                cmbDoktor.DataSource = null;
            }

            SlotlariTemizle();
        }

        private void cmbDoktor_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalismaGunleriLabelGuncelle();
            TarihiDogrula();
            SlotlariYukle();
        }

        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
            if (_tarihGuncelleniyor)
            {
                SlotlariYukle();
                return;
            }

            TarihiDogrula();
            SlotlariYukle();
        }

        private void dtpTarih_KeyDown(object sender, KeyEventArgs e)
        {
            e.SuppressKeyPress = true;
        }

        private void TarihiDogrula()
        {
            int doktorId = SeciliDoktorId();
            if (doktorId == 0) return;

            DateTime secilen = dtpTarih.Value.Date;
            int gun = HaftaninGunu(secilen);

            var calismaGunleri = DatabaseManager.DoktorCalismaGunleri(doktorId);
            bool calismaGunu = calismaGunleri.Contains(gun);
            bool izinli = DatabaseManager.DoktorIzinliMi(doktorId, secilen);

            if (calismaGunu && !izinli) return;

            DateTime yeniTarih = EnYakinGecerliTarih(doktorId, calismaGunleri, secilen);
            if (yeniTarih != secilen)
            {
                _tarihGuncelleniyor = true;
                dtpTarih.Value = yeniTarih;
                _tarihGuncelleniyor = false;
            }
        }

        private DateTime EnYakinGecerliTarih(int doktorId, HashSet<int> calismaGunleri, DateTime itibaren)
        {
            DateTime tarih = itibaren < DateTime.Today ? DateTime.Today : itibaren;
            int maxGun = 365;
            while (maxGun-- > 0)
            {
                int gun = HaftaninGunu(tarih);
                if (calismaGunleri.Contains(gun) && !DatabaseManager.DoktorIzinliMi(doktorId, tarih))
                    return tarih;
                tarih = tarih.AddDays(1);
            }
            return itibaren;
        }

        private void CalismaGunleriLabelGuncelle()
        {
            int doktorId = SeciliDoktorId();
            if (doktorId == 0)
            {
                lblCalismaGunleri.Text = "";
                return;
            }

            var gunler = DatabaseManager.DoktorCalismaGunleri(doktorId);
            if (gunler.Count == 0)
            {
                lblCalismaGunleri.Text = "Doktorun çalışma takvimi bulunamadı";
                return;
            }

            var gunAdlari = new List<string>();
            foreach (int g in gunler.OrderBy(g => g))
            {
                if (g >= 1 && g <= 7)
                    gunAdlari.Add(GunAdlari[g]);
            }
            lblCalismaGunleri.Text = "Çalışma günleri: " + string.Join(", ", gunAdlari);
        }

        private static int HaftaninGunu(DateTime tarih)
        {
            return ((int)tarih.DayOfWeek == 0) ? 7 : (int)tarih.DayOfWeek;
        }

        private int SeciliDoktorId()
        {
            if (cmbDoktor.SelectedIndex == -1 || !(cmbDoktor.SelectedItem is DataRowView drv))
                return 0;
            return Convert.ToInt32(drv["id"]);
        }

        private void SlotlariTemizle()
        {
            pnlSlotlar.Controls.Clear();
            pnlSlotlar.RowCount = 0;
            lblSlotBaslik.Text = "Müsait Randevu Saatleri";
        }

        private void SlotlariYukle()
        {
            pnlSlotlar.Controls.Clear();
            pnlSlotlar.RowCount = 0;
            pnlSlotlar.ColumnStyles.Clear();
            for (int i = 0; i < 4; i++)
                pnlSlotlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            int doktorId = SeciliDoktorId();
            if (doktorId == 0)
            {
                lblSlotBaslik.Text = "Müsait Randevu Saatleri";
                return;
            }

            DateTime tarih = dtpTarih.Value.Date;

            var calismaSaatleri = DatabaseManager.DoktorCalismaSaatleri(doktorId, tarih);
            if (calismaSaatleri.Rows.Count == 0)
            {
                lblSlotBaslik.Text = "Doktor bu gün çalışmamaktadır";
                return;
            }

            if (DatabaseManager.DoktorIzinliMi(doktorId, tarih))
            {
                lblSlotBaslik.Text = "Doktor bu tarihte izinlidir";
                return;
            }

            var doluSaatler = DatabaseManager.DoluRandevuSaatleri(doktorId, tarih);
            var doluSet = new HashSet<TimeSpan>(doluSaatler);

            lblSlotBaslik.Text = "Müsait Randevu Saatleri";

            int index = 0;
            for (var slot = IlkSaat; slot <= SonSaat; slot = slot.Add(Aralik))
            {
                bool musait = false;
                foreach (DataRow row in calismaSaatleri.Rows)
                {
                    var bas = (TimeSpan)row["baslangic"];
                    var bit = (TimeSpan)row["bitis"];
                    if (slot >= bas && slot.Add(Aralik) <= bit)
                    {
                        musait = true;
                        break;
                    }
                }

                if (!musait) continue;

                bool dolu = doluSet.Contains(slot);
                bool gecmis = tarih.Add(slot) <= DateTime.Now;

                var btn = new Button
                {
                    Text = slot.ToString(@"hh\:mm"),
                    Size = new Size(140, 56),
                    Margin = new Padding(6),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    Cursor = (dolu || gecmis) ? Cursors.Default : Cursors.Hand,
                    Enabled = !dolu && !gecmis,
                    Tag = slot,
                    Anchor = AnchorStyles.None
                };

                btn.FlatAppearance.BorderSize = 0;

                if (dolu)
                {
                    btn.BackColor = SlotTakenBack;
                    btn.ForeColor = SlotTakenText;
                    btn.FlatAppearance.BorderColor = SlotTakenBorder;
                    btn.FlatAppearance.BorderSize = 1;
                }
                else if (gecmis)
                {
                    btn.BackColor = SlotPastBack;
                    btn.ForeColor = SlotPastText;
                    btn.FlatAppearance.BorderColor = SlotTakenBorder;
                    btn.FlatAppearance.BorderSize = 1;
                }
                else
                {
                    btn.BackColor = SlotAvailableBg;
                    btn.ForeColor = SlotAvailableText;
                    btn.Click += SlotBtn_Click;
                    btn.MouseEnter += (s, e) =>
                    {
                        btn.BackColor = SlotAvailableHover;
                    };
                    btn.MouseLeave += (s, e) =>
                    {
                        btn.BackColor = SlotAvailableBg;
                    };
                }

                btn.HandleCreated += (s, e) =>
                {
                    int d = SLOT_CORNER * 2;
                    IntPtr region = CreateRoundRectRgn(0, 0, btn.Width + 1, btn.Height + 1, d, d);
                    SetWindowRgn(btn.Handle, region, true);
                };

                int gridRow = index / 4;
                int gridCol = index % 4;

                if (pnlSlotlar.RowCount <= gridRow)
                    pnlSlotlar.RowCount = gridRow + 1;

                pnlSlotlar.Controls.Add(btn, gridCol, gridRow);
                index++;
            }

            if (pnlSlotlar.Controls.Count == 0)
                lblSlotBaslik.Text = "Bu gün için müsait randevu saati bulunamadı";
        }

        private void SlotBtn_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var saat = (TimeSpan)btn.Tag;
            int doktorId = SeciliDoktorId();
            if (doktorId == 0) return;

            DateTime randevuTarihi = dtpTarih.Value.Date.Add(saat);

            if (randevuTarihi <= DateTime.Now)
            {
                MessageBox.Show("Geçmiş bir tarih/saat için randevu oluşturulamaz.",
                    "Geçersiz Saat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SlotlariYukle();
                return;
            }

            // --- C# is kurallari ---

            if (DatabaseManager.HastaAktifRandevuVarMi(_hastaId, doktorId))
            {
                MessageBox.Show(
                    "Bu hastanın aynı poliklinikte zaten aktif (Bekliyor/Onaylandı) bir randevusu bulunmaktadır.\n" +
                    "Mevcut randevu sonuçlanmadan (Tamamlandı/İptal) yenisini oluşturamazsınız.",
                    "Aktif Randevu Mevcut", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DatabaseManager.DoktorIzinliMi(doktorId, randevuTarihi))
            {
                MessageBox.Show("Doktor bu tarihte izinlidir. Lütfen başka bir tarih seçin.",
                    "Doktor İzinli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- Onay ---

            var sonuc = MessageBox.Show(
                $"Randevuyu onaylıyor musunuz?\n\n" +
                $"Hasta: {_hastaAdSoyad}\n" +
                $"Tarih: {randevuTarihi:dd.MM.yyyy dddd}\n" +
                $"Saat: {saat:hh\\:mm}",
                "Randevu Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc != DialogResult.Yes) return;

            string sikayet = rtbSikayet.Text.Trim();

            try
            {
                int yeniId = DatabaseManager.RandevuKaydet(_hastaId, doktorId, randevuTarihi, sikayet);

                if (yeniId > 0)
                {
                    MessageBox.Show($"Randevu başarıyla oluşturuldu.\nRandevu No: {yeniId}",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SlotlariYukle();
                }
                else
                {
                    MessageBox.Show("Randevu oluşturulurken bir hata oluştu. Lütfen tekrar deneyin.",
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1644)
            {
                MessageBox.Show(ex.Message, "Randevu Reddedildi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SlotlariYukle();
            }
        }
    }
}
