using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Hastane_Uygulamasi
{
    public partial class SekreterPaneli : Form
    {
        private readonly List<Button> _navButtons;
        private Form _currentContent;
        private static readonly Color SidebarBg     = Color.FromArgb(21, 26, 33);
        private static readonly Color NavInactive   = Color.FromArgb(148, 163, 184);
        private static readonly Color NavActiveBg   = Color.FromArgb(37, 99, 235);
        private static readonly Color NavHoverBg    = Color.FromArgb(30, 40, 52);

        public SekreterPaneli()
        {
            InitializeComponent();

            _navButtons = new List<Button>
            {
                btn_ana_sayfa,
                btn_hasta_kayit,
                btn_hasta_arama,
                btn_randevu_yonetimi,
                btn_doktor_takvimi
            };

            foreach (var btn in _navButtons)
            {
                btn.BackColor = SidebarBg;
                btn.MouseEnter += NavButton_MouseEnter;
                btn.MouseLeave += NavButton_MouseLeave;
            }

            btn_cikis.BackColor = SidebarBg;
            btn_cikis.MouseEnter += (s, e) => btn_cikis.BackColor = NavHoverBg;
            btn_cikis.MouseLeave += (s, e) => btn_cikis.BackColor = SidebarBg;
        }

        private void SekreterPaneli_Load(object sender, EventArgs e)
        {
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;

            SetActiveButton(btn_ana_sayfa);
            LoadContentForm(new SekreterPaneliAnasayfa());
        }

        private void LoadContentForm(Form form)
        {
            if (_currentContent != null)
            {
                content_panel.Controls.Remove(_currentContent);
                _currentContent.Dispose();
            }

            content_placeholder.Visible = false;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            content_panel.Controls.Add(form);
            form.Show();
            _currentContent = form;
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            var clicked = (Button)sender;
            SetActiveButton(clicked);

            if (_currentContent != null)
            {
                content_panel.Controls.Remove(_currentContent);
                _currentContent.Dispose();
                _currentContent = null;
            }

            if (clicked == btn_ana_sayfa)
            {
                LoadContentForm(new SekreterPaneliAnasayfa());
            }
            else if (clicked == btn_hasta_kayit)
            {
                LoadContentForm(new HastaKayitForm());
            }
            else if (clicked == btn_hasta_arama)
            {
                var hastaArama = new HastaArama();
                hastaArama.YeniHastaIstegi += (s, ev) =>
                {
                    SetActiveButton(btn_hasta_kayit);
                    LoadContentForm(new HastaKayitForm());
                };
                hastaArama.RandevuOlusturIstegi += (hastaId, adSoyad) =>
                {
                    using (var frm = new RandevuForm(hastaId, adSoyad))
                    {
                        var screen = Screen.FromControl(this).WorkingArea;
                        frm.Width = (int)(screen.Width * 0.8);
                        frm.Height = (int)(screen.Height * 0.8);
                        frm.ShowDialog(this);
                    }
                };
                LoadContentForm(hastaArama);
            }
            else
            {
                content_placeholder.Visible = true;
                if (clicked == btn_randevu_yonetimi)
                    LoadContentForm(new RandevuYonetimi());
                else if (clicked == btn_doktor_takvimi)
                    LoadContentForm(new DoktorTakvimi());
            }
        }

        private void SetActiveButton(Button active)
        {
            foreach (var btn in _navButtons)
            {
                bool isActive = btn == active;
                btn.BackColor = isActive ? NavActiveBg : SidebarBg;
                btn.ForeColor = isActive ? Color.White : NavInactive;
                btn.Font = new Font(btn.Font, isActive ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void NavButton_MouseEnter(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            if (!IsActive(btn))
                btn.BackColor = NavHoverBg;
        }

        private void NavButton_MouseLeave(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            if (!IsActive(btn))
                btn.BackColor = SidebarBg;
        }

        private bool IsActive(Button btn)
        {
            return btn.BackColor == NavActiveBg;
        }

        private void btn_cikis_Click(object sender, EventArgs e)
        {
            AktifKullanici.OturumKapat();
            Close();
        }

        private void content_placeholder_Click(object sender, EventArgs e)
        {

        }
    }
}
