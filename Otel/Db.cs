using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Otel
{
    internal static class Db
    {
        public const string ConnectionString =
            @"Data Source=DESKTOP-MAB86I4\SQLEXPRESS;Initial Catalog=OtelDB;Integrated Security=True;Encrypt=False;Command Timeout=15;";

        public static string AktifKullanici { get; set; } = "admin";

        public static SqlConnection BaglantiAc()
        {
            var con = new SqlConnection(ConnectionString);
            con.Open();
            return con;
        }

        public static DataTable TabloGetir(string sql, params SqlParameter[] parametreler)
        {
            var dt = new DataTable();

            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(sql, con);
                if (parametreler.Length > 0)
                    cmd.Parameters.AddRange(parametreler);

                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Hatası ({ex.Number}): {ex.Message}", "Veritabanı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        public static DataTable SpTabloGetir(string spAdi, params SqlParameter[] parametreler)
        {
            var dt = new DataTable();

            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(spAdi, con) { CommandType = CommandType.StoredProcedure };
                if (parametreler.Length > 0)
                    cmd.Parameters.AddRange(parametreler);

                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Hatası ({ex.Number}): {ex.Message}", "Veritabanı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        public static void SpCalistir(string spAdi, params SqlParameter[] parametreler)
        {
            using var con = BaglantiAc();
            using var cmd = new SqlCommand(spAdi, con) { CommandType = CommandType.StoredProcedure };
            if (parametreler.Length > 0)
                cmd.Parameters.AddRange(parametreler);
            cmd.ExecuteNonQuery();
        }
    }
}