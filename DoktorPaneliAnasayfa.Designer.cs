namespace Hastane_Uygulamasi
{
    partial class DoktorPaneliAnasayfa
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
            this.components = new System.ComponentModel.Container();
            this.pnl_header = new System.Windows.Forms.Panel();
            this.lbl_saat = new System.Windows.Forms.Label();
            this.lbl_hosgeldin = new System.Windows.Forms.Label();
            this.pnl_kart_alani = new System.Windows.Forms.Panel();
            this.pnl_kartlar = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_randevu_baslik = new System.Windows.Forms.Label();
            this.dgv_randevular = new System.Windows.Forms.DataGridView();
            this.timer_saat = new System.Windows.Forms.Timer(this.components);
            this.pnl_header.SuspendLayout();
            this.pnl_kart_alani.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_randevular)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_header
            // 
            this.pnl_header.Controls.Add(this.lbl_saat);
            this.pnl_header.Controls.Add(this.lbl_hosgeldin);
            this.pnl_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_header.Location = new System.Drawing.Point(0, 0);
            this.pnl_header.Name = "pnl_header";
            this.pnl_header.Size = new System.Drawing.Size(1024, 80);
            this.pnl_header.TabIndex = 0;
            // 
            // lbl_saat
            // 
            this.lbl_saat.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbl_saat.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.lbl_saat.ForeColor = System.Drawing.Color.White;
            this.lbl_saat.Location = new System.Drawing.Point(844, 0);
            this.lbl_saat.Name = "lbl_saat";
            this.lbl_saat.Padding = new System.Windows.Forms.Padding(0, 15, 20, 0);
            this.lbl_saat.Size = new System.Drawing.Size(180, 80);
            this.lbl_saat.TabIndex = 1;
            this.lbl_saat.Text = "00:00:00";
            this.lbl_saat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_hosgeldin
            // 
            this.lbl_hosgeldin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_hosgeldin.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_hosgeldin.ForeColor = System.Drawing.Color.White;
            this.lbl_hosgeldin.Location = new System.Drawing.Point(0, 0);
            this.lbl_hosgeldin.Name = "lbl_hosgeldin";
            this.lbl_hosgeldin.Padding = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.lbl_hosgeldin.Size = new System.Drawing.Size(1024, 80);
            this.lbl_hosgeldin.TabIndex = 0;
            this.lbl_hosgeldin.Text = "İyi çalışmalar,";
            this.lbl_hosgeldin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_kart_alani
            // 
            this.pnl_kart_alani.Controls.Add(this.pnl_kartlar);
            this.pnl_kart_alani.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_kart_alani.Location = new System.Drawing.Point(0, 80);
            this.pnl_kart_alani.Name = "pnl_kart_alani";
            this.pnl_kart_alani.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.pnl_kart_alani.Size = new System.Drawing.Size(1024, 270);
            this.pnl_kart_alani.TabIndex = 1;
            // 
            // pnl_kartlar
            // 
            this.pnl_kartlar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnl_kartlar.ColumnCount = 3;
            this.pnl_kartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.pnl_kartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.pnl_kartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.pnl_kartlar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.pnl_kartlar.Location = new System.Drawing.Point(0, 35);
            this.pnl_kartlar.Name = "pnl_kartlar";
            this.pnl_kartlar.RowCount = 1;
            this.pnl_kartlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnl_kartlar.Size = new System.Drawing.Size(984, 200);
            this.pnl_kartlar.TabIndex = 0;
            // 
            // lbl_randevu_baslik
            // 
            this.lbl_randevu_baslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_randevu_baslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_randevu_baslik.ForeColor = System.Drawing.Color.White;
            this.lbl_randevu_baslik.Location = new System.Drawing.Point(0, 350);
            this.lbl_randevu_baslik.Name = "lbl_randevu_baslik";
            this.lbl_randevu_baslik.Padding = new System.Windows.Forms.Padding(24, 8, 0, 5);
            this.lbl_randevu_baslik.Size = new System.Drawing.Size(1024, 38);
            this.lbl_randevu_baslik.TabIndex = 2;
            this.lbl_randevu_baslik.Text = "Bugünkü Randevular";
            this.lbl_randevu_baslik.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // dgv_randevular
            // 
            this.dgv_randevular.AllowUserToAddRows = false;
            this.dgv_randevular.AllowUserToDeleteRows = false;
            this.dgv_randevular.AllowUserToResizeRows = false;
            this.dgv_randevular.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this.dgv_randevular.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_randevular.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_randevular.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgv_randevular.ColumnHeadersHeight = 40;
            this.dgv_randevular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_randevular.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_randevular.EnableHeadersVisualStyles = false;
            this.dgv_randevular.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(52)))));
            this.dgv_randevular.Location = new System.Drawing.Point(0, 388);
            this.dgv_randevular.Margin = new System.Windows.Forms.Padding(20, 0, 20, 20);
            this.dgv_randevular.MultiSelect = false;
            this.dgv_randevular.Name = "dgv_randevular";
            this.dgv_randevular.ReadOnly = true;
            this.dgv_randevular.RowHeadersVisible = false;
            this.dgv_randevular.RowTemplate.Height = 38;
            this.dgv_randevular.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_randevular.Size = new System.Drawing.Size(1024, 292);
            this.dgv_randevular.TabIndex = 3;
            //
            // timer_saat
            // 
            this.timer_saat.Interval = 1000;
            this.timer_saat.Tick += new System.EventHandler(this.timer_saat_Tick);
            // 
            // DoktorPaneliAnasayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this.ClientSize = new System.Drawing.Size(1024, 680);
            this.Controls.Add(this.dgv_randevular);
            this.Controls.Add(this.lbl_randevu_baslik);
            this.Controls.Add(this.pnl_kart_alani);
            this.Controls.Add(this.pnl_header);
            this.Name = "DoktorPaneliAnasayfa";
            this.Load += new System.EventHandler(this.DoktorPaneliAnasayfa_Load);
            this.pnl_header.ResumeLayout(false);
            this.pnl_kart_alani.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_randevular)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_header;
        private System.Windows.Forms.Label lbl_hosgeldin;
        private System.Windows.Forms.Label lbl_saat;
        private System.Windows.Forms.Panel pnl_kart_alani;
        private System.Windows.Forms.TableLayoutPanel pnl_kartlar;
        private System.Windows.Forms.Label lbl_randevu_baslik;
        private System.Windows.Forms.DataGridView dgv_randevular;
        private System.Windows.Forms.Timer timer_saat;
    }
}
