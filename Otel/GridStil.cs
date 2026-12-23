using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otel
{
    internal static class GridStil
    {
        public static void Uygula(DataGridView dgv, string? paraKolonu = null, string? durumKolonu = null)
        {
            dgv.AutoGenerateColumns = true;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.BackgroundColor = Color.White;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgv.RowTemplate.Height = 32;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col.Name.EndsWith("ID", StringComparison.OrdinalIgnoreCase))
                {
                    col.Visible = false;
                    continue;
                }

                string header = col.HeaderText.Trim();

                
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                if (header.Contains("No", StringComparison.OrdinalIgnoreCase) ||
                    header.Equals("Rezervasyon", StringComparison.OrdinalIgnoreCase) ||
                    header.Equals("Kişi", StringComparison.OrdinalIgnoreCase) ||
                    header.Equals("Gün", StringComparison.OrdinalIgnoreCase))
                {
                    col.FillWeight = 55;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                if (col.ValueType == typeof(DateTime) || col.Name.Contains("Tarih", StringComparison.OrdinalIgnoreCase))
                {
                    col.DefaultCellStyle.Format = "dd.MM.yyyy";
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                if (!string.IsNullOrWhiteSpace(paraKolonu) &&
                    col.Name.Equals(paraKolonu, StringComparison.OrdinalIgnoreCase))
                {
                    col.DefaultCellStyle.Format = "N2";
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.DefaultCellStyle.Padding = new Padding(0, 0, 14, 0);
                }

                if (!string.IsNullOrWhiteSpace(durumKolonu) &&
                    col.Name.Equals(durumKolonu, StringComparison.OrdinalIgnoreCase))
                {
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }

            if (!string.IsNullOrWhiteSpace(durumKolonu))
            {
                dgv.CellFormatting -= DurumRenklendir;
                dgv.Tag = durumKolonu;
                dgv.CellFormatting += DurumRenklendir;
            }
        }

        private static void DurumRenklendir(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView dgv || e.RowIndex < 0) return;
            string? durumKolonu = dgv.Tag as string;
            if (string.IsNullOrEmpty(durumKolonu)) return;

            if (dgv.Columns[e.ColumnIndex].Name != durumKolonu || e.Value == null) return;

            string durum = e.Value.ToString()?.Trim() ?? string.Empty;
            switch (durum)
            {
                case "Boş":
                case "Müsait":
                case "Ödendi":
                    e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                    e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                    e.CellStyle.SelectionBackColor = Color.FromArgb(187, 247, 208);
                    e.CellStyle.SelectionForeColor = Color.FromArgb(20, 83, 45);
                    break;
                case "Dolu":
                case "Ödenmedi":
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    e.CellStyle.SelectionBackColor = Color.FromArgb(254, 202, 202);
                    e.CellStyle.SelectionForeColor = Color.FromArgb(127, 29, 29);
                    break;
                case "Temizlikte":
                case "Kısmi":
                    e.CellStyle.BackColor = Color.FromArgb(254, 249, 195);
                    e.CellStyle.ForeColor = Color.FromArgb(133, 77, 14);
                    e.CellStyle.SelectionBackColor = Color.FromArgb(254, 240, 138);
                    e.CellStyle.SelectionForeColor = Color.FromArgb(113, 63, 18);
                    break;
            }
        }
    }
}