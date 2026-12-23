namespace Otel
{
    partial class FrmOdaIslemleri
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
            btnEkle = new Button();
            txtOdaNo = new TextBox();
            cmbOdaTipi = new ComboBox();
            cmbDurum = new ComboBox();
            btnGuncelle = new Button();
            btnSil = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtFiyat = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.FromArgb(52, 73, 94);
            btnEkle.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnEkle.FlatAppearance.BorderSize = 2;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI", 20.25F);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(314, 449);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(200, 100);
            btnEkle.TabIndex = 0;
            btnEkle.Text = "Oda Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // txtOdaNo
            // 
            txtOdaNo.Font = new Font("Segoe UI", 14.25F);
            txtOdaNo.Location = new Point(207, 74);
            txtOdaNo.Name = "txtOdaNo";
            txtOdaNo.Size = new Size(121, 33);
            txtOdaNo.TabIndex = 1;
            // 
            // cmbOdaTipi
            // 
            cmbOdaTipi.Font = new Font("Segoe UI", 14.25F);
            cmbOdaTipi.FormattingEnabled = true;
            cmbOdaTipi.Location = new Point(207, 226);
            cmbOdaTipi.Name = "cmbOdaTipi";
            cmbOdaTipi.Size = new Size(121, 33);
            cmbOdaTipi.TabIndex = 3;
            cmbOdaTipi.SelectedIndexChanged += cmbOdaTipi_SelectedIndexChanged;
            // 
            // cmbDurum
            // 
            cmbDurum.Font = new Font("Segoe UI", 14.25F);
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(207, 310);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(121, 33);
            cmbDurum.TabIndex = 4;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.FromArgb(52, 73, 94);
            btnGuncelle.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnGuncelle.FlatAppearance.BorderSize = 2;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI", 20.25F);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(629, 449);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(200, 100);
            btnGuncelle.TabIndex = 5;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.FromArgb(52, 73, 94);
            btnSil.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnSil.FlatAppearance.BorderSize = 2;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI", 20.25F);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(923, 449);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(200, 100);
            btnSil.TabIndex = 6;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(669, 70);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(558, 210);
            dataGridView1.TabIndex = 7;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(43, 70);
            label1.Name = "label1";
            label1.Size = new Size(97, 32);
            label1.TabIndex = 8;
            label1.Text = "Oda No";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(43, 143);
            label2.Name = "label2";
            label2.Size = new Size(64, 32);
            label2.TabIndex = 9;
            label2.Text = "Fiyat";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(43, 223);
            label3.Name = "label3";
            label3.Size = new Size(104, 32);
            label3.TabIndex = 10;
            label3.Text = "Oda Tipi";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(43, 307);
            label4.Name = "label4";
            label4.Size = new Size(153, 32);
            label4.TabIndex = 11;
            label4.Text = "Oda Durumu";
            // 
            // txtFiyat
            // 
            txtFiyat.Font = new Font("Segoe UI", 14.25F);
            txtFiyat.Location = new Point(207, 146);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(121, 33);
            txtFiyat.TabIndex = 12;
            // 
            // FrmOdaIslemleri
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(14, 20, 32);
            ClientSize = new Size(1300, 757);
            Controls.Add(txtFiyat);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(cmbDurum);
            Controls.Add(cmbOdaTipi);
            Controls.Add(txtOdaNo);
            Controls.Add(btnEkle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmOdaIslemleri";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmOdaIslemleri";
            Load += FrmOdaIslemleri_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEkle;
        private TextBox txtOdaNo;
        private ComboBox cmbOdaTipi;
        private ComboBox cmbDurum;
        private Button btnGuncelle;
        private Button btnSil;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtFiyat;
    }
}