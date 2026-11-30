namespace Hastane_Uygulamasi
{
    partial class GirisPaneli
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.giris_button = new System.Windows.Forms.Button();
            this.tc_kimlik_label = new System.Windows.Forms.Label();
            this.parola_label = new System.Windows.Forms.Label();
            this.parola_text = new System.Windows.Forms.TextBox();
            this.tc_kimlik_text = new System.Windows.Forms.TextBox();
            this.baslik_label = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // giris_button
            // 
            this.giris_button.Cursor = System.Windows.Forms.Cursors.Hand;
            this.giris_button.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this.giris_button.FlatAppearance.BorderSize = 0;
            this.giris_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.giris_button.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.giris_button.ForeColor = System.Drawing.Color.White;
            this.giris_button.Location = new System.Drawing.Point(522, 417);
            this.giris_button.Name = "giris_button";
            this.giris_button.Size = new System.Drawing.Size(220, 44);
            this.giris_button.TabIndex = 2;
            this.giris_button.Text = "Giriş Yap";
            this.giris_button.UseVisualStyleBackColor = false;
            this.giris_button.Click += new System.EventHandler(this.button1_Click);
            this.giris_button.GotFocus += new System.EventHandler(this.giris_button_GotFocus);
            this.giris_button.MouseEnter += new System.EventHandler(this.giris_button_MouseEnter);
            this.giris_button.MouseLeave += new System.EventHandler(this.giris_button_MouseLeave);
            // 
            // tc_kimlik_label
            // 
            this.tc_kimlik_label.AutoSize = true;
            this.tc_kimlik_label.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tc_kimlik_label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.tc_kimlik_label.Location = new System.Drawing.Point(452, 219);
            this.tc_kimlik_label.Name = "tc_kimlik_label";
            this.tc_kimlik_label.Size = new System.Drawing.Size(86, 19);
            this.tc_kimlik_label.TabIndex = 1;
            this.tc_kimlik_label.Text = "TC Kimlik No";
            // 
            // parola_label
            // 
            this.parola_label.AutoSize = true;
            this.parola_label.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.parola_label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.parola_label.Location = new System.Drawing.Point(452, 311);
            this.parola_label.Name = "parola_label";
            this.parola_label.Size = new System.Drawing.Size(47, 19);
            this.parola_label.TabIndex = 1;
            this.parola_label.Text = "Parola";
            // 
            // parola_text
            // 
            this.parola_text.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.parola_text.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.parola_text.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.parola_text.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.parola_text.Location = new System.Drawing.Point(452, 339);
            this.parola_text.Name = "parola_text";
            this.parola_text.PasswordChar = '*';
            this.parola_text.Size = new System.Drawing.Size(360, 20);
            this.parola_text.TabIndex = 1;
            this.parola_text.Enter += new System.EventHandler(this.TextBox_EnterLeave);
            this.parola_text.Leave += new System.EventHandler(this.TextBox_EnterLeave);
            // 
            // tc_kimlik_text
            // 
            this.tc_kimlik_text.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.tc_kimlik_text.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tc_kimlik_text.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tc_kimlik_text.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.tc_kimlik_text.Location = new System.Drawing.Point(452, 247);
            this.tc_kimlik_text.MaxLength = 11;
            this.tc_kimlik_text.Name = "tc_kimlik_text";
            this.tc_kimlik_text.Size = new System.Drawing.Size(360, 20);
            this.tc_kimlik_text.TabIndex = 0;
            this.tc_kimlik_text.Enter += new System.EventHandler(this.TextBox_EnterLeave);
            this.tc_kimlik_text.Leave += new System.EventHandler(this.TextBox_EnterLeave);
            // 
            // baslik_label
            // 
            this.baslik_label.AutoSize = true;
            this.baslik_label.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.baslik_label.ForeColor = System.Drawing.Color.White;
            this.baslik_label.Location = new System.Drawing.Point(541, 140);
            this.baslik_label.Name = "baslik_label";
            this.baslik_label.Size = new System.Drawing.Size(178, 32);
            this.baslik_label.TabIndex = 3;
            this.baslik_label.Text = "Personel Girişi";
            this.baslik_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AcceptButton = this.giris_button;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(21)))), ((int)(((byte)(24)))));
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.baslik_label);
            this.Controls.Add(this.tc_kimlik_text);
            this.Controls.Add(this.parola_text);
            this.Controls.Add(this.parola_label);
            this.Controls.Add(this.tc_kimlik_label);
            this.Controls.Add(this.giris_button);
            this.ForeColor = System.Drawing.Color.White;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Özdemir Medikal - Personel Girişi";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button giris_button;
        private System.Windows.Forms.Label tc_kimlik_label;
        private System.Windows.Forms.Label parola_label;
        private System.Windows.Forms.TextBox parola_text;
        private System.Windows.Forms.TextBox tc_kimlik_text;
        private System.Windows.Forms.Label baslik_label;
    }
}
