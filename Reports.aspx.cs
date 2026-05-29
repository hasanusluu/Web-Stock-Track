using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using Newtonsoft.Json;

namespace WEB_Proje
{
    public partial class Reports : Page
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["StokTakipDb"].ConnectionString;

        protected string KategoriStokJson { get; private set; } = "{\"labels\":[],\"data\":[]}";
        protected string StokDurumJson    { get; private set; } = "{\"labels\":[\"Tükendi\",\"Kritik\",\"Az\",\"Yeterli\"],\"data\":[0,0,0,0]}";
        protected string TopSatisJson     { get; private set; } = "{\"labels\":[],\"data\":[]}";
        protected string AylikSatisJson   { get; private set; } = "{\"labels\":[],\"data\":[]}";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["KullaniciID"] == null)
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            string rol = Session["Rol"]?.ToString() ?? "";

            if (rol == "Stokcu" || rol == "Izleyici")
            {
                Response.Redirect("Default.aspx", false);
                return;
            }

            if (!IsPostBack)
            {
                KategoriStokJson = BuildKategoriStok();
                StokDurumJson    = BuildStokDurum();
                TopSatisJson     = BuildTopSatis();
                AylikSatisJson   = BuildAylikSatis();
            }
        }

        // -- CHART DATA --

        private string BuildKategoriStok()
        {
            var labels = new List<string>();
            var data   = new List<int>();
            const string sql = @"
                SELECT k.Ad, ISNULL(SUM(s.Miktar), 0) AS ToplamStok
                FROM   Kategoriler k
                LEFT   JOIN Urunler u ON u.KategoriID = k.KategoriID AND u.Aktif = 1
                LEFT   JOIN Stok    s ON s.UrunID     = u.UrunID
                GROUP  BY k.KategoriID, k.Ad
                ORDER  BY ToplamStok DESC";
            using (var conn = new SqlConnection(_connStr))
            using (var cmd  = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        labels.Add(r["Ad"].ToString());
                        data.Add(Convert.ToInt32(r["ToplamStok"]));
                    }
            }
            return JsonConvert.SerializeObject(new { labels, data });
        }

        private string BuildStokDurum()
        {
            const string sql = @"
                SELECT
                    SUM(CASE WHEN ISNULL(s.Miktar,0) = 0 THEN 1 ELSE 0 END),
                    SUM(CASE WHEN ISNULL(s.Miktar,0) > 0 AND ISNULL(s.Miktar,0) <= u.MinStokEsigi THEN 1 ELSE 0 END),
                    SUM(CASE WHEN ISNULL(s.Miktar,0) > u.MinStokEsigi AND ISNULL(s.Miktar,0) <= u.MinStokEsigi*2 THEN 1 ELSE 0 END),
                    SUM(CASE WHEN ISNULL(s.Miktar,0) > u.MinStokEsigi*2 THEN 1 ELSE 0 END)
                FROM Urunler u
                LEFT JOIN Stok s ON s.UrunID = u.UrunID
                WHERE u.Aktif = 1";
            using (var conn = new SqlConnection(_connStr))
            using (var cmd  = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    r.Read();
                    return JsonConvert.SerializeObject(new
                    {
                        labels = new[] { "Tükendi", "Kritik", "Az", "Yeterli" },
                        data   = new[] { Convert.ToInt32(r[0]), Convert.ToInt32(r[1]), Convert.ToInt32(r[2]), Convert.ToInt32(r[3]) }
                    });
                }
            }
        }

        private string BuildTopSatis()
        {
            var labels = new List<string>();
            var data   = new List<int>();
            const string sql = @"
                SELECT TOP 10 u.Ad, CAST(SUM(sa.Miktar) AS INT) AS ToplamSatis
                FROM   Satislar sa
                INNER  JOIN Urunler u ON sa.UrunID = u.UrunID
                GROUP  BY sa.UrunID, u.Ad
                ORDER  BY SUM(sa.Miktar) DESC";
            using (var conn = new SqlConnection(_connStr))
            using (var cmd  = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        labels.Add(r.GetString(0));
                        data.Add(r.GetInt32(1));
                    }
            }
            return JsonConvert.SerializeObject(new { labels, data });
        }

        private string BuildAylikSatis()
        {
            var labels = new List<string>();
            var data   = new List<decimal>();
            const string sql = @"
                SELECT FORMAT(Tarih, 'yyyy-MM') AS Ay,
                       ISNULL(SUM(Miktar * BirimFiyat), 0) AS Ciro
                FROM   Satislar
                WHERE  Tarih >= DATEADD(MONTH, -5, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                GROUP  BY FORMAT(Tarih, 'yyyy-MM')
                ORDER  BY Ay";
            using (var conn = new SqlConnection(_connStr))
            using (var cmd  = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        labels.Add(r.GetString(0));
                        data.Add(Convert.ToDecimal(r[1]));
                    }
            }
            return JsonConvert.SerializeObject(new { labels, data });
        }
    }
}