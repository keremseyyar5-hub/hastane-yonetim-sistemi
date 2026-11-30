namespace Hastane_Uygulamasi
{
    partial class HastaKayitForm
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
            this.lblTcNo = new System.Windows.Forms.Label();
            this.txtTcNo = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblCinsiyet = new System.Windows.Forms.Label();
            this.cmbCinsiyet = new System.Windows.Forms.ComboBox();
            this.lblKanGrubu = new System.Windows.Forms.Label();
            this.cmbKanGrubu = new System.Windows.Forms.ComboBox();
            this.lblDogumTarihi = new System.Windows.Forms.Label();
            this.dtpDogumTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblYakinTel = new System.Windows.Forms.Label();
            this.txtYakinTel = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblBoy = new System.Windows.Forms.Label();
            this.txtBoy = new System.Windows.Forms.TextBox();
            this.lblKilo = new System.Windows.Forms.Label();
            this.txtKilo = new System.Windows.Forms.TextBox();
            this.lblSehir = new System.Windows.Forms.Label();
            this.cmbSehir = new System.Windows.Forms.ComboBox();
            this.lblIlce = new System.Windows.Forms.Label();
            this.cmbIlce = new System.Windows.Forms.ComboBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.rtbAdres = new System.Windows.Forms.RichTextBox();
            this.lblHastaNotlari = new System.Windows.Forms.Label();
            this.rtbHastaNotlari = new System.Windows.Forms.RichTextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(70, 30);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(260, 45);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Yeni Hasta Kaydı";
            //
            // lblTcNo
            //
            this.lblTcNo.AutoSize = true;
            this.lblTcNo.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblTcNo.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblTcNo.Location = new System.Drawing.Point(70, 110);
            this.lblTcNo.Name = "lblTcNo";
            this.lblTcNo.Size = new System.Drawing.Size(140, 28);
            this.lblTcNo.TabIndex = 1;
            this.lblTcNo.Text = "TC Kimlik No *";
            //
            // txtTcNo
            //
            this.txtTcNo.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.txtTcNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTcNo.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtTcNo.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtTcNo.Location = new System.Drawing.Point(70, 142);
            this.txtTcNo.MaxLength = 11;
            this.txtTcNo.Name = "txtTcNo";
            this.txtTcNo.Size = new System.Drawing.Size(590, 36);
            this.txtTcNo.TabIndex = 0;
            //
            // lblAd
            //
            this.lblAd.AutoSize = true;
            this.lblAd.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblAd.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblAd.Location = new System.Drawing.Point(70, 210);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(57, 28);
            this.lblAd.TabIndex = 1;
            this.lblAd.Text = "Adı *";
            //
            // txtAd
            //
            this.txtAd.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAd.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtAd.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtAd.Location = new System.Drawing.Point(70, 242);
            this.txtAd.MaxLength = 50;
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(590, 36);
            this.txtAd.TabIndex = 1;
            //
            // lblSoyad
            //
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblSoyad.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSoyad.Location = new System.Drawing.Point(70, 310);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(86, 28);
            this.lblSoyad.TabIndex = 1;
            this.lblSoyad.Text = "Soyadı *";
            //
            // txtSoyad
            //
            this.txtSoyad.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.txtSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoyad.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtSoyad.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtSoyad.Location = new System.Drawing.Point(70, 342);
            this.txtSoyad.MaxLength = 50;
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(590, 36);
            this.txtSoyad.TabIndex = 2;
            //
            // lblCinsiyet
            //
            this.lblCinsiyet.AutoSize = true;
            this.lblCinsiyet.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblCinsiyet.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblCinsiyet.Location = new System.Drawing.Point(70, 410);
            this.lblCinsiyet.Name = "lblCinsiyet";
            this.lblCinsiyet.Size = new System.Drawing.Size(97, 28);
            this.lblCinsiyet.TabIndex = 1;
            this.lblCinsiyet.Text = "Cinsiyet *";
            //
            // cmbCinsiyet
            //
            this.cmbCinsiyet.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.cmbCinsiyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCinsiyet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCinsiyet.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.cmbCinsiyet.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.cmbCinsiyet.FormattingEnabled = true;
            this.cmbCinsiyet.Location = new System.Drawing.Point(70, 442);
            this.cmbCinsiyet.Name = "cmbCinsiyet";
            this.cmbCinsiyet.Size = new System.Drawing.Size(590, 38);
            this.cmbCinsiyet.TabIndex = 3;
            //
            // lblKanGrubu
            //
            this.lblKanGrubu.AutoSize = true;
            this.lblKanGrubu.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblKanGrubu.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblKanGrubu.Location = new System.Drawing.Point(70, 510);
            this.lblKanGrubu.Name = "lblKanGrubu";
            this.lblKanGrubu.Size = new System.Drawing.Size(107, 28);
            this.lblKanGrubu.TabIndex = 1;
            this.lblKanGrubu.Text = "Kan Grubu";
            //
            // cmbKanGrubu
            //
            this.cmbKanGrubu.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.cmbKanGrubu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKanGrubu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbKanGrubu.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.cmbKanGrubu.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.cmbKanGrubu.FormattingEnabled = true;
            this.cmbKanGrubu.Location = new System.Drawing.Point(70, 542);
            this.cmbKanGrubu.Name = "cmbKanGrubu";
            this.cmbKanGrubu.Size = new System.Drawing.Size(590, 38);
            this.cmbKanGrubu.TabIndex = 4;
            //
            // lblDogumTarihi
            //
            this.lblDogumTarihi.AutoSize = true;
            this.lblDogumTarihi.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblDogumTarihi.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblDogumTarihi.Location = new System.Drawing.Point(70, 610);
            this.lblDogumTarihi.Name = "lblDogumTarihi";
            this.lblDogumTarihi.Size = new System.Drawing.Size(143, 28);
            this.lblDogumTarihi.TabIndex = 1;
            this.lblDogumTarihi.Text = "Doğum Tarihi *";
            //
            // dtpDogumTarihi
            //
            this.dtpDogumTarihi.CalendarMonthBackground = System.Drawing.Color.FromArgb(26, 32, 40);
            this.dtpDogumTarihi.CalendarTitleBackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.dtpDogumTarihi.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpDogumTarihi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dtpDogumTarihi.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.dtpDogumTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDogumTarihi.Location = new System.Drawing.Point(70, 642);
            this.dtpDogumTarihi.MaxDate = new System.DateTime(2026, 12, 31, 0, 0, 0, 0);
            this.dtpDogumTarihi.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dtpDogumTarihi.Name = "dtpDogumTarihi";
            this.dtpDogumTarihi.Size = new System.Drawing.Size(590, 36);
            this.dtpDogumTarihi.TabIndex = 5;
            this.dtpDogumTarihi.Value = new System.DateTime(1990, 1, 1, 0, 0, 0, 0);
            //
            // lblTelefon
            //
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblTelefon.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblTelefon.Location = new System.Drawing.Point(740, 110);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(175, 28);
            this.lblTelefon.TabIndex = 1;
            this.lblTelefon.Text = "Telefon Numarası *";
            //
            // txtTelefon
            //
            this.txtTelefon.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.txtTelefon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelefon.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtTelefon.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtTelefon.Location = new System.Drawing.Point(740, 142);
            this.txtTelefon.MaxLength = 15;
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(590, 36);
            this.txtTelefon.TabIndex = 6;
            //
            // lblYakinTel
            //
            this.lblYakinTel.AutoSize = true;
            this.lblYakinTel.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblYakinTel.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblYakinTel.Location = new System.Drawing.Point(740, 210);
            this.lblYakinTel.Name = "lblYakinTel";
            this.lblYakinTel.Size = new System.Drawing.Size(137, 28);
            this.lblYakinTel.TabIndex = 1;
            this.lblYakinTel.Text = "Yakın Telefonu";
            //
            // txtYakinTel
            //
            this.txtYakinTel.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.txtYakinTel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYakinTel.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtYakinTel.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtYakinTel.Location = new System.Drawing.Point(740, 242);
            this.txtYakinTel.MaxLength = 15;
            this.txtYakinTel.Name = "txtYakinTel";
            this.txtYakinTel.Size = new System.Drawing.Size(590, 36);
            this.txtYakinTel.TabIndex = 7;
            //
            // lblEposta
            //
            this.lblEposta.AutoSize = true;
            this.lblEposta.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblEposta.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblEposta.Location = new System.Drawing.Point(740, 310);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(79, 28);
            this.lblEposta.TabIndex = 1;
            this.lblEposta.Text = "E-posta";
            //
            // txtEposta
            //
            this.txtEposta.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.txtEposta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEposta.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtEposta.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtEposta.Location = new System.Drawing.Point(740, 342);
            this.txtEposta.MaxLength = 100;
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(590, 36);
            this.txtEposta.TabIndex = 8;
            //
            // lblBoy
            //
            this.lblBoy.AutoSize = true;
            this.lblBoy.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblBoy.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblBoy.Location = new System.Drawing.Point(740, 410);
            this.lblBoy.Name = "lblBoy";
            this.lblBoy.Size = new System.Drawing.Size(90, 28);
            this.lblBoy.TabIndex = 1;
            this.lblBoy.Text = "Boy (cm)";
            //
            // txtBoy
            //
            this.txtBoy.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.txtBoy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoy.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtBoy.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtBoy.Location = new System.Drawing.Point(740, 442);
            this.txtBoy.MaxLength = 5;
            this.txtBoy.Name = "txtBoy";
            this.txtBoy.Size = new System.Drawing.Size(270, 36);
            this.txtBoy.TabIndex = 9;
            //
            // lblKilo
            //
            this.lblKilo.AutoSize = true;
            this.lblKilo.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblKilo.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblKilo.Location = new System.Drawing.Point(740, 510);
            this.lblKilo.Name = "lblKilo";
            this.lblKilo.Size = new System.Drawing.Size(82, 28);
            this.lblKilo.TabIndex = 1;
            this.lblKilo.Text = "Kilo (kg)";
            //
            // txtKilo
            //
            this.txtKilo.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.txtKilo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKilo.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtKilo.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtKilo.Location = new System.Drawing.Point(740, 542);
            this.txtKilo.MaxLength = 3;
            this.txtKilo.Name = "txtKilo";
            this.txtKilo.Size = new System.Drawing.Size(270, 36);
            this.txtKilo.TabIndex = 10;
            //
            // lblSehir
            //
            this.lblSehir.AutoSize = true;
            this.lblSehir.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblSehir.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSehir.Location = new System.Drawing.Point(740, 610);
            this.lblSehir.Name = "lblSehir";
            this.lblSehir.Size = new System.Drawing.Size(69, 28);
            this.lblSehir.TabIndex = 1;
            this.lblSehir.Text = "Şehir *";
            //
            // cmbSehir
            //
            this.cmbSehir.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.cmbSehir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSehir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSehir.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.cmbSehir.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.cmbSehir.FormattingEnabled = true;
            this.cmbSehir.Location = new System.Drawing.Point(740, 642);
            this.cmbSehir.Name = "cmbSehir";
            this.cmbSehir.Size = new System.Drawing.Size(590, 38);
            this.cmbSehir.TabIndex = 11;
            this.cmbSehir.SelectedIndexChanged += new System.EventHandler(this.cmbSehir_SelectedIndexChanged);
            //
            // lblIlce
            //
            this.lblIlce.AutoSize = true;
            this.lblIlce.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblIlce.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblIlce.Location = new System.Drawing.Point(70, 710);
            this.lblIlce.Name = "lblIlce";
            this.lblIlce.Size = new System.Drawing.Size(56, 28);
            this.lblIlce.TabIndex = 1;
            this.lblIlce.Text = "İlçe *";
            //
            // cmbIlce
            //
            this.cmbIlce.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.cmbIlce.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIlce.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbIlce.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.cmbIlce.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.cmbIlce.FormattingEnabled = true;
            this.cmbIlce.Location = new System.Drawing.Point(70, 742);
            this.cmbIlce.Name = "cmbIlce";
            this.cmbIlce.Size = new System.Drawing.Size(590, 38);
            this.cmbIlce.TabIndex = 12;
            //
            // lblAdres
            //
            this.lblAdres.AutoSize = true;
            this.lblAdres.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblAdres.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblAdres.Location = new System.Drawing.Point(70, 810);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(59, 28);
            this.lblAdres.TabIndex = 1;
            this.lblAdres.Text = "Adres";
            //
            // rtbAdres
            //
            this.rtbAdres.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.rtbAdres.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbAdres.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.rtbAdres.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.rtbAdres.Location = new System.Drawing.Point(70, 842);
            this.rtbAdres.MaxLength = 255;
            this.rtbAdres.Name = "rtbAdres";
            this.rtbAdres.Size = new System.Drawing.Size(1260, 70);
            this.rtbAdres.TabIndex = 13;
            this.rtbAdres.Text = "";
            //
            // lblHastaNotlari
            //
            this.lblHastaNotlari.AutoSize = true;
            this.lblHastaNotlari.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblHastaNotlari.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblHastaNotlari.Location = new System.Drawing.Point(70, 940);
            this.lblHastaNotlari.Name = "lblHastaNotlari";
            this.lblHastaNotlari.Size = new System.Drawing.Size(128, 28);
            this.lblHastaNotlari.TabIndex = 1;
            this.lblHastaNotlari.Text = "Hasta Notları";
            //
            // rtbHastaNotlari
            //
            this.rtbHastaNotlari.BackColor = System.Drawing.Color.FromArgb(26, 32, 40);
            this.rtbHastaNotlari.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbHastaNotlari.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.rtbHastaNotlari.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.rtbHastaNotlari.Location = new System.Drawing.Point(70, 972);
            this.rtbHastaNotlari.MaxLength = 0;
            this.rtbHastaNotlari.Name = "rtbHastaNotlari";
            this.rtbHastaNotlari.Size = new System.Drawing.Size(1260, 70);
            this.rtbHastaNotlari.TabIndex = 14;
            this.rtbHastaNotlari.Text = "";
            //
            // btnKaydet
            //
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(1130, 1080);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(200, 56);
            this.btnKaydet.TabIndex = 15;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            this.btnKaydet.MouseEnter += new System.EventHandler(this.btnKaydet_MouseEnter);
            this.btnKaydet.MouseLeave += new System.EventHandler(this.btnKaydet_MouseLeave);
            //
            // HastaKayitForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(17, 21, 24);
            this.ClientSize = new System.Drawing.Size(1400, 1180);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblTcNo);
            this.Controls.Add(this.txtTcNo);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.lblCinsiyet);
            this.Controls.Add(this.cmbCinsiyet);
            this.Controls.Add(this.lblKanGrubu);
            this.Controls.Add(this.cmbKanGrubu);
            this.Controls.Add(this.lblDogumTarihi);
            this.Controls.Add(this.dtpDogumTarihi);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.lblYakinTel);
            this.Controls.Add(this.txtYakinTel);
            this.Controls.Add(this.lblEposta);
            this.Controls.Add(this.txtEposta);
            this.Controls.Add(this.lblBoy);
            this.Controls.Add(this.txtBoy);
            this.Controls.Add(this.lblKilo);
            this.Controls.Add(this.txtKilo);
            this.Controls.Add(this.lblSehir);
            this.Controls.Add(this.cmbSehir);
            this.Controls.Add(this.lblIlce);
            this.Controls.Add(this.cmbIlce);
            this.Controls.Add(this.lblAdres);
            this.Controls.Add(this.rtbAdres);
            this.Controls.Add(this.lblHastaNotlari);
            this.Controls.Add(this.rtbHastaNotlari);
            this.Controls.Add(this.btnKaydet);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(1200, 800);
            this.Name = "HastaKayitForm";
            this.Load += new System.EventHandler(this.HastaKayitForm_Load);
            this.Resize += new System.EventHandler(this.HastaKayitForm_Resize);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblTcNo;
        private System.Windows.Forms.TextBox txtTcNo;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblCinsiyet;
        private System.Windows.Forms.ComboBox cmbCinsiyet;
        private System.Windows.Forms.Label lblKanGrubu;
        private System.Windows.Forms.ComboBox cmbKanGrubu;
        private System.Windows.Forms.Label lblDogumTarihi;
        private System.Windows.Forms.DateTimePicker dtpDogumTarihi;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblYakinTel;
        private System.Windows.Forms.TextBox txtYakinTel;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblBoy;
        private System.Windows.Forms.TextBox txtBoy;
        private System.Windows.Forms.Label lblKilo;
        private System.Windows.Forms.TextBox txtKilo;
        private System.Windows.Forms.Label lblSehir;
        private System.Windows.Forms.ComboBox cmbSehir;
        private System.Windows.Forms.Label lblIlce;
        private System.Windows.Forms.ComboBox cmbIlce;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.RichTextBox rtbAdres;
        private System.Windows.Forms.Label lblHastaNotlari;
        private System.Windows.Forms.RichTextBox rtbHastaNotlari;
        private System.Windows.Forms.Button btnKaydet;
    }
}
