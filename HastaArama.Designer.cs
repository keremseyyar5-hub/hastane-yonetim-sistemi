namespace Hastane_Uygulamasi
{
    partial class HastaArama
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
            this.pnlAramaKutusu = new System.Windows.Forms.Panel();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.btnYeniHasta = new System.Windows.Forms.Button();
            this.dgvHastalar = new System.Windows.Forms.DataGridView();
            this.btnRandevuOlustur = new System.Windows.Forms.Button();
            this.btnProfilGoruntule = new System.Windows.Forms.Button();
            this.pnlAramaKutusu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastalar)).BeginInit();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(30, 30);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(160, 32);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Hasta Arama";
            //
            // pnlAramaKutusu
            //
            this.pnlAramaKutusu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.pnlAramaKutusu.Controls.Add(this.txtArama);
            this.pnlAramaKutusu.Location = new System.Drawing.Point(138, 130);
            this.pnlAramaKutusu.Name = "pnlAramaKutusu";
            this.pnlAramaKutusu.Size = new System.Drawing.Size(590, 48);
            this.pnlAramaKutusu.TabIndex = 1;
            //
            // txtArama
            //
            this.txtArama.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtArama.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.txtArama.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtArama.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtArama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.txtArama.Location = new System.Drawing.Point(16, 13);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(558, 24);
            this.txtArama.TabIndex = 0;
            //
            // btnYeniHasta
            //
            this.btnYeniHasta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnYeniHasta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYeniHasta.FlatAppearance.BorderSize = 0;
            this.btnYeniHasta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniHasta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnYeniHasta.ForeColor = System.Drawing.Color.White;
            this.btnYeniHasta.Location = new System.Drawing.Point(742, 130);
            this.btnYeniHasta.Name = "btnYeniHasta";
            this.btnYeniHasta.Size = new System.Drawing.Size(115, 48);
            this.btnYeniHasta.TabIndex = 2;
            this.btnYeniHasta.Text = "+ Yeni Hasta";
            this.btnYeniHasta.UseVisualStyleBackColor = false;
            this.btnYeniHasta.Click += new System.EventHandler(this.btnYeniHasta_Click);
            //
            // dgvHastalar
            //
            this.dgvHastalar.AllowUserToAddRows = false;
            this.dgvHastalar.AllowUserToDeleteRows = false;
            this.dgvHastalar.AllowUserToResizeRows = false;
            this.dgvHastalar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHastalar.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this.dgvHastalar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHastalar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvHastalar.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvHastalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHastalar.Location = new System.Drawing.Point(30, 210);
            this.dgvHastalar.Name = "dgvHastalar";
            this.dgvHastalar.ReadOnly = true;
            this.dgvHastalar.RowHeadersVisible = false;
            this.dgvHastalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHastalar.Size = new System.Drawing.Size(935, 370);
            this.dgvHastalar.TabIndex = 3;
            this.dgvHastalar.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHastalar_CellDoubleClick);
            this.dgvHastalar.SelectionChanged += new System.EventHandler(this.dgvHastalar_SelectionChanged);
            //
            // btnRandevuOlustur
            //
            this.btnRandevuOlustur.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRandevuOlustur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.btnRandevuOlustur.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRandevuOlustur.Enabled = false;
            this.btnRandevuOlustur.FlatAppearance.BorderSize = 0;
            this.btnRandevuOlustur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRandevuOlustur.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRandevuOlustur.ForeColor = System.Drawing.Color.White;
            this.btnRandevuOlustur.Location = new System.Drawing.Point(330, 610);
            this.btnRandevuOlustur.Name = "btnRandevuOlustur";
            this.btnRandevuOlustur.Size = new System.Drawing.Size(160, 40);
            this.btnRandevuOlustur.TabIndex = 4;
            this.btnRandevuOlustur.Text = "Randevu Oluştur";
            this.btnRandevuOlustur.UseVisualStyleBackColor = false;
            this.btnRandevuOlustur.Click += new System.EventHandler(this.btnRandevuOlustur_Click);
            //
            // btnProfilGoruntule
            //
            this.btnProfilGoruntule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnProfilGoruntule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnProfilGoruntule.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfilGoruntule.Enabled = false;
            this.btnProfilGoruntule.FlatAppearance.BorderSize = 0;
            this.btnProfilGoruntule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfilGoruntule.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnProfilGoruntule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnProfilGoruntule.Location = new System.Drawing.Point(505, 610);
            this.btnProfilGoruntule.Name = "btnProfilGoruntule";
            this.btnProfilGoruntule.Size = new System.Drawing.Size(160, 40);
            this.btnProfilGoruntule.TabIndex = 5;
            this.btnProfilGoruntule.Text = "Profili Görüntüle";
            this.btnProfilGoruntule.UseVisualStyleBackColor = false;
            this.btnProfilGoruntule.Click += new System.EventHandler(this.btnProfilGoruntule_Click);
            //
            // HastaArama
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this.ClientSize = new System.Drawing.Size(995, 680);
            this.Controls.Add(this.btnProfilGoruntule);
            this.Controls.Add(this.btnRandevuOlustur);
            this.Controls.Add(this.dgvHastalar);
            this.Controls.Add(this.btnYeniHasta);
            this.Controls.Add(this.pnlAramaKutusu);
            this.Controls.Add(this.lblBaslik);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "HastaArama";
            this.Text = "Hasta Arama";
            this.Load += new System.EventHandler(this.HastaArama_Load);
            this.pnlAramaKutusu.ResumeLayout(false);
            this.pnlAramaKutusu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastalar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlAramaKutusu;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Button btnYeniHasta;
        private System.Windows.Forms.DataGridView dgvHastalar;
        private System.Windows.Forms.Button btnRandevuOlustur;
        private System.Windows.Forms.Button btnProfilGoruntule;
    }
}
