using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WEB_Proje
{
    public partial class Contact : Page
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["StokTakipDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Varsayılan: tüm kayıtlar (tarih filtresi yok)
                txtBaslangic.Text = "";
                txtBitis.Text     = "";
                YukleHareketler(null, null, "");
                YukleAlarmlar();
            }
        }

        private void YukleHareketler(DateTime? baslangic, DateTime? bitis, string tip)
        {
            string sql = @"
                SELECT h.HareketID, u.Ad AS UrunAdi, h.HareketTipi,
                       h.Miktar, h.Tarih, h.Aciklama
                FROM   StokHareketleri h
                INNER  JOIN Urunler u ON h.UrunID = u.UrunID
                WHERE  1 = 1";

            if (baslangic.HasValue)
                sql += " AND h.Tarih >= @Baslangic";
            if (bitis.HasValue)
                sql += " AND h.Tarih < @Bitis";
            if (!string.IsNullOrEmpty(tip))
                sql += " AND h.HareketTipi = @Tip";

            sql += " ORDER BY h.Tarih DESC";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (baslangic.HasValue)
                    cmd.Parameters.AddWithValue("@Baslangic", baslangic.Value);
                if (bitis.HasValue)
                    cmd.Parameters.AddWithValue("@Bitis", bitis.Value.AddDays(1));
                if (!string.IsNullOrEmpty(tip))
                    cmd.Parameters.AddWithValue("@Tip", tip);

                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                gvHareketler.DataSource = dt;
                gvHareketler.DataBind();
                lblHareketSonuc.Text = dt.Rows.Count + " hareket listelendi";
            }
        }

        private void YukleAlarmlar()
        {
            string sql = @"
                SELECT a.AlarmID, u.Ad AS UrunAdi,
                       ISNULL(s.Miktar, 0) AS Miktar,
                       u.MinStokEsigi,
                       a.TetiklendigiTarih,
                       a.EpostaGonderildi
                FROM   StokAlarmlari a
                INNER  JOIN Urunler u ON a.UrunID = u.UrunID
                LEFT   JOIN Stok s   ON s.UrunID  = u.UrunID
                WHERE  a.Cozuldu = 0
                ORDER  BY a.TetiklendigiTarih DESC";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                gvAlarmlar.DataSource = dt;
                gvAlarmlar.DataBind();
            }
        }

        protected void btnHareketFiltrele_Click(object sender, EventArgs e)
        {
            DateTime? baslangic = null, bitis = null;
            DateTime d;
            if (DateTime.TryParse(txtBaslangic.Text, out d)) baslangic = d;
            if (DateTime.TryParse(txtBitis.Text,     out d)) bitis     = d;

            YukleHareketler(baslangic, bitis, ddlHareketTipi.SelectedValue);
        }
    }
}