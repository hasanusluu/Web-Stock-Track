using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WEB_Proje
{
    public partial class _Default : Page
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["StokTakipDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                YukleMetrikler();
                SearchMode = "all";
                SearchVal  = "";
                BindGrid();
                YukleSatislarD();
            }
        }

        private void YukleMetrikler()
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();

                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Urunler WHERE Aktif = 1", conn))
                    lblToplamUrun.Text = cmd.ExecuteScalar().ToString();

                using (var cmd = new SqlCommand(
                    @"SELECT ISNULL(SUM(s.Miktar), 0)
                      FROM Stok s
                      INNER JOIN Urunler u ON s.UrunID = u.UrunID
                      WHERE u.Aktif = 1", conn))
                    lblToplamStok.Text = cmd.ExecuteScalar().ToString();

                using (var cmd = new SqlCommand(
                    @"SELECT COUNT(*)
                      FROM Stok s
                      INNER JOIN Urunler u ON s.UrunID = u.UrunID
                      WHERE u.Aktif = 1 AND s.Miktar <= u.MinStokEsigi", conn))
                    lblKritikStok.Text = cmd.ExecuteScalar().ToString();
            }
        }

        // ── ViewState (arama durumu) ─────────────────────────────────────────
        private string SearchMode
        {
            get { return ViewState["SM"] as string ?? "all"; }
            set { ViewState["SM"] = value; }
        }
        private string SearchVal
        {
            get { return ViewState["SV"] as string ?? ""; }
            set { ViewState["SV"] = value; }
        }

        // ── Sayfalama ────────────────────────────────────────────────────────
        protected void gvStokListesi_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            hfActiveTab.Value = "#tabStok";
            gvStokListesi.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        private void BindGrid()
        {
            const string BASE = @"
                SELECT u.UrunID, u.Barkod, u.Ad AS UrunAdi, k.Ad AS Kategori,
                       u.Renk, u.Beden, u.Fiyat,
                       ISNULL(s.Miktar, 0) AS Miktar, u.MinStokEsigi
                FROM   Urunler u
                INNER  JOIN Kategoriler k ON u.KategoriID = k.KategoriID
                LEFT   JOIN Stok s        ON s.UrunID     = u.UrunID
                WHERE  u.Aktif = 1";

            string sql;
            string status;
            SqlParameter[] prms = null;

            switch (SearchMode)
            {
                case "urunid":
                    int uid = int.Parse(SearchVal);
                    sql    = BASE + " AND u.UrunID = @ID";
                    prms   = new[] { new SqlParameter("@ID", uid) };
                    status = "Ürün No " + uid;
                    break;
                case "barkod":
                    sql    = BASE + " AND u.Barkod = @Barkod";
                    prms   = new[] { new SqlParameter("@Barkod", SearchVal) };
                    status = "Barkod '" + SearchVal + "'";
                    break;
                case "kategori":
                    sql    = BASE + " AND (u.Ad LIKE @Q OR k.Ad LIKE @Q) ORDER BY u.UrunID";
                    prms   = new[] { new SqlParameter("@Q", "%" + SearchVal + "%") };
                    status = "'" + SearchVal + "' araması";
                    break;
                default: // all
                    sql    = BASE + " ORDER BY u.UrunID";
                    status = "tüm ürünler";
                    break;
            }

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (prms != null) cmd.Parameters.AddRange(prms);
                conn.Open();
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                gvStokListesi.DataSource = dt;
                gvStokListesi.DataBind();
                int total = dt.Rows.Count;
                int pages = gvStokListesi.PageCount;
                int cur   = gvStokListesi.PageIndex + 1;
                lblAramaSonuc.Text = total + " kayıt — " + status
                    + (pages > 1 ? " | Sayfa " + cur + "/" + pages : "");
            }
        }

        protected void btnUrunSorgula_Click(object sender, EventArgs e)
        {
            string aramaMetni = txtUrunNo.Text.Trim();
            if (string.IsNullOrEmpty(aramaMetni)) return;

            int urunId;
            if (int.TryParse(aramaMetni, out urunId))
            {
                SearchMode = "urunid";
                SearchVal  = urunId.ToString();
            }
            else
            {
                SearchMode = "barkod";
                SearchVal  = aramaMetni;
            }
            gvStokListesi.PageIndex = 0;
            BindGrid();
        }

        protected void btnKategoriAra_Click(object sender, EventArgs e)
        {
            string aramaMetni = txtKategoriArama.Text.Trim();
            if (string.IsNullOrEmpty(aramaMetni)) return;
            SearchMode = "kategori";
            SearchVal  = aramaMetni;
            gvStokListesi.PageIndex = 0;
            BindGrid();
        }

        // ── Satışlar Tab ─────────────────────────────────────────────────────
        protected void gvSatislarD_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            hfActiveTab.Value    = "#tabSatislarD";
            gvSatislarD.PageIndex = e.NewPageIndex;
            YukleSatislarD();
        }

        private void YukleSatislarD()
        {
            const string SQL = @"
                SELECT sa.SatisID,
                       CONVERT(VARCHAR, sa.Tarih, 104) AS Tarih,
                       u.Ad  AS UrunAdi,
                       k.Ad  AS Kategori,
                       sa.Miktar,
                       sa.BirimFiyat,
                       sa.Miktar * sa.BirimFiyat AS Tutar
                FROM   Satislar sa
                INNER  JOIN Urunler     u ON sa.UrunID     = u.UrunID
                INNER  JOIN Kategoriler k ON u.KategoriID  = k.KategoriID
                ORDER  BY sa.Tarih DESC, sa.SatisID DESC";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd  = new SqlCommand(SQL, conn))
            {
                conn.Open();
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                gvSatislarD.DataSource = dt;
                gvSatislarD.DataBind();
                int total = dt.Rows.Count;
                int pages = gvSatislarD.PageCount;
                int cur   = gvSatislarD.PageIndex + 1;
                lblSatisSonucD.Text = total + " kayıt"
                    + (pages > 1 ? " | Sayfa " + cur + "/" + pages : "");
            }
        }

        protected string GetStokDurumu(int miktar, int minEsik)
        {
            if (miktar == 0)
                return "<span class=\"badge bg-danger\">Tükendi</span>";
            if (miktar <= minEsik)
                return "<span class=\"badge bg-warning text-dark\">Kritik</span>";
            if (miktar <= minEsik * 2)
                return "<span class=\"badge bg-warning text-dark\">Az</span>";
            return "<span class=\"badge bg-success\">Yeterli</span>";
        }
    }
}
