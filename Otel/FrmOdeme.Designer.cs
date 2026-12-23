namespace Otel
{
    partial class FrmOdeme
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
            btnOdemeAl = new Button();
            txtRezervasyonID = new TextBox();
            txtToplamUcret = new TextBox();
            cmbOdemeTuru = new ComboBox();
            dtOdemeTarihi = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            dataGridViewRez = new DataGridView();
            label4 = new Label();
            txtOdemeID = new TextBox();
            txtDurum = new TextBox();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRez).BeginInit();
            SuspendLayout();
            // 
            // btnOdemeAl
            // 
            btnOdemeAl.BackColor = Color.FromArgb(52, 73, 94);
            btnOdemeAl.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnOdemeAl.FlatAppearance.BorderSize = 2;
            btnOdemeAl.FlatStyle = FlatStyle.Flat;
            btnOdemeAl.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnOdemeAl.ForeColor = SystemColors.ControlLightLight;
            btnOdemeAl.Location = new Point(158, 539);
            btnOdemeAl.Name = "btnOdemeAl";
            btnOdemeAl.Size = new Size(208, 91);
            btnOdemeAl.TabIndex = 0;
            btnOdemeAl.Text = "Ödeme al";
            btnOdemeAl.UseVisualStyleBackColor = false;
            btnOdemeAl.Click += btnOdemeAl_Click;
            // 
            // txtRezervasyonID
            // 
            txtRezervasyonID.Font = new Font("Segoe UI", 14.25F);
            txtRezervasyonID.Location = new Point(295, 93);
            txtRezervasyonID.Name = "txtRezervasyonID";
            txtRezervasyonID.Size = new Size(121, 33);
            txtRezervasyonID.TabIndex = 1;
            txtRezervasyonID.Leave += txtRezervasyonID_Leave_1;
            // 
            // txtToplamUcret
            // 
            txtToplamUcret.Font = new Font("Segoe UI", 14.25F);
            txtToplamUcret.Location = new Point(295, 182);
            txtToplamUcret.Name = "txtToplamUcret";
            txtToplamUcret.Size = new Size(121, 33);
            txtToplamUcret.TabIndex = 2;
            // 
            // cmbOdemeTuru
            // 
            cmbOdemeTuru.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbOdemeTuru.FormattingEnabled = true;
            cmbOdemeTuru.Location = new Point(295, 270);
            cmbOdemeTuru.Name = "cmbOdemeTuru";
            cmbOdemeTuru.Size = new Size(121, 33);
            cmbOdemeTuru.TabIndex = 3;
            // 
            // dtOdemeTarihi
            // 
            dtOdemeTarihi.CalendarFont = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            dtOdemeTarihi.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            dtOdemeTarihi.Location = new Point(875, 459);
            dtOdemeTarihi.Name = "dtOdemeTarihi";
            dtOdemeTarihi.Size = new Size(272, 33);
            dtOdemeTarihi.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(79, 90);
            label1.Name = "label1";
            label1.Size = new Size(185, 32);
            label1.TabIndex = 5;
            label1.Text = "Rezervasyon No";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(92, 179);
            label2.Name = "label2";
            label2.Size = new Size(155, 32);
            label2.TabIndex = 6;
            label2.Text = "Toplam Ücret";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(98, 267);
            label3.Name = "label3";
            label3.Size = new Size(149, 32);
            label3.TabIndex = 7;
            label3.Text = "Ödeme Türü";
            // 
            // dataGridViewRez
            // 
            dataGridViewRez.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRez.Location = new Point(511, 187);
            dataGridViewRez.Name = "dataGridViewRez";
            dataGridViewRez.Size = new Size(941, 226);
            dataGridViewRez.TabIndex = 8;
            dataGridViewRez.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.ForeColor = Color.White;
            label4.Location = new Point(916, 114);
            label4.Name = "label4";
            label4.Size = new Size(164, 32);
            label4.TabIndex = 9;
            label4.Text = "Ödeme Listesi";
            // 
            // txtOdemeID
            // 
            txtOdemeID.Font = new Font("Segoe UI", 14.25F);
            txtOdemeID.Location = new Point(295, 356);
            txtOdemeID.Name = "txtOdemeID";
            txtOdemeID.Size = new Size(121, 33);
            txtOdemeID.TabIndex = 10;
            // 
            // txtDurum
            // 
            txtDurum.Font = new Font("Segoe UI", 14.25F);
            txtDurum.Location = new Point(295, 430);
            txtDurum.Name = "txtDurum";
            txtDurum.Size = new Size(121, 33);
            txtDurum.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(98, 427);
            label5.Name = "label5";
            label5.Size = new Size(88, 32);
            label5.TabIndex = 12;
            label5.Text = "Durum";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F);
            label6.ForeColor = Color.White;
            label6.Location = new Point(98, 353);
            label6.Name = "label6";
            label6.Size = new Size(132, 32);
            label6.TabIndex = 13;
            label6.Text = "Ödeme No";
            // 
            // FrmOdeme
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(14, 20, 32);
            ClientSize = new Size(1464, 789);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtDurum);
            Controls.Add(txtOdemeID);
            Controls.Add(label4);
            Controls.Add(dataGridViewRez);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtOdemeTarihi);
            Controls.Add(cmbOdemeTuru);
            Controls.Add(txtToplamUcret);
            Controls.Add(txtRezervasyonID);
            Controls.Add(btnOdemeAl);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmOdeme";
            Text = "FrmOdeme";
            Load += FrmOdeme_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewRez).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnOdemeAl;
        private TextBox txtRezervasyonID;
        private TextBox txtToplamUcret;
        private ComboBox cmbOdemeTuru;
        private DateTimePicker dtOdemeTarihi;
        private Label label1;
        private Label label2;
        private Label label3;
        private DataGridView dataGridViewRez;
        private Label label4;
        private TextBox txtOdemeID;
        private TextBox txtDurum;
        private Label label5;
        private Label label6;
    }
}