namespace Otel
{
    partial class FrmMusteriIslemleri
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
            button1 = new Button();
            txtAdSoyad = new TextBox();
            txtTelefon = new TextBox();
            txtTC = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            comboBox1 = new ComboBox();
            label4 = new Label();
            button2 = new Button();
            dataGridView1 = new DataGridView();
            label5 = new Label();
            btnGuncelle = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(52, 73, 94);
            button1.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 20.25F);
            button1.ForeColor = Color.FromArgb(236, 240, 241);
            button1.Location = new Point(611, 52);
            button1.Name = "button1";
            button1.Size = new Size(200, 100);
            button1.TabIndex = 0;
            button1.Text = "Kaydet";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Font = new Font("Segoe UI", 14.25F);
            txtAdSoyad.Location = new Point(223, 75);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(147, 33);
            txtAdSoyad.TabIndex = 1;
            // 
            // txtTelefon
            // 
            txtTelefon.Font = new Font("Segoe UI", 14.25F);
            txtTelefon.Location = new Point(223, 139);
            txtTelefon.MaxLength = 11;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(147, 33);
            txtTelefon.TabIndex = 2;
            // 
            // txtTC
            // 
            txtTC.Font = new Font("Segoe UI", 14.25F);
            txtTC.Location = new Point(223, 209);
            txtTC.MaxLength = 11;
            txtTC.Name = "txtTC";
            txtTC.Size = new Size(147, 33);
            txtTC.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(60, 75);
            label1.Name = "label1";
            label1.Size = new Size(115, 32);
            label1.TabIndex = 4;
            label1.Text = "Ad Soyad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(60, 136);
            label2.Name = "label2";
            label2.Size = new Size(132, 32);
            label2.TabIndex = 5;
            label2.Text = "Telefon No";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(60, 210);
            label3.Name = "label3";
            label3.Size = new Size(41, 32);
            label3.TabIndex = 6;
            label3.Text = "TC";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(223, 274);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(147, 33);
            comboBox1.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(60, 271);
            label4.Name = "label4";
            label4.Size = new Size(98, 32);
            label4.TabIndex = 8;
            label4.Text = "Cinsiyet";
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(52, 73, 94);
            button2.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            button2.FlatAppearance.BorderSize = 2;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 20.25F);
            button2.ForeColor = Color.FromArgb(236, 240, 241);
            button2.Location = new Point(915, 52);
            button2.Name = "button2";
            button2.Size = new Size(200, 100);
            button2.TabIndex = 9;
            button2.Text = "Sil";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(313, 528);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(570, 198);
            dataGridView1.TabIndex = 10;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label5.ForeColor = Color.White;
            label5.Location = new Point(523, 418);
            label5.Name = "label5";
            label5.Size = new Size(122, 32);
            label5.TabIndex = 11;
            label5.Text = "Müşteriler";
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.FromArgb(52, 73, 94);
            btnGuncelle.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnGuncelle.FlatAppearance.BorderSize = 2;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI", 20.25F);
            btnGuncelle.ForeColor = Color.FromArgb(236, 240, 241);
            btnGuncelle.Location = new Point(766, 203);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(200, 100);
            btnGuncelle.TabIndex = 12;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // FrmMusteriIslemleri
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(14, 20, 32);
            ClientSize = new Size(1261, 787);
            Controls.Add(btnGuncelle);
            Controls.Add(label5);
            Controls.Add(dataGridView1);
            Controls.Add(button2);
            Controls.Add(label4);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtTC);
            Controls.Add(txtTelefon);
            Controls.Add(txtAdSoyad);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmMusteriIslemleri";
            Text = "FrmMusteriIslemleri";
            Load += FrmMusteriIslemleri_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox txtAdSoyad;
        private TextBox txtTelefon;
        private TextBox txtTC;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox comboBox1;
        private Label label4;
        private Button button2;
        private DataGridView dataGridView1;
        private Label label5;
        private Button btnGuncelle;
    }
}