namespace Otel
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnOdalar = new Button();
            btnMusteriler = new Button();
            btnOdeme = new Button();
            btnRezervasyonlar = new Button();
            panelsol = new Panel();
            btnRaporlar = new Button();
            panelust = new Panel();
            label1 = new Label();
            panelorta = new Panel();
            pictureBox2 = new PictureBox();
            panelsol.SuspendLayout();
            panelust.SuspendLayout();
            panelorta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnOdalar
            // 
            btnOdalar.BackColor = Color.FromArgb(52, 73, 94);
            btnOdalar.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnOdalar.FlatAppearance.BorderSize = 2;
            btnOdalar.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnOdalar.FlatStyle = FlatStyle.Flat;
            btnOdalar.Font = new Font("Segoe UI", 18F);
            btnOdalar.ForeColor = Color.FromArgb(236, 240, 241);
            btnOdalar.Image = (Image)resources.GetObject("btnOdalar.Image");
            btnOdalar.ImageAlign = ContentAlignment.MiddleLeft;
            btnOdalar.Location = new Point(26, 267);
            btnOdalar.Name = "btnOdalar";
            btnOdalar.Size = new Size(200, 100);
            btnOdalar.TabIndex = 5;
            btnOdalar.Text = "Oda İşlemleri";
            btnOdalar.TextAlign = ContentAlignment.MiddleRight;
            btnOdalar.UseVisualStyleBackColor = false;
            btnOdalar.Click += btnOdalar_Click;
            // 
            // btnMusteriler
            // 
            btnMusteriler.BackColor = Color.FromArgb(52, 73, 94);
            btnMusteriler.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnMusteriler.FlatAppearance.BorderSize = 2;
            btnMusteriler.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnMusteriler.FlatStyle = FlatStyle.Flat;
            btnMusteriler.Font = new Font("Segoe UI", 18F);
            btnMusteriler.ForeColor = Color.FromArgb(236, 240, 241);
            btnMusteriler.Image = (Image)resources.GetObject("btnMusteriler.Image");
            btnMusteriler.ImageAlign = ContentAlignment.MiddleLeft;
            btnMusteriler.Location = new Point(26, 137);
            btnMusteriler.Name = "btnMusteriler";
            btnMusteriler.Size = new Size(200, 100);
            btnMusteriler.TabIndex = 4;
            btnMusteriler.Text = "Müşteri";
            btnMusteriler.UseVisualStyleBackColor = false;
            btnMusteriler.Click += btnMusteriler_Click;
            // 
            // btnOdeme
            // 
            btnOdeme.BackColor = Color.FromArgb(52, 73, 94);
            btnOdeme.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnOdeme.FlatAppearance.BorderSize = 2;
            btnOdeme.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnOdeme.FlatStyle = FlatStyle.Flat;
            btnOdeme.Font = new Font("Segoe UI", 18F);
            btnOdeme.ForeColor = Color.FromArgb(236, 240, 241);
            btnOdeme.Image = (Image)resources.GetObject("btnOdeme.Image");
            btnOdeme.ImageAlign = ContentAlignment.MiddleLeft;
            btnOdeme.Location = new Point(26, 525);
            btnOdeme.Name = "btnOdeme";
            btnOdeme.Size = new Size(200, 100);
            btnOdeme.TabIndex = 7;
            btnOdeme.Text = "Ödeme";
            btnOdeme.UseVisualStyleBackColor = false;
            btnOdeme.Click += btnOdeme_Click;
            // 
            // btnRezervasyonlar
            // 
            btnRezervasyonlar.BackColor = Color.FromArgb(52, 73, 94);
            btnRezervasyonlar.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnRezervasyonlar.FlatAppearance.BorderSize = 2;
            btnRezervasyonlar.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnRezervasyonlar.FlatStyle = FlatStyle.Flat;
            btnRezervasyonlar.Font = new Font("Segoe UI", 18F);
            btnRezervasyonlar.ForeColor = Color.FromArgb(236, 240, 241);
            btnRezervasyonlar.Image = (Image)resources.GetObject("btnRezervasyonlar.Image");
            btnRezervasyonlar.ImageAlign = ContentAlignment.MiddleLeft;
            btnRezervasyonlar.Location = new Point(26, 397);
            btnRezervasyonlar.Name = "btnRezervasyonlar";
            btnRezervasyonlar.Size = new Size(200, 100);
            btnRezervasyonlar.TabIndex = 6;
            btnRezervasyonlar.Text = "Rezarvasyon";
            btnRezervasyonlar.TextAlign = ContentAlignment.MiddleRight;
            btnRezervasyonlar.UseVisualStyleBackColor = false;
            btnRezervasyonlar.Click += btnRezervasyonlar_Click;
            // 
            // panelsol
            // 
            panelsol.BackColor = Color.FromArgb(44, 62, 80);
            panelsol.Controls.Add(btnRaporlar);
            panelsol.Controls.Add(btnMusteriler);
            panelsol.Controls.Add(btnOdalar);
            panelsol.Controls.Add(btnRezervasyonlar);
            panelsol.Controls.Add(btnOdeme);
            panelsol.Dock = DockStyle.Left;
            panelsol.Location = new Point(0, 0);
            panelsol.Name = "panelsol";
            panelsol.Size = new Size(271, 894);
            panelsol.TabIndex = 8;
            // 
            // btnRaporlar
            // 
            btnRaporlar.BackColor = Color.FromArgb(52, 73, 94);
            btnRaporlar.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnRaporlar.FlatAppearance.BorderSize = 2;
            btnRaporlar.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnRaporlar.FlatStyle = FlatStyle.Flat;
            btnRaporlar.Font = new Font("Segoe UI", 18F);
            btnRaporlar.ForeColor = Color.FromArgb(236, 240, 241);
            btnRaporlar.ImageAlign = ContentAlignment.MiddleLeft;
            btnRaporlar.Location = new Point(26, 666);
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.Size = new Size(200, 100);
            btnRaporlar.TabIndex = 8;
            btnRaporlar.Text = "Raporlar";
            btnRaporlar.UseVisualStyleBackColor = false;
            btnRaporlar.Click += btnRaporlar_Click;
            // 
            // panelust
            // 
            panelust.BackColor = Color.FromArgb(14, 20, 32);
            panelust.Controls.Add(label1);
            panelust.Dock = DockStyle.Top;
            panelust.Location = new Point(271, 0);
            panelust.Name = "panelust";
            panelust.Size = new Size(1434, 100);
            panelust.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(241, 196, 15);
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Tw Cen MT Condensed Extra Bold", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(732, 9);
            label1.Name = "label1";
            label1.Size = new Size(240, 57);
            label1.TabIndex = 0;
            label1.Text = "Motto Hotel";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelorta
            // 
            panelorta.BackColor = Color.FromArgb(14, 20, 32);
            panelorta.Controls.Add(pictureBox2);
            panelorta.Dock = DockStyle.Fill;
            panelorta.ForeColor = Color.FromArgb(14, 20, 32);
            panelorta.Location = new Point(271, 100);
            panelorta.Name = "panelorta";
            panelorta.Size = new Size(1434, 794);
            panelorta.TabIndex = 10;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(14, 20, 32);
            pictureBox2.ErrorImage = (Image)resources.GetObject("pictureBox2.ErrorImage");
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(51, -88);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(1536, 1024);
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1705, 894);
            Controls.Add(panelorta);
            Controls.Add(panelust);
            Controls.Add(panelsol);
            Name = "Form1";
            SizeGripStyle = SizeGripStyle.Show;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            panelsol.ResumeLayout(false);
            panelust.ResumeLayout(false);
            panelust.PerformLayout();
            panelorta.ResumeLayout(false);
            panelorta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnOdalar;
        private Button btnMusteriler;
        private Button btnOdeme;
        private Button btnRezervasyonlar;
        private Panel panelsol;
        private Panel panelust;
        private Panel panelorta;
        private Label label1;
        private PictureBox pictureBox2;
        private Button btnRaporlar;
    }
}
