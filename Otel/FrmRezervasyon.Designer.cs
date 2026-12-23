namespace Otel
{
    partial class FrmRezervasyon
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbMusteri = new ComboBox();
            cmbOda = new ComboBox();
            dtGiris = new DateTimePicker();
            dtCikis = new DateTimePicker();
            txtGun = new TextBox();
            txtToplam = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnKaydet = new Button();
            btnHesapla = new Button();
            label5 = new Label();
            txtRezervasyonID = new TextBox();
            btnSil = new Button();
            label6 = new Label();
            numKisi = new NumericUpDown();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)numKisi).BeginInit();
            SuspendLayout();
            // 
            // cmbMusteri
            // 
            cmbMusteri.Font = new Font("Segoe UI", 14.25F);
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(218, 67);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(157, 33);
            cmbMusteri.TabIndex = 0;
            cmbMusteri.SelectedIndexChanged += cmbMusteri_SelectedIndexChanged;
            // 
            // cmbOda
            // 
            cmbOda.Font = new Font("Segoe UI", 14.25F);
            cmbOda.FormattingEnabled = true;
            cmbOda.Location = new Point(218, 129);
            cmbOda.Name = "cmbOda";
            cmbOda.Size = new Size(157, 33);
            cmbOda.TabIndex = 1;
            // 
            // dtGiris
            // 
            dtGiris.Font = new Font("Segoe UI", 14.25F);
            dtGiris.Location = new Point(575, 69);
            dtGiris.Name = "dtGiris";
            dtGiris.Size = new Size(271, 33);
            dtGiris.TabIndex = 2;
            dtGiris.ValueChanged += dtGiris_ValueChanged;
            // 
            // dtCikis
            // 
            dtCikis.Font = new Font("Segoe UI", 14.25F);
            dtCikis.Location = new Point(575, 175);
            dtCikis.Name = "dtCikis";
            dtCikis.Size = new Size(271, 33);
            dtCikis.TabIndex = 3;
            dtCikis.ValueChanged += dtCikis_ValueChanged;
            // 
            // txtGun
            // 
            txtGun.Font = new Font("Segoe UI", 14.25F);
            txtGun.Location = new Point(218, 277);
            txtGun.Name = "txtGun";
            txtGun.Size = new Size(157, 33);
            txtGun.TabIndex = 4;
            // 
            // txtToplam
            // 
            txtToplam.Font = new Font("Segoe UI", 14.25F);
            txtToplam.Location = new Point(218, 212);
            txtToplam.Name = "txtToplam";
            txtToplam.Size = new Size(157, 33);
            txtToplam.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(51, 56);
            label1.Name = "label1";
            label1.Size = new Size(95, 32);
            label1.TabIndex = 6;
            label1.Text = "Müşteri";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(51, 121);
            label2.Name = "label2";
            label2.Size = new Size(129, 32);
            label2.TabIndex = 7;
            label2.Text = "Boş Odalar";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(436, 69);
            label3.Name = "label3";
            label3.Size = new Size(108, 32);
            label3.TabIndex = 8;
            label3.Text = "Tarih Seç";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(51, 203);
            label4.Name = "label4";
            label4.Size = new Size(92, 32);
            label4.TabIndex = 9;
            label4.Text = "Toplam";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(52, 73, 94);
            btnKaydet.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnKaydet.FlatAppearance.BorderSize = 2;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 20.25F);
            btnKaydet.ForeColor = Color.FromArgb(236, 240, 241);
            btnKaydet.Location = new Point(591, 373);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(235, 70);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnHesapla
            // 
            btnHesapla.BackColor = Color.FromArgb(52, 73, 94);
            btnHesapla.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnHesapla.FlatAppearance.BorderSize = 2;
            btnHesapla.FlatStyle = FlatStyle.Flat;
            btnHesapla.Font = new Font("Segoe UI", 20.25F);
            btnHesapla.ForeColor = Color.FromArgb(236, 240, 241);
            btnHesapla.Location = new Point(591, 247);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(235, 70);
            btnHesapla.TabIndex = 11;
            btnHesapla.Text = "Hesapla";
            btnHesapla.UseVisualStyleBackColor = false;
            btnHesapla.Click += btnHesapla_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(51, 268);
            label5.Name = "label5";
            label5.Size = new Size(58, 32);
            label5.TabIndex = 12;
            label5.Text = "Gün";
            // 
            // txtRezervasyonID
            // 
            txtRezervasyonID.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtRezervasyonID.Location = new Point(218, 629);
            txtRezervasyonID.Name = "txtRezervasyonID";
            txtRezervasyonID.Size = new Size(157, 33);
            txtRezervasyonID.TabIndex = 13;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.FromArgb(52, 73, 94);
            btnSil.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnSil.FlatAppearance.BorderSize = 2;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI", 20.25F);
            btnSil.ForeColor = Color.FromArgb(236, 240, 241);
            btnSil.Location = new Point(184, 690);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(235, 70);
            btnSil.TabIndex = 14;
            btnSil.Text = "Rezarvasyonu Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += button1_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F);
            label6.ForeColor = Color.White;
            label6.Location = new Point(218, 555);
            label6.Name = "label6";
            label6.Size = new Size(176, 32);
            label6.TabIndex = 15;
            label6.Text = "Rezervasyon ID";
            // 
            // numKisi
            // 
            numKisi.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            numKisi.Location = new Point(218, 350);
            numKisi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numKisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numKisi.Name = "numKisi";
            numKisi.Size = new Size(157, 33);
            numKisi.TabIndex = 16;
            numKisi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F);
            label7.ForeColor = Color.White;
            label7.Location = new Point(51, 341);
            label7.Name = "label7";
            label7.Size = new Size(116, 32);
            label7.TabIndex = 17;
            label7.Text = "Kişi Sayısı";
            // 
            // FrmRezervasyon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(14, 20, 32);
            ClientSize = new Size(1021, 809);
            Controls.Add(label7);
            Controls.Add(numKisi);
            Controls.Add(label6);
            Controls.Add(btnSil);
            Controls.Add(txtRezervasyonID);
            Controls.Add(label5);
            Controls.Add(btnHesapla);
            Controls.Add(btnKaydet);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtToplam);
            Controls.Add(txtGun);
            Controls.Add(dtCikis);
            Controls.Add(dtGiris);
            Controls.Add(cmbOda);
            Controls.Add(cmbMusteri);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmRezervasyon";
            Text = "FrmRezervasyon";
            Load += FrmRezervasyon_Load;
            ((System.ComponentModel.ISupportInitialize)numKisi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbMusteri;
        private ComboBox cmbOda;
        private DateTimePicker dtGiris;
        private DateTimePicker dtCikis;
        private TextBox txtGun;
        private TextBox txtToplam;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnKaydet;
        private Button btnHesapla;
        private Label label5;
        private TextBox txtRezervasyonID;
        private Button btnSil;
        private Label label6;
        private NumericUpDown numKisi;
        private Label label7;
    }
}