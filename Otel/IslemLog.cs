using System.Data;
using Microsoft.Data.SqlClient;

namespace Otel
{
    internal static class IslemLog
    {
        public static void Yaz(string islem, string detay, SqlConnection? mevcutCon = null, SqlTransaction? mevcutTx = null)
        {
            try
            {
                const string sql = @"
                    INSERT INTO IslemLoglari (Kullanici, Islem, Detay)
                    VALUES (@k, @i, @d)";

                if (mevcutCon != null)
                {
                    using var cmd = new SqlCommand(sql, mevcutCon, mevcutTx);
                    cmd.Parameters.Add("@k", SqlDbType.NVarChar, 50).Value = Db.AktifKullanici;
                    cmd.Parameters.Add("@i", SqlDbType.NVarChar, 50).Value = islem;
                    cmd.Parameters.Add("@d", SqlDbType.NVarChar, 400).Value = detay;
                    cmd.ExecuteNonQuery();
                    return;
                }

                using var con = Db.BaglantiAc();
                using var cmd2 = new SqlCommand(sql, con);
                cmd2.Parameters.Add("@k", SqlDbType.NVarChar, 50).Value = Db.AktifKullanici;
                cmd2.Parameters.Add("@i", SqlDbType.NVarChar, 50).Value = islem;
                cmd2.Parameters.Add("@d", SqlDbType.NVarChar, 400).Value = detay;
                cmd2.ExecuteNonQuery();
            }
            catch
            {
                
            }
        }
    }
}