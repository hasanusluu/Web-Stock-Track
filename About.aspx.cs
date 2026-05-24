using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WEB_Proje
{
    public partial class About : Page
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["StokTakipDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                YukleKategoriler();
                YukleUrunler(null, null, null);
            }
        }

        private void YukleKategoriler()
        {
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(
                "SELECT KategoriID, Ad FROM Kategoriler ORDER BY Ad", conn))
            {
                conn.Open();
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                ddlKategori.Items.Clear();
                ddlKategori.Items.Add(new System.Web.UI.WebControls.ListItem("-- Tüm Kategoriler --", ""));
                foreach (DataRow row in dt.Rows)
                    ddlKategori.Items.Add(new System.Web.UI.WebControls.ListItem(
                        row["Ad"].ToString(), row["KategoriID"].ToString()));
            }
        }

        private void YukleUrunler(string kategoriId, string urunAdi, string stokDurum)
        {
            string sql = @"
                SELECT u.UrunID,
                       u.Barkod,
                       u.Ad       AS UrunAdi,
                       k.Ad       AS Kategori,
                       u.Renk,
                       u.Beden,
                       u.Fiyat,
                       ISNULL(s.Miktar, 0) AS Miktar,
                       u.MinStokEsigi,
                       u.Aktif
                FROM   Urunler u
                INNER  JOIN Kategoriler k ON u.KategoriID = k.KategoriID
                LEFT   JOIN Stok s        ON s.UrunID     = u.UrunID
                WHERE  1 = 1";

            if (!string.IsNullOrEmpty(kategoriId))
                sql += " AND u.KategoriID = @KategoriID";

            if (!string.IsNullOrWhiteSpace(urunAdi))
                sql += " AND u.Ad LIKE @UrunAdi";

            if (stokDurum == "tukendi")
                sql += " AND ISNULL(s.Miktar, 0) = 0";
            else if (stokDurum == "kritik")
                sql += " AND ISNULL(s.Miktar, 0) > 0 AND ISNULL(s.Miktar, 0) <= u.MinStokEsigi * 2";
            else if (stokDurum == "yeterli")
                sql += " AND ISNULL(s.Miktar, 0) > u.MinStokEsigi * 2";

            sql += " ORDER BY u.UrunID";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (!string.IsNullOrEmpty(kategoriId))
                    cmd.Parameters.AddWithValue("@KategoriID", int.Parse(kategoriId));
                if (!string.IsNullOrWhiteSpace(urunAdi))
                    cmd.Parameters.AddWithValue("@UrunAdi", "%" + urunAdi + "%");

                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                gvUrunler.DataSource = dt;
                gvUrunler.DataBind();
                int pages = gvUrunler.PageCount;
                int cur   = gvUrunler.PageIndex + 1;
                lblSonucBilgi.Text = dt.Rows.Count + " ürün"
                    + (pages > 1 ? " | Sayfa " + cur + "/" + pages : "");
            }
        }

        protected void btnFiltrele_Click(object sender, EventArgs e)
        {
            ViewState["FK"] = ddlKategori.SelectedValue;
            ViewState["FA"] = txtUrunAdiFiltre.Text.Trim();
            ViewState["FS"] = ddlStokDurum.SelectedValue;
            gvUrunler.PageIndex = 0;
            YukleUrunler(
                ddlKategori.SelectedValue,
                txtUrunAdiFiltre.Text.Trim(),
                ddlStokDurum.SelectedValue);
        }

        protected void btnTemizle_Click(object sender, EventArgs e)
        {
            ViewState["FK"] = null;
            ViewState["FA"] = null;
            ViewState["FS"] = null;
            ddlKategori.SelectedIndex = 0;
            txtUrunAdiFiltre.Text = "";
            ddlStokDurum.SelectedIndex = 0;
            gvUrunler.PageIndex = 0;
            YukleUrunler(null, null, null);
        }

        protected void gvUrunler_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvUrunler.PageIndex = e.NewPageIndex;
            YukleUrunler(
                ViewState["FK"] as string,
                ViewState["FA"] as string,
                ViewState["FS"] as string);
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
