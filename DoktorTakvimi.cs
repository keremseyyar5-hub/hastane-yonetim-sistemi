using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Hastane_Uygulamasi
{
    public partial class DoktorTakvimi : Form
    {
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("user32.dll")]
        private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

        private const int CORNER = 12;

        // --- Renkler ---
        private static readonly Color BgDark      = Color.FromArgb(21, 26, 33);
        private static readonly Color BgInput     = Color.FromArgb(17, 21, 24);
        private static readonly Color FgText      = Color.FromArgb(226, 232, 240);
        private static readonly Color FgLabel     = Color.FromArgb(148, 163, 184);
        private static readonly Color BtnActive   = Color.FromArgb(37, 99, 235);
        private static readonly Color BtnInactive = Color.FromArgb(55, 65, 81);
        private static readonly Color BtnHover    = Color.FromArgb(75, 85, 99);
        private static readonly Color BtnActiveHov= Color.FromArgb(29, 78, 216);
        private static readonly Color CardGreen   = Color.FromArgb(34, 197, 94);
        private static readonly Color CardBlue    = Color.FromArgb(59, 130, 246);
        private static readonly Color CardOrange  = Color.FromArgb(249, 115, 22);
        private static readonly Color GridLine    = Color.FromArgb(30, 40, 52);
        private static readonly Color NonWorkBg   = Color.FromArgb(14, 17, 20);
        private static readonly Color LeaveBg     = Color.FromArgb(30, 18, 18);
        private static readonly Color TodayBg     = Color.FromArgb(37, 99, 235);

        private static readonly string[] GunAdlari =
            { "", "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };
        private static readonly string[] GunKisaltmalari =
            { "", "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz" };

        private const int FIRST_HOUR = 9;
        private const int LAST_HOUR = 17;
        private const int TOTAL_MINUTES = 480;
        private const int PIXELS_PER_HOUR = 240;
        private const int GRID_HEIGHT = 1920;

        private enum GorunumTipi { Gunluk, Haftalik }

        // --- State ---
        private int _doktorId;
        private readonly int _subeId;
        private readonly bool _isDoktor;
        private GorunumTipi _gorunum = GorunumTipi.Haftalik;
        private DateTime _currentDate = DateTime.Today;
        private DateTime _weekStart;

        // --- Kontroller ---
        private Panel pnlUstBar, pnlTakvimGovde, pnlKolonlar;
        private ComboBox cmbDoktor;
        private Label lblDoktorAd, lblTarihAralik;
        private Button btnGunluk, btnHaftalik;
        private Button btnGeri, btnBugun, btnIleri;

        private Panel[] _dayColumns;

        public DoktorTakvimi()
        {
            InitializeComponent();

            if (AktifKullanici.Rol == "Doktor")
            {
                _isDoktor = true;
                _doktorId = AktifKullanici.Id;
                _subeId = AktifKullanici.SubeId;
            }
            else
            {
                _isDoktor = false;
                _subeId = AktifKullanici.SubeId;
            }

            _weekStart = HaftaBaslangici(DateTime.Today);

            UstBarOlustur();
            TakvimGovdeOlustur();
        }

        private void DoktorTakvimi_Load(object sender, EventArgs e)
        {
            if (!_isDoktor)
            {
                DoktorComboDoldur();
            }
            else
            {
                TakvimiYukle();
            }
            OrtalaIcerik();
        }

        private void DoktorTakvimi_Resize(object sender, EventArgs e)
        {
            OrtalaIcerik();
        }

        // ======================== ÜST BAR ========================

        private void UstBarOlustur()
        {
            pnlUstBar = new Panel
            {
                BackColor = BgDark,
                Height = 70
            };
            Controls.Add(pnlUstBar);

            // --- Doktor seçimi / etiket ---
            if (_isDoktor)
            {
                lblDoktorAd = new Label
                {
                    Text = $"Takvimim: Dr. {AktifKullanici.AdSoyad}",
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    AutoSize = true,
                    Location = new Point(20, 18)
                };
                pnlUstBar.Controls.Add(lblDoktorAd);
            }
            else
            {
                cmbDoktor = new ComboBox
                {
                    Location = new Point(20, 18),
                    Size = new Size(260, 30),
                    Font = new Font("Segoe UI", 11F),
                    ForeColor = FgText,
                    BackColor = BgInput,
                    FlatStyle = FlatStyle.Flat,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbDoktor.SelectedIndexChanged += cmbDoktor_SelectedIndexChanged;
                pnlUstBar.Controls.Add(cmbDoktor);
            }

            // --- Günlük / Haftalık toggle ---
            btnGunluk = new Button
            {
                Text = "Günlük",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = FgText,
                BackColor = BtnInactive,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(110, 38),
                Cursor = Cursors.Hand
            };
            btnGunluk.FlatAppearance.BorderSize = 0;
            btnGunluk.Click += btnGunluk_Click;
            DuzenleToggleDugme(btnGunluk);
            pnlUstBar.Controls.Add(btnGunluk);

            btnHaftalik = new Button
            {
                Text = "Haftalık",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = BtnActive,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(110, 38),
                Cursor = Cursors.Hand
            };
            btnHaftalik.FlatAppearance.BorderSize = 0;
            btnHaftalik.Click += btnHaftalik_Click;
            DuzenleToggleDugme(btnHaftalik);
            pnlUstBar.Controls.Add(btnHaftalik);

            // --- Tarih navigasyonu ---
            lblTarihAralik = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true
            };
            pnlUstBar.Controls.Add(lblTarihAralik);

            btnGeri = NavButton("◀", BtnInactive);
            btnGeri.Click += btnGeri_Click;
            pnlUstBar.Controls.Add(btnGeri);

            btnBugun = new Button
            {
                Text = "Bugün",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = FgText,
                BackColor = BtnInactive,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(70, 38),
                Cursor = Cursors.Hand
            };
            btnBugun.FlatAppearance.BorderSize = 0;
            btnBugun.Click += btnBugun_Click;
            btnBugun.MouseEnter += (s, e) => btnBugun.BackColor = BtnHover;
            btnBugun.MouseLeave += (s, e) => btnBugun.BackColor = BtnInactive;
            btnBugun.HandleCreated += (s, e) => Yuvarlat(btnBugun);
            pnlUstBar.Controls.Add(btnBugun);

            btnIleri = NavButton("▶", BtnInactive);
            btnIleri.Click += btnIleri_Click;
            pnlUstBar.Controls.Add(btnIleri);
        }

        private Button NavButton(string text, Color back)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = FgText,
                BackColor = back,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(38, 38),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = BtnHover;
            btn.MouseLeave += (s, e) => btn.BackColor = back;
            btn.HandleCreated += (s, e) => Yuvarlat(btn);
            return btn;
        }

        private void DuzenleToggleDugme(Button btn)
        {
            btn.MouseEnter += (s, e) =>
            {
                if (btn.BackColor != BtnActive)
                    btn.BackColor = BtnHover;
                else
                    btn.BackColor = BtnActiveHov;
            };
            btn.MouseLeave += (s, e) =>
            {
                bool aktif = (btn == btnHaftalik && _gorunum == GorunumTipi.Haftalik) ||
                             (btn == btnGunluk && _gorunum == GorunumTipi.Gunluk);
                btn.BackColor = aktif ? BtnActive : BtnInactive;
                btn.ForeColor = aktif ? Color.White : FgText;
            };
            btn.HandleCreated += (s, e) => Yuvarlat(btn);
        }

        private void ToggleGuncelle()
        {
            bool haftalik = _gorunum == GorunumTipi.Haftalik;
            btnHaftalik.BackColor = haftalik ? BtnActive : BtnInactive;
            btnHaftalik.ForeColor = haftalik ? Color.White : FgText;
            btnGunluk.BackColor = !haftalik ? BtnActive : BtnInactive;
            btnGunluk.ForeColor = !haftalik ? Color.White : FgText;
        }

        // ======================== TAKVİM GÖVDESİ ========================

        private void TakvimGovdeOlustur()
        {
            pnlTakvimGovde = new Panel
            {
                BackColor = BgInput,
                AutoScroll = true
            };
            Controls.Add(pnlTakvimGovde);

            pnlKolonlar = new Panel
            {
                BackColor = Color.Transparent
            };
            pnlTakvimGovde.Controls.Add(pnlKolonlar);
        }

        private void TakvimiYukle()
        {
            if (_doktorId == 0) return;

            pnlKolonlar.Controls.Clear();

            if (_gorunum == GorunumTipi.Haftalik)
                HaftalikTakvimYukle();
            else
                GunlukTakvimYukle();

            TarihLabelGuncelle();
            ToggleGuncelle();
        }

        // ======================== HAFTALIK GÖRÜNÜM ========================

        private void HaftalikTakvimYukle()
        {
            _weekStart = HaftaBaslangici(_currentDate);
            int columnCount = 7;
            DateTime weekEnd = _weekStart.AddDays(6);

            DataTable randevular = null;
            try
            {
                randevular = DatabaseManager.RandevuYonetimiListesi(
                    _weekStart, weekEnd, null, _doktorId, null);
            }
            catch { randevular = new DataTable(); }

            var randevuByDate = GruplaRandevuByDate(randevular);
            var calismaGunleri = DatabaseManager.DoktorCalismaGunleri(_doktorId);

            int availableWidth = Math.Max(pnlTakvimGovde.ClientSize.Width - 25, 1000);
            int columnWidth = (availableWidth - (columnCount - 1) * 4) / columnCount;

            _dayColumns = new Panel[columnCount];

            for (int i = 0; i < columnCount; i++)
            {
                DateTime dayDate = _weekStart.AddDays(i);
                int gun = ((int)dayDate.DayOfWeek == 0) ? 7 : (int)dayDate.DayOfWeek;

                List<DataRow> dayApps = randevuByDate.ContainsKey(dayDate)
                    ? randevuByDate[dayDate] : new List<DataRow>();

                DataTable calismaSaatleri = null;
                try { calismaSaatleri = DatabaseManager.DoktorCalismaSaatleri(_doktorId, dayDate); }
                catch { calismaSaatleri = new DataTable(); }

                bool isCalismaGunu = calismaGunleri.Contains(gun) && calismaSaatleri.Rows.Count > 0;
                bool isIzinli = false;
                if (isCalismaGunu)
                {
                    try { isIzinli = DatabaseManager.DoktorIzinliMi(_doktorId, dayDate); }
                    catch { }
                }
                bool isToday = dayDate.Date == DateTime.Today;

                Panel column = GunKolonuOlustur(dayDate, gun, dayApps, calismaSaatleri,
                    isCalismaGunu, isIzinli, isToday, columnWidth);

                column.Location = new Point(i * (columnWidth + 4), 0);
                pnlKolonlar.Controls.Add(column);
                _dayColumns[i] = column;
            }

            pnlKolonlar.Size = new Size(columnCount * (columnWidth + 4), GRID_HEIGHT + 45);
        }

        // ======================== GÜNLÜK GÖRÜNÜM ========================

        private void GunlukTakvimYukle()
        {
            DateTime dayDate = _currentDate.Date;
            int gun = ((int)dayDate.DayOfWeek == 0) ? 7 : (int)dayDate.DayOfWeek;

            DataTable randevular = null;
            try
            {
                randevular = DatabaseManager.RandevuYonetimiListesi(
                    dayDate, dayDate, null, _doktorId, null);
            }
            catch { randevular = new DataTable(); }

            var dayApps = new List<DataRow>();
            foreach (DataRow row in randevular.Rows)
                dayApps.Add(row);

            DataTable calismaSaatleri = null;
            try { calismaSaatleri = DatabaseManager.DoktorCalismaSaatleri(_doktorId, dayDate); }
            catch { calismaSaatleri = new DataTable(); }

            var calismaGunleri = DatabaseManager.DoktorCalismaGunleri(_doktorId);
            bool isCalismaGunu = calismaGunleri.Contains(gun) && calismaSaatleri.Rows.Count > 0;
            bool isIzinli = false;
            if (isCalismaGunu)
            {
                try { isIzinli = DatabaseManager.DoktorIzinliMi(_doktorId, dayDate); }
                catch { }
            }

            int availableWidth = Math.Max(pnlTakvimGovde.ClientSize.Width - 25, 600);
            int columnWidth = Math.Max(availableWidth, 500);

            _dayColumns = new Panel[1];

            Panel column = GunKolonuOlustur(dayDate, gun, dayApps, calismaSaatleri,
                isCalismaGunu, isIzinli, true, columnWidth);

            column.Location = new Point(0, 0);
            pnlKolonlar.Controls.Add(column);
            _dayColumns[0] = column;

            pnlKolonlar.Size = new Size(columnWidth + 4, GRID_HEIGHT + 45);
        }

        // ======================== GÜN SÜTUNU ========================

        private Panel GunKolonuOlustur(DateTime date, int dayOfWeek,
            List<DataRow> appointments, DataTable workingHours,
            bool isWorkingDay, bool isOnLeave, bool isToday, int columnWidth)
        {
            var panel = new Panel
            {
                Size = new Size(columnWidth, GRID_HEIGHT + 45),
                BackColor = BgInput
            };

            // --- Header ---
            Color headerBg = isToday ? TodayBg : Color.FromArgb(26, 31, 40);
            var header = new Panel
            {
                Size = new Size(columnWidth, 45),
                BackColor = headerBg,
                Location = new Point(0, 0)
            };

            string headerText = $"{GunKisaltmalari[dayOfWeek]} {date:dd MMM}";
            if (isToday) headerText += " • Bugün";

            var lblHeader = new Label
            {
                Text = headerText,
                Font = new Font("Segoe UI", 10F, isToday ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(8, 12)
            };
            header.Controls.Add(lblHeader);
            panel.Controls.Add(header);

            // --- Grid alanı ---
            var gridPanel = new Panel
            {
                Location = new Point(0, 45),
                Size = new Size(columnWidth, GRID_HEIGHT),
                BackColor = isOnLeave ? LeaveBg : (isWorkingDay ? BgInput : NonWorkBg)
            };

            // Hour lines via Paint
            gridPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using (var pen = new Pen(GridLine, 1))
                {
                    for (int hour = FIRST_HOUR; hour <= LAST_HOUR; hour++)
                    {
                        int y = (hour - FIRST_HOUR) * PIXELS_PER_HOUR;
                        g.DrawLine(pen, 0, y, columnWidth, y);
                    }
                }
            };

            // Hour labels
            for (int hour = FIRST_HOUR; hour <= LAST_HOUR; hour++)
            {
                int y = (hour - FIRST_HOUR) * PIXELS_PER_HOUR;
                var lblSaat = new Label
                {
                    Text = $"{hour:D2}:00",
                    Font = new Font("Segoe UI", 7F),
                    ForeColor = FgLabel,
                    BackColor = Color.Transparent,
                    AutoSize = true,
                    Location = new Point(3, y + 2)
                };
                gridPanel.Controls.Add(lblSaat);
            }

            // --- Durum overlay ---
            if (!isWorkingDay || isOnLeave)
            {
                string mesaj = isOnLeave ? "İzinli" : "Çalışma günü değil";
                var lblDurum = new Label
                {
                    Text = mesaj,
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = isOnLeave ? Color.FromArgb(239, 68, 68) : FgLabel,
                    BackColor = Color.Transparent,
                    AutoSize = true,
                    Location = new Point((columnWidth - 150) / 2, GRID_HEIGHT / 2 - 15)
                };
                gridPanel.Controls.Add(lblDurum);
                lblDurum.BringToFront();
            }

            // --- Appointment cards ---
            if (isWorkingDay && !isOnLeave)
            {
                foreach (DataRow row in appointments)
                {
                    string durum = row["Durum"].ToString();
                    if (durum == "Iptal") continue;

                    TimeSpan saat;
                    if (row["Saat"] is TimeSpan ts)
                        saat = ts;
                    else
                        saat = TimeSpan.Parse(row["Saat"].ToString());

                    double minutesFrom9 = (saat.Hours - FIRST_HOUR) * 60 + saat.Minutes;
                    if (minutesFrom9 < 0 || minutesFrom9 >= TOTAL_MINUTES) continue;

                    int durationMin = 15;
                    foreach (DataRow whRow in workingHours.Rows)
                    {
                        var bas = (TimeSpan)whRow["baslangic"];
                        var bit = (TimeSpan)whRow["bitis"];
                        if (saat >= bas && saat < bit)
                        {
                            object sureObj = whRow["randevu_suresi_dk"];
                            if (sureObj != DBNull.Value && sureObj != null)
                                durationMin = Convert.ToInt32(sureObj);
                            break;
                        }
                    }

                    int top = (int)(minutesFrom9 / TOTAL_MINUTES * GRID_HEIGHT);
                    int cardHeight = (int)((double)durationMin / TOTAL_MINUTES * GRID_HEIGHT);
                    if (cardHeight < 30) cardHeight = 30;

                    Panel card = RandevuKartiOlustur(row, top, cardHeight, columnWidth - 6);
                    gridPanel.Controls.Add(card);
                    card.BringToFront();
                }
            }

            panel.Controls.Add(gridPanel);
            return panel;
        }

        // ======================== RANDEVU KARTI ========================

        private Panel RandevuKartiOlustur(DataRow row, int top, int height, int width)
        {
            string hastaAdi = row["HastaAdSoyad"].ToString();
            string durum = row["Durum"].ToString();
            int randevuId = Convert.ToInt32(row["RandevuID"]);
            int hastaId = Convert.ToInt32(row["HastaID"]);

            Color cardColor;
            switch (durum)
            {
                case "Onaylandi":  cardColor = CardGreen;  break;
                case "Tamamlandi": cardColor = CardBlue;   break;
                case "Bekliyor":   cardColor = CardOrange; break;
                default:           cardColor = BtnInactive; break;
            }

            string saatStr = "";
            if (row["Saat"] is TimeSpan ts)
                saatStr = ts.ToString(@"hh\:mm");

            var card = new Panel
            {
                Location = new Point(3, top),
                Size = new Size(width, height),
                BackColor = cardColor,
                Cursor = Cursors.Hand,
                Tag = new CardTag { RandevuId = randevuId, HastaId = hastaId, Durum = durum }
            };

            var lblHasta = new Label
            {
                Text = hastaAdi,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(6, 2),
                AutoSize = true
            };
            card.Controls.Add(lblHasta);

            if (height >= 42)
            {
                var lblSaat = new Label
                {
                    Text = saatStr,
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = Color.FromArgb(255, 255, 255, 210),
                    BackColor = Color.Transparent,
                    Location = new Point(6, 22),
                    AutoSize = true
                };
                card.Controls.Add(lblSaat);
            }

            card.HandleCreated += (s, e) =>
            {
                int d = CORNER * 2;
                IntPtr region = CreateRoundRectRgn(0, 0, card.Width + 1, card.Height + 1, d, d);
                SetWindowRgn(card.Handle, region, true);
            };

            card.Click += RandevuKarti_Click;
            card.DoubleClick += RandevuKarti_DoubleClick;
            foreach (Control c in card.Controls)
            {
                c.Click += RandevuKarti_Click;
                c.DoubleClick += RandevuKarti_DoubleClick;
            }

            return card;
        }

        // ======================== KART ETKİLEŞİMİ ========================

        private void RandevuKarti_Click(object sender, EventArgs e)
        {
            var card = sender as Panel ?? ((Control)sender).Parent as Panel;
            if (card == null) return;
            var tag = card.Tag as CardTag;
            if (tag == null) return;

            if (tag.Durum == "Bekliyor" && !_isDoktor)
            {
                var sonuc = MessageBox.Show(
                    $"Randevuyu onaylamak istiyor musunuz?",
                    "Randevu Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (sonuc == DialogResult.Yes)
                {
                    if (DatabaseManager.RandevuOnayla(tag.RandevuId, AktifKullanici.Id))
                        TakvimiYukle();
                    else
                        MessageBox.Show("Randevu onaylanırken bir hata oluştu.",
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (tag.Durum == "Onaylandi" && !_isDoktor)
            {
                var sonuc = MessageBox.Show(
                    $"Randevuyu iptal etmek istiyor musunuz?\n\nİptal edilen randevu bir daha aktif edilemez.",
                    "Randevu İptal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (sonuc == DialogResult.Yes)
                {
                    if (DatabaseManager.RandevuIptalEt(tag.RandevuId, AktifKullanici.Id, out string hata))
                        TakvimiYukle();
                    else
                        MessageBox.Show(string.IsNullOrEmpty(hata) ? "İptal başarısız." : hata,
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RandevuKarti_DoubleClick(object sender, EventArgs e)
        {
            var card = sender as Panel ?? ((Control)sender).Parent as Panel;
            if (card == null) return;
            var tag = card.Tag as CardTag;
            if (tag == null || tag.HastaId == 0) return;

            using (var frm = new HastaProfilForm(tag.HastaId))
            {
                var screen = Screen.FromControl(this).WorkingArea;
                frm.Width = (int)(screen.Width * 0.75);
                frm.Height = (int)(screen.Height * 0.85);
                frm.ShowDialog(this);
            }
        }

        // ======================== NAVİGASYON ========================

        private void btnGeri_Click(object sender, EventArgs e)
        {
            int delta = _gorunum == GorunumTipi.Haftalik ? 7 : 1;
            _currentDate = _currentDate.AddDays(-delta);
            TakvimiYukle();
            OrtalaIcerik();
        }

        private void btnIleri_Click(object sender, EventArgs e)
        {
            int delta = _gorunum == GorunumTipi.Haftalik ? 7 : 1;
            _currentDate = _currentDate.AddDays(delta);
            TakvimiYukle();
            OrtalaIcerik();
        }

        private void btnBugun_Click(object sender, EventArgs e)
        {
            _currentDate = DateTime.Today;
            _weekStart = HaftaBaslangici(DateTime.Today);
            TakvimiYukle();
            OrtalaIcerik();
        }

        private void btnGunluk_Click(object sender, EventArgs e)
        {
            _gorunum = GorunumTipi.Gunluk;
            TakvimiYukle();
            OrtalaIcerik();
        }

        private void btnHaftalik_Click(object sender, EventArgs e)
        {
            _gorunum = GorunumTipi.Haftalik;
            TakvimiYukle();
            OrtalaIcerik();
        }

        // ======================== DOKTOR COMBO ========================

        private void DoktorComboDoldur()
        {
            try
            {
                DataTable dt = DatabaseManager.TumDoktorlar(null, _subeId);
                if (dt.Rows.Count > 0)
                {
                    cmbDoktor.DataSource = dt;
                    cmbDoktor.DisplayMember = "adsoyad";
                    cmbDoktor.ValueMember = "id";
                    // İlk doktoru seç
                    if (dt.Rows.Count > 0)
                    {
                        cmbDoktor.SelectedIndex = 0;
                        _doktorId = Convert.ToInt32(dt.Rows[0]["id"]);
                        TakvimiYukle();
                        OrtalaIcerik();
                    }
                }
            }
            catch { cmbDoktor.DataSource = null; }
        }

        private void cmbDoktor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDoktor.SelectedValue == null ||
                cmbDoktor.SelectedValue == DBNull.Value ||
                cmbDoktor.SelectedValue is DataRowView) return;

            try
            {
                _doktorId = Convert.ToInt32(cmbDoktor.SelectedValue);
                TakvimiYukle();
                OrtalaIcerik();
            }
            catch { }
        }

        // ======================== YERLEŞİM ========================

        private void OrtalaIcerik()
        {
            int formW = ClientSize.Width;
            int formH = ClientSize.Height;

            lblBaslik.Location = new Point(25, 10);

            pnlUstBar.Location = new Point(0, 35);
            pnlUstBar.Size = new Size(formW, 65);

            // Doktor combo/label
            if (_isDoktor && lblDoktorAd != null)
                lblDoktorAd.Location = new Point(20, 15);
            else if (!_isDoktor && cmbDoktor != null)
                cmbDoktor.Location = new Point(20, 14);

            // Toggle
            int toggleCenterX = (formW - (btnGunluk.Width + btnHaftalik.Width + 6)) / 2;
            btnGunluk.Location = new Point(toggleCenterX, 12);
            btnHaftalik.Location = new Point(btnGunluk.Right + 6, 12);

            // Nav
            lblTarihAralik.AutoSize = true;
            int navRight = formW - 20;
            btnIleri.Location = new Point(navRight - btnIleri.Width, 12);
            btnBugun.Location = new Point(btnIleri.Left - btnBugun.Width - 5, 12);
            lblTarihAralik.Location = new Point(btnBugun.Left - lblTarihAralik.PreferredWidth - 10, 18);
            btnGeri.Location = new Point(lblTarihAralik.Left - btnGeri.Width - 10, 12);

            // Calendar body
            int calendarTop = pnlUstBar.Bottom + 4;
            pnlTakvimGovde.Location = new Point(0, calendarTop);
            pnlTakvimGovde.Size = new Size(formW, formH - calendarTop);

            // Recalculate column widths
            if (_dayColumns != null && _dayColumns.Length > 0)
            {
                int availableWidth = Math.Max(pnlTakvimGovde.ClientSize.Width - 25, _dayColumns.Length > 1 ? 1000 : 500);
                int colGap = _dayColumns.Length > 1 ? 4 : 0;
                int colCount = _dayColumns.Length;
                int colW = (availableWidth - (colCount - 1) * colGap) / colCount;
                if (_dayColumns.Length == 1)
                    colW = Math.Max(colW, 500);

                for (int i = 0; i < _dayColumns.Length; i++)
                {
                    _dayColumns[i].Width = colW;
                    _dayColumns[i].Location = new Point(i * (colW + colGap), 0);
                    // Update header width
                    if (_dayColumns[i].Controls.Count > 0 && _dayColumns[i].Controls[0] is Panel header)
                        header.Width = colW;
                    // Update grid panel width
                    if (_dayColumns[i].Controls.Count > 1 && _dayColumns[i].Controls[1] is Panel grid)
                        grid.Width = colW;
                    // Update cards width
                    if (_dayColumns[i].Controls.Count > 1 && _dayColumns[i].Controls[1] is Panel grid2)
                    {
                        foreach (Control c in grid2.Controls)
                        {
                            if (c is Panel card && card.Tag is CardTag)
                                card.Width = colW - 6;
                        }
                    }
                }
                pnlKolonlar.Size = new Size(colCount * (colW + colGap), GRID_HEIGHT + 45);
            }
        }

        // ======================== YARDIMCI ========================

        private void TarihLabelGuncelle()
        {
            if (_gorunum == GorunumTipi.Gunluk)
            {
                int gun = ((int)_currentDate.DayOfWeek == 0) ? 7 : (int)_currentDate.DayOfWeek;
                lblTarihAralik.Text = $"{GunAdlari[gun]}, {_currentDate:dd MMMM yyyy}";
            }
            else
            {
                DateTime weekEnd = _weekStart.AddDays(6);
                lblTarihAralik.Text = $"{_weekStart:dd MMM} - {weekEnd:dd MMM yyyy}";
            }
        }

        private static DateTime HaftaBaslangici(DateTime date)
        {
            int diff = (7 + ((int)date.DayOfWeek - 1)) % 7;
            return date.AddDays(-diff).Date;
        }

        private Dictionary<DateTime, List<DataRow>> GruplaRandevuByDate(DataTable dt)
        {
            var dict = new Dictionary<DateTime, List<DataRow>>();
            foreach (DataRow row in dt.Rows)
            {
                DateTime date = Convert.ToDateTime(row["Tarih"]).Date;
                if (!dict.ContainsKey(date))
                    dict[date] = new List<DataRow>();
                dict[date].Add(row);
            }
            return dict;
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

        private class CardTag
        {
            public int RandevuId;
            public int HastaId;
            public string Durum;
        }
    }
}
