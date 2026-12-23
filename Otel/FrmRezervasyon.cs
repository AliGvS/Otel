using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Otel
{
    public partial class FrmRezervasyon : Form
    {
        private readonly DataGridView _dgvRezervasyonlar = new();
        private bool _senkronizeEdiliyor;

        public FrmRezervasyon()
        {
            InitializeComponent();
            GridOlustur();
        }

        private void GridOlustur()
        {
            var btnCheckIn = new Button
            {
                Name = "btnCheckIn",
                Text = "Giriş Yap (Check-In)",
                Location = new Point(450, 470),
                Size = new Size(260, 40),
                BackColor = Color.FromArgb(22, 101, 52),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.Click += BtnCheckIn_Click;
            Controls.Add(btnCheckIn);

            var btnCheckOut = new Button
            {
                Name = "btnCheckOut",
                Text = "Çıkış Yap (Check-Out)",
                Location = new Point(730, 470),
                Size = new Size(260, 40),
                BackColor = Color.FromArgb(153, 27, 27),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnCheckOut.FlatAppearance.BorderSize = 0;
            btnCheckOut.Click += BtnCheckOut_Click;
            Controls.Add(btnCheckOut);

            _dgvRezervasyonlar.Name = "dgvRezervasyonlar";
            _dgvRezervasyonlar.Location = new Point(450, 520);
            _dgvRezervasyonlar.Size = new Size(540, 240);
            _dgvRezervasyonlar.CellClick += DgvRezervasyonlar_CellClick;
            Controls.Add(_dgvRezervasyonlar);
        }

        private void FrmRezervasyon_Load(object sender, EventArgs e)
        {
            dtGiris.MinDate = DateTime.Today;
            dtGiris.Value = DateTime.Today;
            dtCikis.MinDate = dtGiris.Value.AddDays(1);
            dtCikis.Value = dtGiris.Value.AddDays(1);

            txtGun.Leave -= txtGun_Leave;
            txtGun.Leave += txtGun_Leave;

            cmbOda.SelectedIndexChanged -= CmbOda_SelectedIndexChanged;
            cmbOda.SelectedIndexChanged += CmbOda_SelectedIndexChanged;

            MusteriGetir();
            BosOdalarGetir();
            RezervasyonGridYukle();
            TarihtenGunVeTutarGuncelle();
            OdaKapasiteSenkronla();
        }

        private void CmbOda_SelectedIndexChanged(object? sender, EventArgs e)
        {
            OdaKapasiteSenkronla();
            TarihtenGunVeTutarGuncelle();
        }

        private void MusteriGetir()
        {
            cmbMusteri.Sorted = false;

            var dt = Db.TabloGetir(
                @"SELECT MusteriID, AdSoyad FROM Musteriler
                  WHERE MusteriID NOT IN (
                      SELECT MusteriID FROM Rezervasyonlar
                      WHERE Durum IN ('Beklemede', 'CheckIn')
                  ) ORDER BY AdSoyad");

            cmbMusteri.DataSource = null;
            cmbMusteri.DisplayMember = "AdSoyad";
            cmbMusteri.ValueMember = "MusteriID";
            cmbMusteri.DataSource = dt;
            cmbMusteri.SelectedIndex = -1;
        }

        private void BosOdalarGetir()
        {
            cmbOda.Sorted = false;

            var dt = Db.TabloGetir(
                @"SELECT OdaID, OdaNo FROM Odalar
                  WHERE Durum = 'Boş'
                    AND OdaID NOT IN (
                        SELECT OdaID FROM Rezervasyonlar
                        WHERE Durum IN ('Beklemede', 'CheckIn')
                    )
                  ORDER BY
                      CASE WHEN TRY_CAST(OdaNo AS INT) IS NULL THEN 1 ELSE 0 END,
                      TRY_CAST(OdaNo AS INT),
                      OdaNo");

            cmbOda.DataSource = null;
            cmbOda.DisplayMember = "OdaNo";
            cmbOda.ValueMember = "OdaID";
            cmbOda.DataSource = dt;
            cmbOda.SelectedIndex = -1;
            OdaKapasiteSenkronla();
        }

        private void RezervasyonGridYukle()
        {
            _dgvRezervasyonlar.DataSource = Db.SpTabloGetir("sp_RezervasyonListele");
            GridStil.Uygula(_dgvRezervasyonlar, "Durum", "Tutar");
        }

        private void DgvRezervasyonlar_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtRezervasyonID.Text = _dgvRezervasyonlar.Rows[e.RowIndex].Cells["Rez No"].Value?.ToString() ?? string.Empty;
        }

        private string SeciliDurumAl()
        {
            if (_dgvRezervasyonlar.CurrentRow == null) return string.Empty;
            return _dgvRezervasyonlar.CurrentRow.Cells["Durum"].Value?.ToString()?.Trim() ?? string.Empty;
        }

        private bool SeciliIdAl(ComboBox cmb, out int id)
        {
            id = 0;
            if (cmb.SelectedValue == null || cmb.SelectedValue is DataRowView) return false;
            return int.TryParse(cmb.SelectedValue.ToString(), out id) && id > 0;
        }

        private decimal OdaFiyatGetir(int odaId)
        {
            using var con = Db.BaglantiAc();
            using var cmd = new SqlCommand("SELECT Fiyat FROM Odalar WHERE OdaID = @id", con);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = odaId;
            object? val = cmd.ExecuteScalar();
            return (val != null && val != DBNull.Value) ? Convert.ToDecimal(val) : 0m;
        }

        private int OdaMaxKisiGetir(int odaId)
        {
            using var con = Db.BaglantiAc();
            using var cmd = new SqlCommand("SELECT ISNULL(MaxKisi, 2) FROM Odalar WHERE OdaID = @id", con);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = odaId;
            object? val = cmd.ExecuteScalar();
            return (val != null && val != DBNull.Value) ? Convert.ToInt32(val) : 2;
        }

        private void OdaKapasiteSenkronla()
        {
            if (!SeciliIdAl(cmbOda, out int odaId)) return;

            int maxKisi = Math.Max(1, OdaMaxKisiGetir(odaId));
            numKisi.Minimum = 1;
            numKisi.Maximum = maxKisi;

            if (numKisi.Value > maxKisi)
                numKisi.Value = maxKisi;
        }

        private void TarihtenGunVeTutarGuncelle()
        {
            if (_senkronizeEdiliyor) return;
            _senkronizeEdiliyor = true;

            try
            {
                DateTime giris = dtGiris.Value.Date;
                dtCikis.MinDate = giris.AddDays(1);
                if (dtCikis.Value.Date <= giris)
                    dtCikis.Value = dtCikis.MinDate;

                int gun = (dtCikis.Value.Date - giris).Days;
                txtGun.Text = gun.ToString();

                if (SeciliIdAl(cmbOda, out int odaId))
                    txtToplam.Text = (gun * OdaFiyatGetir(odaId)).ToString("0.00", CultureInfo.InvariantCulture);
            }
            finally { _senkronizeEdiliyor = false; }
        }

        private void txtGun_Leave(object? sender, EventArgs e)
        {
            if (_senkronizeEdiliyor) return;
            if (!int.TryParse(txtGun.Text.Trim(), out int gun) || gun <= 0)
            {
                MessageBox.Show("Gün sayısı en az 1 olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TarihtenGunVeTutarGuncelle();
                return;
            }

            _senkronizeEdiliyor = true;
            try
            {
                DateTime yeniCikis = dtGiris.Value.Date.AddDays(gun);
                if (yeniCikis < dtCikis.MinDate) dtCikis.MinDate = yeniCikis;
                dtCikis.Value = yeniCikis;

                if (SeciliIdAl(cmbOda, out int odaId))
                    txtToplam.Text = (gun * OdaFiyatGetir(odaId)).ToString("0.00", CultureInfo.InvariantCulture);
            }
            finally { _senkronizeEdiliyor = false; }
        }

        private void dtGiris_ValueChanged(object sender, EventArgs e) => TarihtenGunVeTutarGuncelle();
        private void dtCikis_ValueChanged(object sender, EventArgs e) => TarihtenGunVeTutarGuncelle();
        private void btnHesapla_Click(object sender, EventArgs e) => txtGun_Leave(sender, e);

        private void BtnCheckIn_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtRezervasyonID.Text.Trim(), out int rezId) || rezId <= 0)
            {
                MessageBox.Show("Önce tablodan bir rezervasyon seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string durum = SeciliDurumAl();
            if (durum == "CheckIn")
            {
                MessageBox.Show("Bu misafir zaten giriş (Check-In) yapmış.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (durum == "CheckOut" || durum == "ErkenCikis")
            {
                MessageBox.Show("Çıkışı yapılmış rezervasyona tekrar Check-In yapılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db.SpCalistir("sp_RezervasyonDurumGuncelle",
                    new SqlParameter("@RezervasyonID", SqlDbType.Int) { Value = rezId },
                    new SqlParameter("@YeniDurum", SqlDbType.NVarChar, 20) { Value = "CheckIn" },
                    new SqlParameter("@OdaDurumu", SqlDbType.NVarChar, 20) { Value = "Dolu" });

                MusteriGetir();
                BosOdalarGetir();
                RezervasyonGridYukle();
                MessageBox.Show("Misafir girişi (Check-In) yapıldı.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCheckOut_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtRezervasyonID.Text.Trim(), out int rezId) || rezId <= 0)
            {
                MessageBox.Show("Önce tablodan bir rezervasyon seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string durum = SeciliDurumAl();
            if (durum == "CheckOut" || durum == "ErkenCikis")
            {
                MessageBox.Show("Bu rezervasyonun çıkışı zaten yapılmış.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Db.SpCalistir("sp_RezervasyonErkenCikis",
                    new SqlParameter("@RezervasyonID", SqlDbType.Int) { Value = rezId });

                MusteriGetir();
                BosOdalarGetir();
                RezervasyonGridYukle();
                MessageBox.Show("Çıkış işlemi tamamlandı, oda 'Temizlikte' durumuna alındı.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (!SeciliIdAl(cmbMusteri, out int musteriId) || !SeciliIdAl(cmbOda, out int odaId))
            {
                MessageBox.Show("Müşteri ve oda seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtGun.Text.Trim(), out int gun) || gun <= 0)
            {
                MessageBox.Show("Geçerli gün sayısı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int kisiSayisi = Convert.ToInt32(numKisi.Value);
            int maxKisi = OdaMaxKisiGetir(odaId);
            if (kisiSayisi > maxKisi)
            {
                MessageBox.Show($"Bu oda en fazla {maxKisi} kişi kapasitelidir.", "Kapasite Uyarısı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numKisi.Value = Math.Max(1, maxKisi);
                return;
            }

            DateTime giris = dtGiris.Value.Date;
            DateTime cikis = giris.AddDays(gun);
            decimal toplamUcret = gun * OdaFiyatGetir(odaId);

            try
            {
                Db.SpCalistir("sp_RezervasyonEkle",
                    new SqlParameter("@MusteriID", SqlDbType.Int) { Value = musteriId },
                    new SqlParameter("@OdaID", SqlDbType.Int) { Value = odaId },
                    new SqlParameter("@GirisTarihi", SqlDbType.Date) { Value = giris },
                    new SqlParameter("@CikisTarihi", SqlDbType.Date) { Value = cikis },
                    new SqlParameter("@GunSayisi", SqlDbType.Int) { Value = gun },
                    new SqlParameter("@KisiSayisi", SqlDbType.Int) { Value = kisiSayisi },
                    new SqlParameter("@ToplamUcret", SqlDbType.Decimal) { Value = toplamUcret });

                MessageBox.Show($"Rezervasyon kaydedildi ({gun} gün, {cikis:dd.MM.yyyy} çıkış, {toplamUcret:0.00} TL).",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MusteriGetir();
                BosOdalarGetir();
                RezervasyonGridYukle();
                TarihtenGunVeTutarGuncelle();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtRezervasyonID.Text.Trim(), out int rezId) || rezId <= 0)
            {
                MessageBox.Show("Geçerli Rezervasyon ID girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db.SpCalistir("sp_RezervasyonSil",
                    new SqlParameter("@RezervasyonID", SqlDbType.Int) { Value = rezId },
                    new SqlParameter("@OdemeleriSil", SqlDbType.Bit) { Value = false });
            }
            catch (SqlException ex) when (ex.Number == 50007)
            {
                if (MessageBox.Show("Bu rezervasyona ait ödeme kayıtları var. İptal/silme ile birlikte silinsin mi?",
                    "Ödeme Uyarısı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                Db.SpCalistir("sp_RezervasyonSil",
                    new SqlParameter("@RezervasyonID", SqlDbType.Int) { Value = rezId },
                    new SqlParameter("@OdemeleriSil", SqlDbType.Bit) { Value = true });
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Rezervasyon kapatıldı, oda 'Temizlikte' durumuna alındı.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtRezervasyonID.Clear();
            MusteriGetir();
            BosOdalarGetir();
            RezervasyonGridYukle();
        }

        private void numKisi_ValueChanged(object sender, EventArgs e)
        {
            if (numKisi.Value > numKisi.Maximum)
                numKisi.Value = numKisi.Maximum;
        }

        private void label3_Click(object sender, EventArgs e) { }

        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}