using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Otel
{
    public partial class FrmOdaIslemleri : Form
    {
        private int _secilenOdaID;

        public FrmOdaIslemleri()
        {
            InitializeComponent();
        }

        private void FrmOdaIslemleri_Load(object sender, EventArgs e)
        {
            cmbOdaTipi.Items.Clear();
            cmbOdaTipi.Items.AddRange(new object[] { "Standart", "Deluxe", "Suit" });

            cmbDurum.Items.Clear();
            cmbDurum.Items.AddRange(new object[] { "Boş", "Temizlikte" });
            cmbDurum.SelectedIndex = 0;

            var btnTemizlendi = new Button
            {
                Name = "btnTemizlendi",
                Text = "Temizlendi (Boş)",
                Size = new Size(200, 60),
                Location = new Point(923, 570),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnTemizlendi.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnTemizlendi.FlatAppearance.BorderSize = 2;
            btnTemizlendi.Click += BtnTemizlendi_Click;
            Controls.Add(btnTemizlendi);

            dataGridView1.SortCompare -= DataGridView1_SortCompare;
            dataGridView1.SortCompare += DataGridView1_SortCompare;

            dataGridView1.CellClick -= DataGridView1_CellClick;
            dataGridView1.CellClick += DataGridView1_CellClick;

            OdaListele();
        }

        private void DataGridView1_SortCompare(object? sender, DataGridViewSortCompareEventArgs e)
        {
            string colName = e.Column.Name;
            string header = e.Column.HeaderText;

            if (colName == "OdaNo" || header == "Oda No" || colName == "OdaID")
            {
                bool aOk = int.TryParse(e.CellValue1?.ToString()?.Trim(), out int a);
                bool bOk = int.TryParse(e.CellValue2?.ToString()?.Trim(), out int b);

                if (aOk && bOk)
                {
                    e.SortResult = a.CompareTo(b);
                    e.Handled = true;
                }
            }
        }

        private void OdaListele()
        {
            DataTable dt = Db.SpTabloGetir("sp_OdaListele");

            string? odaNoKol = dt.Columns.Contains("Oda No") ? "Oda No"
                             : dt.Columns.Contains("OdaNo") ? "OdaNo"
                             : null;

            if (odaNoKol != null && !dt.Columns.Contains("_SiraNo"))
            {
                dt.Columns.Add("_SiraNo", typeof(int));
                foreach (DataRow row in dt.Rows)
                {
                    row["_SiraNo"] = int.TryParse(row[odaNoKol]?.ToString()?.Trim(), out int no)
                        ? no
                        : int.MaxValue;
                }

                DataView dv = dt.DefaultView;
                dv.Sort = $"_SiraNo ASC, [{odaNoKol}] ASC";
                dataGridView1.DataSource = dv.ToTable();

                if (dataGridView1.Columns.Contains("_SiraNo"))
                    dataGridView1.Columns["_SiraNo"].Visible = false;
            }
            else
            {
                dataGridView1.DataSource = dt;
            }

            GridStil.Uygula(dataGridView1, "Durum", "Fiyat");
        }

        private void BtnTemizlendi_Click(object? sender, EventArgs e)
        {
            if (_secilenOdaID == 0)
            {
                MessageBox.Show("Önce listeden bir oda seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db.SpCalistir("sp_OdaTemizlendi",
                    new SqlParameter("@OdaID", SqlDbType.Int) { Value = _secilenOdaID });

                OdaListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool FormVerileriniAl(out string odaNo, out string odaTipi, out decimal fiyat, out string durum)
        {
            odaNo = txtOdaNo.Text.Trim();
            odaTipi = cmbOdaTipi.Text.Trim();
            durum = cmbDurum.Text.Trim();
            fiyat = 0;

            if (string.IsNullOrWhiteSpace(odaNo) || string.IsNullOrWhiteSpace(odaTipi) || string.IsNullOrWhiteSpace(durum))
            {
                MessageBox.Show("Oda no, tip ve durum zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string f = txtFiyat.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(f, NumberStyles.Any, CultureInfo.InvariantCulture, out fiyat) || fiyat < 0)
            {
                MessageBox.Show("Geçerli bir fiyat girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!FormVerileriniAl(out string odaNo, out string odaTipi, out decimal fiyat, out string durum)) return;

            try
            {
                Db.SpCalistir("sp_OdaEkle",
                    new SqlParameter("@OdaNo", SqlDbType.NVarChar, 20) { Value = odaNo },
                    new SqlParameter("@OdaTipi", SqlDbType.NVarChar, 50) { Value = odaTipi },
                    new SqlParameter("@Fiyat", SqlDbType.Decimal) { Value = fiyat },
                    new SqlParameter("@Durum", SqlDbType.NVarChar, 20) { Value = durum });

                MessageBox.Show("Oda eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OdaListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SatirSec(int rowIndex)
        {
            if (rowIndex < 0) return;
            var row = dataGridView1.Rows[rowIndex];

            if (row.Cells["OdaID"].Value != null && row.Cells["OdaID"].Value != DBNull.Value)
                _secilenOdaID = Convert.ToInt32(row.Cells["OdaID"].Value);

            txtOdaNo.Text = row.Cells["Oda No"].Value?.ToString() ?? string.Empty;
            cmbOdaTipi.Text = row.Cells["Oda Tipi"].Value?.ToString() ?? string.Empty;
            txtFiyat.Text = row.Cells["Fiyat"].Value?.ToString() ?? string.Empty;
            cmbDurum.Text = row.Cells["Durum"].Value?.ToString() ?? string.Empty;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) => SatirSec(e.RowIndex);
        private void DataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e) => SatirSec(e.RowIndex);

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_secilenOdaID == 0) return;
            if (MessageBox.Show("Odayı silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Db.SpCalistir("sp_OdaSil",
                    new SqlParameter("@OdaID", SqlDbType.Int) { Value = _secilenOdaID });

                _secilenOdaID = 0;
                OdaListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_secilenOdaID == 0) return;
            if (!FormVerileriniAl(out string odaNo, out string odaTipi, out decimal fiyat, out string durum)) return;

            try
            {
                Db.SpCalistir("sp_OdaGuncelle",
                    new SqlParameter("@OdaID", SqlDbType.Int) { Value = _secilenOdaID },
                    new SqlParameter("@OdaNo", SqlDbType.NVarChar, 20) { Value = odaNo },
                    new SqlParameter("@OdaTipi", SqlDbType.NVarChar, 50) { Value = odaTipi },
                    new SqlParameter("@Fiyat", SqlDbType.Decimal) { Value = fiyat },
                    new SqlParameter("@Durum", SqlDbType.NVarChar, 20) { Value = durum });

                MessageBox.Show("Oda güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OdaListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtFiyat_TextChanged(object sender, EventArgs e)
        {
        }

        private void cmbOdaTipi_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFiyat.Text = cmbOdaTipi.Text switch
            {
                "Standart" => "2500",
                "Deluxe" => "4000",
                "Suit" => "7500",
                _ => txtFiyat.Text
            };
        }
    }
}