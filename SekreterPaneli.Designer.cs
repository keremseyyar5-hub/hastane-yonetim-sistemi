namespace Hastane_Uygulamasi
{
    partial class SekreterPaneli
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.sidebar_panel = new System.Windows.Forms.Panel();
            this.btn_cikis = new System.Windows.Forms.Button();
            this.sidebar_alt_bosluk = new System.Windows.Forms.Panel();
            this.btn_doktor_takvimi = new System.Windows.Forms.Button();
            this.btn_randevu_yonetimi = new System.Windows.Forms.Button();
            this.btn_hasta_arama = new System.Windows.Forms.Button();
            this.btn_hasta_kayit = new System.Windows.Forms.Button();
            this.btn_ana_sayfa = new System.Windows.Forms.Button();
            this.sidebar_baslik = new System.Windows.Forms.Label();
            this.content_panel = new System.Windows.Forms.Panel();
            this.content_placeholder = new System.Windows.Forms.Label();
            this.sidebar_panel.SuspendLayout();
            this.content_panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebar_panel
            // 
            this.sidebar_panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(26)))), ((int)(((byte)(33)))));
            this.sidebar_panel.Controls.Add(this.btn_cikis);
            this.sidebar_panel.Controls.Add(this.sidebar_alt_bosluk);
            this.sidebar_panel.Controls.Add(this.btn_doktor_takvimi);
            this.sidebar_panel.Controls.Add(this.btn_randevu_yonetimi);
            this.sidebar_panel.Controls.Add(this.btn_hasta_arama);
            this.sidebar_panel.Controls.Add(this.btn_hasta_kayit);
            this.sidebar_panel.Controls.Add(this.btn_ana_sayfa);
            this.sidebar_panel.Controls.Add(this.sidebar_baslik);
            this.sidebar_panel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar_panel.Location = new System.Drawing.Point(0, 0);
            this.sidebar_panel.Name = "sidebar_panel";
            this.sidebar_panel.Size = new System.Drawing.Size(240, 681);
            this.sidebar_panel.TabIndex = 0;
            // 
            // btn_cikis
            // 
            this.btn_cikis.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_cikis.FlatAppearance.BorderSize = 0;
            this.btn_cikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cikis.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btn_cikis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.btn_cikis.Location = new System.Drawing.Point(0, 633);
            this.btn_cikis.Name = "btn_cikis";
            this.btn_cikis.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_cikis.Size = new System.Drawing.Size(240, 48);
            this.btn_cikis.TabIndex = 6;
            this.btn_cikis.Text = "Çıkış Yap";
            this.btn_cikis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_cikis.UseVisualStyleBackColor = true;
            this.btn_cikis.Click += new System.EventHandler(this.btn_cikis_Click);
            // 
            // sidebar_alt_bosluk
            // 
            this.sidebar_alt_bosluk.Dock = System.Windows.Forms.DockStyle.Top;
            this.sidebar_alt_bosluk.Location = new System.Drawing.Point(0, 315);
            this.sidebar_alt_bosluk.Name = "sidebar_alt_bosluk";
            this.sidebar_alt_bosluk.Size = new System.Drawing.Size(240, 48);
            this.sidebar_alt_bosluk.TabIndex = 5;
            // 
            // btn_doktor_takvimi
            // 
            this.btn_doktor_takvimi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_doktor_takvimi.FlatAppearance.BorderSize = 0;
            this.btn_doktor_takvimi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_doktor_takvimi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btn_doktor_takvimi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btn_doktor_takvimi.Location = new System.Drawing.Point(0, 267);
            this.btn_doktor_takvimi.Name = "btn_doktor_takvimi";
            this.btn_doktor_takvimi.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_doktor_takvimi.Size = new System.Drawing.Size(240, 48);
            this.btn_doktor_takvimi.TabIndex = 4;
            this.btn_doktor_takvimi.Text = "Doktor Takvimi";
            this.btn_doktor_takvimi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_doktor_takvimi.UseVisualStyleBackColor = true;
            this.btn_doktor_takvimi.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btn_randevu_yonetimi
            // 
            this.btn_randevu_yonetimi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_randevu_yonetimi.FlatAppearance.BorderSize = 0;
            this.btn_randevu_yonetimi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_randevu_yonetimi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btn_randevu_yonetimi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btn_randevu_yonetimi.Location = new System.Drawing.Point(0, 219);
            this.btn_randevu_yonetimi.Name = "btn_randevu_yonetimi";
            this.btn_randevu_yonetimi.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_randevu_yonetimi.Size = new System.Drawing.Size(240, 48);
            this.btn_randevu_yonetimi.TabIndex = 3;
            this.btn_randevu_yonetimi.Text = "Randevu Yönetimi";
            this.btn_randevu_yonetimi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_randevu_yonetimi.UseVisualStyleBackColor = true;
            this.btn_randevu_yonetimi.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btn_hasta_arama
            // 
            this.btn_hasta_arama.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_hasta_arama.FlatAppearance.BorderSize = 0;
            this.btn_hasta_arama.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_hasta_arama.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btn_hasta_arama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btn_hasta_arama.Location = new System.Drawing.Point(0, 171);
            this.btn_hasta_arama.Name = "btn_hasta_arama";
            this.btn_hasta_arama.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_hasta_arama.Size = new System.Drawing.Size(240, 48);
            this.btn_hasta_arama.TabIndex = 2;
            this.btn_hasta_arama.Text = "Hasta Arama";
            this.btn_hasta_arama.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_hasta_arama.UseVisualStyleBackColor = true;
            this.btn_hasta_arama.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btn_hasta_kayit
            // 
            this.btn_hasta_kayit.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_hasta_kayit.FlatAppearance.BorderSize = 0;
            this.btn_hasta_kayit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_hasta_kayit.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btn_hasta_kayit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btn_hasta_kayit.Location = new System.Drawing.Point(0, 123);
            this.btn_hasta_kayit.Name = "btn_hasta_kayit";
            this.btn_hasta_kayit.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_hasta_kayit.Size = new System.Drawing.Size(240, 48);
            this.btn_hasta_kayit.TabIndex = 1;
            this.btn_hasta_kayit.Text = "Hasta Kayıt";
            this.btn_hasta_kayit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_hasta_kayit.UseVisualStyleBackColor = true;
            this.btn_hasta_kayit.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btn_ana_sayfa
            // 
            this.btn_ana_sayfa.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_ana_sayfa.FlatAppearance.BorderSize = 0;
            this.btn_ana_sayfa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ana_sayfa.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btn_ana_sayfa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btn_ana_sayfa.Location = new System.Drawing.Point(0, 75);
            this.btn_ana_sayfa.Name = "btn_ana_sayfa";
            this.btn_ana_sayfa.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_ana_sayfa.Size = new System.Drawing.Size(240, 48);
            this.btn_ana_sayfa.TabIndex = 0;
            this.btn_ana_sayfa.Text = "Ana Sayfa";
            this.btn_ana_sayfa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_ana_sayfa.UseVisualStyleBackColor = true;
            this.btn_ana_sayfa.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // sidebar_baslik
            // 
            this.sidebar_baslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.sidebar_baslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.sidebar_baslik.ForeColor = System.Drawing.Color.White;
            this.sidebar_baslik.Location = new System.Drawing.Point(0, 0);
            this.sidebar_baslik.Name = "sidebar_baslik";
            this.sidebar_baslik.Padding = new System.Windows.Forms.Padding(20, 30, 0, 20);
            this.sidebar_baslik.Size = new System.Drawing.Size(240, 75);
            this.sidebar_baslik.TabIndex = 0;
            this.sidebar_baslik.Text = "Menü";
            this.sidebar_baslik.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // content_panel
            // 
            this.content_panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this.content_panel.Controls.Add(this.content_placeholder);
            this.content_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.content_panel.Location = new System.Drawing.Point(240, 0);
            this.content_panel.Name = "content_panel";
            this.content_panel.Size = new System.Drawing.Size(1024, 681);
            this.content_panel.TabIndex = 1;
            // 
            // content_placeholder
            // 
            this.content_placeholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.content_placeholder.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.content_placeholder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.content_placeholder.Location = new System.Drawing.Point(0, 0);
            this.content_placeholder.Name = "content_placeholder";
            this.content_placeholder.Size = new System.Drawing.Size(1024, 681);
            this.content_placeholder.TabIndex = 0;
            this.content_placeholder.Text = "İçerik bu alana gelecek";
            this.content_placeholder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.content_placeholder.Click += new System.EventHandler(this.content_placeholder_Click);
            // 
            // SekreterPaneli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.content_panel);
            this.Controls.Add(this.sidebar_panel);
            this.Name = "SekreterPaneli";
            this.Text = "Özdemir Medikal - Sekreter Paneli";
            this.Load += new System.EventHandler(this.SekreterPaneli_Load);
            this.sidebar_panel.ResumeLayout(false);
            this.content_panel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel sidebar_panel;
        private System.Windows.Forms.Label sidebar_baslik;
        private System.Windows.Forms.Button btn_ana_sayfa;
        private System.Windows.Forms.Button btn_hasta_kayit;
        private System.Windows.Forms.Button btn_hasta_arama;
        private System.Windows.Forms.Button btn_randevu_yonetimi;
        private System.Windows.Forms.Button btn_doktor_takvimi;
        private System.Windows.Forms.Panel sidebar_alt_bosluk;
        private System.Windows.Forms.Button btn_cikis;
        private System.Windows.Forms.Panel content_panel;
        private System.Windows.Forms.Label content_placeholder;
    }
}
