using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Otel
{
    public partial class FrmOdeme : Form
    {
        private readonly TextBox _txtAra = new() { PlaceholderText = "Misafir, Oda No veya Durum ara..." };
        private readonly Label _lblErkenCikis = new();
        private readonly DataGridView _dgvGecmis = new();
        private DataTable? _rezTablo;

        public FrmOdeme()
        {
            InitializeComponent();
            AramaVeGecmisOlustur();
        }

        private void AramaVeGecmisOlustur()
        {
            _txtAra.Font = new Font("Segoe UI", 12F);
            _txtAra.Location = new Point(511, 148);
            _txtAra.Size = new Size(340, 30);
            _txtAra.TextChanged += TxtAra_TextChanged;
            Controls.Add(_txtAra);

            _lblErkenCikis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _lblErkenCikis.ForeColor = Color.FromArgb(180, 83, 9);
            _lblErkenCikis.Location = new Point(511, 488);
            _lblErkenCikis.Size = new Size(560, 26);
            _lblErkenCikis.Text = "Erken Çıkış Tarihi: -";
            Controls.Add(_lblErkenCikis);

            _dgvGecmis.Name = "dgvOdemeGecmis";
            _dgvGecmis.Location = new Point(511, 520);
            _dgvGecmis.Size = new Size(560, 170);
            Controls.Add(_dgvGecmis);
        }

        private void FrmOdeme_Load(object sender, EventArgs e)
        {
            cmbOdemeTuru.Items.Clear();
            cmbOdemeTuru.Items.AddRange(new object[] { "Nakit", "Kart" });
            cmbOdemeTuru.SelectedIndex = 0;
            dtOdemeTarihi.Value = DateTime.Now;

            dataGridViewRez.CellClick -= DataGridViewRez_CellClick;
            dataGridViewRez.CellClick += DataGridViewRez_CellClick;

            RezervasyonListele();
        }

        private void RezervasyonListele()
        {
            _rezTablo = Db.SpTabloGetir("sp_OdemeListele");
            dataGridViewRez.DataSource = _rezTablo;
            GridStil.Uygula(dataGridViewRez, "Durum", "ToplamUcret");
        }

        private void OdemeGecmisYukle(int rezId)
        {
            var dt = Db.TabloGetir(
                @"SELECT OdemeID, OdemeTarihi AS [Ödeme Tarihi], OdemeTuru AS [Tür], Tutar
                  FROM dbo.Odemeler
                  WHERE RezervasyonID = @id
                  ORDER BY OdemeTarihi DESC",
                new SqlParameter("@id", SqlDbType.Int) { Value = rezId });

            _dgvGecmis.DataSource = dt;
            GridStil.Uygula(_dgvGecmis, null, "Tutar");
        }

        private void TxtAra_TextChanged(object? sender, EventArgs e)
        {
            if (_rezTablo == null) return;
            string filtre = _txtAra.Text.Trim().Replace("'", "''");
            _rezTablo.DefaultView.RowFilter = string.IsNullOrEmpty(filtre)
                ? string.Empty
                : $"[Misafir] LIKE '%{filtre}%' OR [Oda No] LIKE '%{filtre}%' OR [Durum] LIKE '%{filtre}%'";
        }

        private void btnOdemeAl_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtRezervasyonID.Text.Trim(), out int rezID))
            {
                MessageBox.Show("Geçerli Rezervasyon ID giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tutarMetni = txtToplamUcret.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(tutarMetni, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal tutar) || tutar <= 0)
            {
                MessageBox.Show("Geçerli bir ödeme tutarı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime secilenTarih = dtOdemeTarihi.Value;

            try
            {
                Db.SpCalistir("sp_OdemeEkle",
                    new SqlParameter("@RezervasyonID", SqlDbType.Int) { Value = rezID },
                    new SqlParameter("@OdemeTarihi", SqlDbType.DateTime) { Value = secilenTarih },
                    new SqlParameter("@OdemeTuru", SqlDbType.NVarChar, 30) { Value = cmbOdemeTuru.Text.Trim() },
                    new SqlParameter("@Tutar", SqlDbType.Decimal) { Value = tutar });

                MessageBox.Show($"Ödeme kaydedildi ({secilenTarih:dd.MM.yyyy HH:mm}).", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RezervasyonListele();
                OdemeGecmisYukle(rezID);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtRezervasyonID_Leave_1(object sender, EventArgs e)
        {
            if (!int.TryParse(txtRezervasyonID.Text.Trim(), out int rezID)) return;

            using var con = Db.BaglantiAc();
            using var cmd = new SqlCommand(
                @"SELECT r.ToplamUcret - ISNULL(SUM(o.Tutar), 0)
                  FROM Rezervasyonlar r
                  LEFT JOIN Odemeler o ON r.RezervasyonID = o.RezervasyonID
                  WHERE r.RezervasyonID = @id
                  GROUP BY r.ToplamUcret", con);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = rezID;
            object? val = cmd.ExecuteScalar();
            if (val != null && val != DBNull.Value)
                txtToplamUcret.Text = Math.Max(0m, Convert.ToDecimal(val)).ToString("0.00", CultureInfo.InvariantCulture);

            OdemeGecmisYukle(rezID);
        }

        private void DataGridViewRez_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridViewRez.Rows[e.RowIndex];

            string rezStr = row.Cells["Rez No"].Value?.ToString() ?? string.Empty;
            txtRezervasyonID.Text = rezStr;
            txtToplamUcret.Text = row.Cells["Kalan"].Value?.ToString() ?? string.Empty;
            txtDurum.Text = row.Cells["Durum"].Value?.ToString() ?? string.Empty;

            object? erkenVal = row.DataGridView?.Columns.Contains("Erken Çıkış") == true
                ? row.Cells["Erken Çıkış"].Value
                : null;

            if (erkenVal != null && erkenVal != DBNull.Value && DateTime.TryParse(erkenVal.ToString(), out DateTime erkenTarih))
                _lblErkenCikis.Text = $"Erken Çıkış Tarihi: {erkenTarih:dd.MM.yyyy}";
            else
                _lblErkenCikis.Text = "Erken Çıkış Tarihi: -";

            if (int.TryParse(rezStr, out int rezID))
                OdemeGecmisYukle(rezID);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
            => DataGridViewRez_CellClick(sender, e);
    }
}