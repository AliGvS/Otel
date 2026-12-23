using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Otel
{
    public partial class FrmMusteriIslemleri : Form
    {
        private int _secilenMusteriID;

        public FrmMusteriIslemleri()
        {
            InitializeComponent();
        }

        private void FrmMusteriIslemleri_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "Erkek", "Kadın" });
            MusteriListele();
        }

        private void MusteriListele()
        {
            dataGridView1.DataSource = Db.SpTabloGetir("sp_MusteriListele");
            GridStil.Uygula(dataGridView1);
        }

        private void AlanlariTemizle()
        {
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtTC.Clear();
            comboBox1.SelectedIndex = -1;
            _secilenMusteriID = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string tc = txtTC.Text.Trim();
            string cinsiyet = comboBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(adSoyad) || tc.Length != 11 || !tc.All(char.IsDigit))
            {
                MessageBox.Show("Ad Soyad zorunludur ve TC Kimlik 11 haneli rakam olmalıdır.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db.SpCalistir("sp_MusteriEkle",
                    new SqlParameter("@AdSoyad", SqlDbType.NVarChar, 100) { Value = adSoyad },
                    new SqlParameter("@Telefon", SqlDbType.NVarChar, 20) { Value = telefon },
                    new SqlParameter("@TC", SqlDbType.Char, 11) { Value = tc },
                    new SqlParameter("@Cinsiyet", SqlDbType.NVarChar, 10) { Value = cinsiyet });

                IslemLog.Yaz("MUSTERI_EKLE", $"{adSoyad} ({tc}) eklendi.");
                MessageBox.Show("Müşteri eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AlanlariTemizle();
                MusteriListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];

            _secilenMusteriID = Convert.ToInt32(row.Cells["MusteriID"].Value);
            txtAdSoyad.Text = row.Cells["Ad Soyad"].Value?.ToString() ?? string.Empty;
            txtTC.Text = row.Cells["TC Kimlik"].Value?.ToString() ?? string.Empty;
            txtTelefon.Text = row.Cells["Telefon"].Value?.ToString() ?? string.Empty;
            comboBox1.Text = row.Cells["Cinsiyet"].Value?.ToString() ?? string.Empty;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int id = _secilenMusteriID;
            if (id == 0 && dataGridView1.CurrentRow != null)
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MusteriID"].Value);

            if (id == 0)
            {
                MessageBox.Show("Lütfen silinecek müşteriyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili müşteriyi silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Db.SpCalistir("sp_MusteriSil",
                    new SqlParameter("@MusteriID", SqlDbType.Int) { Value = id });

                IslemLog.Yaz("MUSTERI_SIL", $"MusteriID={id} silindi.");
                MessageBox.Show("Müşteri silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AlanlariTemizle();
                MusteriListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int id = _secilenMusteriID;
            if (id == 0 && dataGridView1.CurrentRow != null)
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MusteriID"].Value);

            if (id == 0)
            {
                MessageBox.Show("Lütfen listeden güncellenecek müşteriyi seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string adSoyad = txtAdSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string tc = txtTC.Text.Trim();
            string cinsiyet = comboBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(adSoyad) || tc.Length != 11 || !tc.All(char.IsDigit))
            {
                MessageBox.Show("Ad Soyad zorunludur ve TC Kimlik 11 haneli rakam olmalıdır.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db.SpCalistir("sp_MusteriGuncelle",
                    new SqlParameter("@MusteriID", SqlDbType.Int) { Value = id },
                    new SqlParameter("@AdSoyad", SqlDbType.NVarChar, 100) { Value = adSoyad },
                    new SqlParameter("@Telefon", SqlDbType.NVarChar, 20) { Value = telefon },
                    new SqlParameter("@TC", SqlDbType.Char, 11) { Value = tc },
                    new SqlParameter("@Cinsiyet", SqlDbType.NVarChar, 10) { Value = string.IsNullOrWhiteSpace(cinsiyet) ? DBNull.Value : cinsiyet });

                IslemLog.Yaz("MUSTERI_GUNCELLE", $"MusteriID={id} ({adSoyad}) güncellendi.");
                MessageBox.Show("Müşteri bilgileri güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                AlanlariTemizle();
                MusteriListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}