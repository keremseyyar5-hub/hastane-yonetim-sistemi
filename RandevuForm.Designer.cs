namespace Hastane_Uygulamasi
{
    partial class RandevuForm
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblHasta = new System.Windows.Forms.Label();
            this.lblSube = new System.Windows.Forms.Label();
            this.cmbSube = new System.Windows.Forms.ComboBox();
            this.lblPoliklinik = new System.Windows.Forms.Label();
            this.cmbPoliklinik = new System.Windows.Forms.ComboBox();
            this.lblDoktor = new System.Windows.Forms.Label();
            this.cmbDoktor = new System.Windows.Forms.ComboBox();
            this.lblTarih = new System.Windows.Forms.Label();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.lblSikayet = new System.Windows.Forms.Label();
            this.rtbSikayet = new System.Windows.Forms.RichTextBox();
            this.lblCalismaGunleri = new System.Windows.Forms.Label();
            this.lblSlotBaslik = new System.Windows.Forms.Label();
            this.pnlSlotlar = new System.Windows.Forms.TableLayoutPanel();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(70, 30);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(269, 45);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Randevu Oluştur";
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblHasta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblHasta.Location = new System.Drawing.Point(71, 90);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(95, 32);
            this.lblHasta.TabIndex = 0;
            this.lblHasta.Text = "Hasta: -";
            // 
            // lblSube
            // 
            this.lblSube.AutoSize = true;
            this.lblSube.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblSube.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSube.Location = new System.Drawing.Point(71, 155);
            this.lblSube.Name = "lblSube";
            this.lblSube.Size = new System.Drawing.Size(77, 30);
            this.lblSube.TabIndex = 0;
            this.lblSube.Text = "Şube *";
            // 
            // cmbSube
            // 
            this.cmbSube.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.cmbSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSube.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSube.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.cmbSube.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cmbSube.FormattingEnabled = true;
            this.cmbSube.Location = new System.Drawing.Point(220, 152);
            this.cmbSube.Name = "cmbSube";
            this.cmbSube.Size = new System.Drawing.Size(580, 38);
            this.cmbSube.TabIndex = 0;
            this.cmbSube.SelectedIndexChanged += new System.EventHandler(this.cmbSube_SelectedIndexChanged);
            // 
            // lblPoliklinik
            // 
            this.lblPoliklinik.AutoSize = true;
            this.lblPoliklinik.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblPoliklinik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPoliklinik.Location = new System.Drawing.Point(71, 215);
            this.lblPoliklinik.Name = "lblPoliklinik";
            this.lblPoliklinik.Size = new System.Drawing.Size(111, 30);
            this.lblPoliklinik.TabIndex = 0;
            this.lblPoliklinik.Text = "Poliklinik *";
            // 
            // cmbPoliklinik
            // 
            this.cmbPoliklinik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.cmbPoliklinik.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPoliklinik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPoliklinik.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.cmbPoliklinik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cmbPoliklinik.FormattingEnabled = true;
            this.cmbPoliklinik.Location = new System.Drawing.Point(220, 212);
            this.cmbPoliklinik.Name = "cmbPoliklinik";
            this.cmbPoliklinik.Size = new System.Drawing.Size(580, 38);
            this.cmbPoliklinik.TabIndex = 1;
            this.cmbPoliklinik.SelectedIndexChanged += new System.EventHandler(this.cmbPoliklinik_SelectedIndexChanged);
            // 
            // lblDoktor
            // 
            this.lblDoktor.AutoSize = true;
            this.lblDoktor.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblDoktor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblDoktor.Location = new System.Drawing.Point(71, 275);
            this.lblDoktor.Name = "lblDoktor";
            this.lblDoktor.Size = new System.Drawing.Size(95, 30);
            this.lblDoktor.TabIndex = 0;
            this.lblDoktor.Text = "Doktor *";
            // 
            // cmbDoktor
            // 
            this.cmbDoktor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.cmbDoktor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDoktor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDoktor.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.cmbDoktor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cmbDoktor.FormattingEnabled = true;
            this.cmbDoktor.Location = new System.Drawing.Point(220, 272);
            this.cmbDoktor.Name = "cmbDoktor";
            this.cmbDoktor.Size = new System.Drawing.Size(580, 38);
            this.cmbDoktor.TabIndex = 2;
            this.cmbDoktor.SelectedIndexChanged += new System.EventHandler(this.cmbDoktor_SelectedIndexChanged);
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblTarih.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblTarih.Location = new System.Drawing.Point(71, 335);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(74, 30);
            this.lblTarih.TabIndex = 0;
            this.lblTarih.Text = "Tarih *";
            // 
            // dtpTarih
            // 
            this.dtpTarih.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.dtpTarih.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.dtpTarih.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpTarih.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dtpTarih.CustomFormat = "dd.MM.yyyy dddd";
            this.dtpTarih.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTarih.Location = new System.Drawing.Point(220, 332);
            this.dtpTarih.MinDate = new System.DateTime(2020, 1, 1, 0, 0, 0, 0);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(580, 36);
            this.dtpTarih.TabIndex = 3;
            this.dtpTarih.ValueChanged += new System.EventHandler(this.dtpTarih_ValueChanged);
            this.dtpTarih.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpTarih_KeyDown);
            // 
            // lblSikayet
            // 
            this.lblSikayet.AutoSize = true;
            this.lblSikayet.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblSikayet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSikayet.Location = new System.Drawing.Point(71, 420);
            this.lblSikayet.Name = "lblSikayet";
            this.lblSikayet.Size = new System.Drawing.Size(82, 30);
            this.lblSikayet.TabIndex = 0;
            this.lblSikayet.Text = "Şikayet";
            // 
            // rtbSikayet
            // 
            this.rtbSikayet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.rtbSikayet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbSikayet.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.rtbSikayet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.rtbSikayet.Location = new System.Drawing.Point(220, 417);
            this.rtbSikayet.MaxLength = 500;
            this.rtbSikayet.Name = "rtbSikayet";
            this.rtbSikayet.Size = new System.Drawing.Size(580, 75);
            this.rtbSikayet.TabIndex = 4;
            this.rtbSikayet.Text = "";
            // 
            // lblCalismaGunleri
            // 
            this.lblCalismaGunleri.AutoSize = true;
            this.lblCalismaGunleri.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCalismaGunleri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCalismaGunleri.Location = new System.Drawing.Point(220, 372);
            this.lblCalismaGunleri.Name = "lblCalismaGunleri";
            this.lblCalismaGunleri.Size = new System.Drawing.Size(0, 21);
            this.lblCalismaGunleri.TabIndex = 0;
            // 
            // lblSlotBaslik
            // 
            this.lblSlotBaslik.AutoSize = true;
            this.lblSlotBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblSlotBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSlotBaslik.Location = new System.Drawing.Point(71, 525);
            this.lblSlotBaslik.Name = "lblSlotBaslik";
            this.lblSlotBaslik.Size = new System.Drawing.Size(291, 32);
            this.lblSlotBaslik.TabIndex = 0;
            this.lblSlotBaslik.Text = "Müsait Randevu Saatleri";
            // 
            // pnlSlotlar
            // 
            this.pnlSlotlar.AutoSize = true;
            this.pnlSlotlar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlSlotlar.ColumnCount = 4;
            this.pnlSlotlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pnlSlotlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pnlSlotlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pnlSlotlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pnlSlotlar.Location = new System.Drawing.Point(75, 570);
            this.pnlSlotlar.Name = "pnlSlotlar";
            this.pnlSlotlar.Size = new System.Drawing.Size(80, 0);
            this.pnlSlotlar.TabIndex = 5;
            // 
            // RandevuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(26)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1400, 830);
            this.ControlBox = false;
            this.Controls.Add(this.pnlSlotlar);
            this.Controls.Add(this.lblSlotBaslik);
            this.Controls.Add(this.rtbSikayet);
            this.Controls.Add(this.lblSikayet);
            this.Controls.Add(this.lblCalismaGunleri);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.cmbDoktor);
            this.Controls.Add(this.lblDoktor);
            this.Controls.Add(this.cmbPoliklinik);
            this.Controls.Add(this.lblPoliklinik);
            this.Controls.Add(this.cmbSube);
            this.Controls.Add(this.lblSube);
            this.Controls.Add(this.lblHasta);
            this.Controls.Add(this.lblBaslik);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "RandevuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Randevu Oluştur";
            this.Load += new System.EventHandler(this.RandevuForm_Load);
            this.Resize += new System.EventHandler(this.RandevuForm_Resize);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.Label lblSube;
        private System.Windows.Forms.ComboBox cmbSube;
        private System.Windows.Forms.Label lblPoliklinik;
        private System.Windows.Forms.ComboBox cmbPoliklinik;
        private System.Windows.Forms.Label lblDoktor;
        private System.Windows.Forms.ComboBox cmbDoktor;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Label lblSikayet;
        private System.Windows.Forms.RichTextBox rtbSikayet;
        private System.Windows.Forms.Label lblCalismaGunleri;
        private System.Windows.Forms.Label lblSlotBaslik;
        private System.Windows.Forms.TableLayoutPanel pnlSlotlar;
    }
}
