using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Otel
{
    public partial class FrmRaporlar : Form
    {
        private readonly ComboBox _cmbRapor = new();
        private readonly Button _btnYenile = new();
        private readonly DataGridView _dgv = new();

        public FrmRaporlar()
        {
            

            Text = "Özel Raporlar (VTYS)";
            Size = new Size(1020, 620);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(241, 245, 249);

            _cmbRapor.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbRapor.Font = new Font("Segoe UI", 10.5F);
            _cmbRapor.Location = new Point(20, 18);
            _cmbRapor.Size = new Size(520, 32);
            _cmbRapor.Items.AddRange(new object[]
            {
                "1 - En Yüksek Fiyatlı Odalar",
                "2 - En Çok Harcama Yapan Müşteriler",
                "3 - En Çok Gelir Getiren Odalar",
                "4 - Açık Bakiyeli Rezervasyonlar",
                "5 - Oda Durumu Doluluk ve Ortalama Fiyat",
                "6 - Son İşlem ve Trigger Logları",
                "7 - Nakit ve Kart Ödemeler Özeti",
                "8 - Tahsilat ve Tahmini Kâr Raporu"
            });
            _cmbRapor.SelectedIndexChanged += (_, _) => RaporYukle();

            _btnYenile.Text = "Yenile";
            _btnYenile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnYenile.Location = new Point(556, 18);
            _btnYenile.Size = new Size(110, 32);
            _btnYenile.Click += (_, _) => RaporYukle();

            _dgv.Location = new Point(20, 66);
            _dgv.Size = new Size(964, 496);
            _dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            Controls.AddRange(new Control[] { _cmbRapor, _btnYenile, _dgv });
            Load += (_, _) => { _cmbRapor.SelectedIndex = 0; RaporYukle(); };
        }

        private void RaporYukle()
        {
            string sql = _cmbRapor.SelectedIndex switch
            {
                0 => @"SELECT TOP 5 OdaNo, OdaTipi, Fiyat, Durum
                       FROM dbo.Odalar ORDER BY Fiyat DESC, OdaNo ASC",

                1 => @"SELECT TOP 5 m.MusteriID, m.AdSoyad, m.TC,
                              COUNT(DISTINCT r.RezervasyonID) AS RezervasyonSayisi,
                              ISNULL(SUM(op.Tutar), 0) AS ToplamOdeme
                       FROM dbo.Musteriler m
                       LEFT JOIN dbo.Rezervasyonlar r ON r.MusteriID = m.MusteriID
                       LEFT JOIN dbo.Odemeler op ON op.RezervasyonID = r.RezervasyonID
                       GROUP BY m.MusteriID, m.AdSoyad, m.TC
                       ORDER BY ToplamOdeme DESC, RezervasyonSayisi DESC",

                2 => @"SELECT o.OdaNo, o.OdaTipi,
                              COUNT(r.RezervasyonID) AS RezAdedi,
                              ISNULL(SUM(r.GunSayisi), 0) AS ToplamGece,
                              ISNULL(SUM(op.Tutar), 0) AS Tahsilat
                       FROM dbo.Odalar o
                       INNER JOIN dbo.Rezervasyonlar r ON r.OdaID = o.OdaID
                       LEFT JOIN dbo.Odemeler op ON op.RezervasyonID = r.RezervasyonID
                       GROUP BY o.OdaNo, o.OdaTipi
                       HAVING ISNULL(SUM(op.Tutar), 0) > 0
                       ORDER BY Tahsilat DESC",

                3 => @"WITH OdemeOzeti AS (
                           SELECT RezervasyonID, ISNULL(SUM(Tutar), 0) AS OdenenTutar
                           FROM dbo.Odemeler GROUP BY RezervasyonID
                       )
                       SELECT r.RezervasyonID AS [Rez No], m.AdSoyad AS [Misafir], o.OdaNo AS [Oda No],
                              r.ToplamUcret AS [Toplam], ISNULL(oz.OdenenTutar, 0) AS [Ödenen],
                              (r.ToplamUcret - ISNULL(oz.OdenenTutar, 0)) AS [Kalan],
                              ISNULL(r.Durum, 'Beklemede') AS [Durum]
                       FROM dbo.Rezervasyonlar r
                       INNER JOIN dbo.Musteriler m ON m.MusteriID = r.MusteriID
                       INNER JOIN dbo.Odalar o ON o.OdaID = r.OdaID
                       LEFT JOIN OdemeOzeti oz ON oz.RezervasyonID = r.RezervasyonID
                       WHERE (r.ToplamUcret - ISNULL(oz.OdenenTutar, 0)) > 0
                       ORDER BY [Kalan] DESC",

                4 => @"SELECT Durum, COUNT(*) AS OdaSayisi,
                              CAST(COUNT(*) * 100.0 / NULLIF(SUM(COUNT(*)) OVER (), 0) AS DECIMAL(5,2)) AS OranYuzde,
                              CAST(AVG(Fiyat) AS DECIMAL(10,2)) AS OrtalamaFiyat
                       FROM dbo.Odalar GROUP BY Durum ORDER BY OdaSayisi DESC",

                5 => @"SELECT TOP 20 LogID, Tarih, Kullanici, Islem, Detay
                       FROM dbo.IslemLoglari ORDER BY Tarih DESC",

                6 => @"SELECT
                           ISNULL(OdemeTuru, 'Belirtilmemiş') AS [Ödeme Türü],
                           COUNT(*) AS [İşlem Adedi],
                           CAST(ISNULL(SUM(Tutar), 0) AS DECIMAL(18,2)) AS [Toplam Tutar]
                       FROM dbo.Odemeler
                       GROUP BY ISNULL(OdemeTuru, 'Belirtilmemiş')
                       ORDER BY [Toplam Tutar] DESC",

                _ => @"SELECT
                           CAST(ISNULL(SUM(CASE WHEN OdemeTuru = 'Nakit' THEN Tutar ELSE 0 END), 0) AS DECIMAL(18,2)) AS [Nakit Ödemeler],
                           CAST(ISNULL(SUM(CASE WHEN OdemeTuru = 'Kart'  THEN Tutar ELSE 0 END), 0) AS DECIMAL(18,2)) AS [Kart Ödemeler],
                           CAST(ISNULL(SUM(Tutar), 0) AS DECIMAL(18,2)) AS [Toplam Tahsilat],
                           CAST(ISNULL(SUM(Tutar), 0) * 0.70 AS DECIMAL(18,2)) AS [Tahmini Kâr (%70)]
                       FROM dbo.Odemeler"
            };

            DataTable dt = Db.TabloGetir(sql);
            _dgv.DataSource = dt;

            string? durumKol = dt.Columns.Contains("Durum") ? "Durum" : null;
            string? paraKol = dt.Columns.Contains("ToplamOdeme") ? "ToplamOdeme"
                           : dt.Columns.Contains("Tahsilat") ? "Tahsilat"
                           : dt.Columns.Contains("Kalan") ? "Kalan"
                           : dt.Columns.Contains("Fiyat") ? "Fiyat"
                           : dt.Columns.Contains("Toplam Tutar") ? "Toplam Tutar"
                           : dt.Columns.Contains("Toplam Tahsilat") ? "Toplam Tahsilat"
                           : null;

            GridStil.Uygula(_dgv, durumKol, paraKol);
        }
    }
}