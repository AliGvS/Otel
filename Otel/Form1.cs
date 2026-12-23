using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otel
{
    public partial class Form1 : Form
    {
        public const string ConnectionString = Db.ConnectionString;

        private static readonly Color NormalButonRengi = Color.FromArgb(52, 73, 94);
        private static readonly Color AktifButonRengi = Color.FromArgb(30, 136, 229);
        private static readonly Color HoverButonRengi = Color.FromArgb(68, 94, 120);
        private static readonly Color YaziRengi = Color.FromArgb(236, 240, 241);

        private Form? _aktifForm;
        private Button? _aktifButon;

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            foreach (Button btn in new[] { btnMusteriler, btnOdalar, btnRezervasyonlar, btnOdeme })
            {
                btn.BackColor = NormalButonRengi;
                btn.ForeColor = YaziRengi;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
                btn.FlatAppearance.BorderSize = 2;
                btn.FlatAppearance.MouseOverBackColor = HoverButonRengi;
                btn.FlatAppearance.MouseDownBackColor = AktifButonRengi;
                btn.UseVisualStyleBackColor = false;
            }
        }

        private void FormAc<TForm>(Button seciliButon) where TForm : Form, new()
        {
            if (_aktifForm is TForm && !_aktifForm.IsDisposed)
            {
                _aktifForm.BringToFront();
                AktifButonuVurgula(seciliButon);
                return;
            }

            foreach (Control ctrl in panelorta.Controls)
                ctrl.Dispose();
            panelorta.Controls.Clear();

            var yeniForm = new TForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            panelorta.Controls.Add(yeniForm);
            yeniForm.Show();

            _aktifForm = yeniForm;
            AktifButonuVurgula(seciliButon);
        }

        private void AktifButonuVurgula(Button seciliButon)
        {
            if (_aktifButon != null && !_aktifButon.IsDisposed)
            {
                _aktifButon.BackColor = NormalButonRengi;
                _aktifButon.ForeColor = YaziRengi;
            }

            _aktifButon = seciliButon;
            _aktifButon.BackColor = AktifButonRengi;
            _aktifButon.ForeColor = Color.White;
        }

        private void btnMusteriler_Click(object sender, EventArgs e) => FormAc<FrmMusteriIslemleri>(btnMusteriler);
        private void btnOdalar_Click(object sender, EventArgs e) => FormAc<FrmOdaIslemleri>(btnOdalar);
        private void btnRezervasyonlar_Click(object sender, EventArgs e) => FormAc<FrmRezervasyon>(btnRezervasyonlar);
        private void btnOdeme_Click(object sender, EventArgs e) => FormAc<FrmOdeme>(btnOdeme);
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            new FrmRaporlar().ShowDialog();
        }
    }
}









