using System;
using System.Web.UI;

namespace WEB_Proje
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["KullaniciID"] == null)
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            if (!IsPostBack)
            {
                string rol = Session["Rol"]?.ToString() ?? "";
                string adSoyad = Session["AdSoyad"]?.ToString() ?? "";

                lblUserInfo.Text = $"👤 {adSoyad} ({rol})";

                // Menü yetki kontrolleri
                if (rol == "Izleyici")
                {
                    navStockOps.Visible = false; // Stok İşlemleri
                    navReports.Visible = false;  // Raporlar
                }
                else if (rol == "Satisci")
                {
                    // Stok işlemleri sekmesini görebilir (içinde satış yapacak)
                    // Raporları da görebilir
                }
                else if (rol == "Stokcu")
                {
                    // Stokçu raporları göremesin
                    navReports.Visible = false;
                }
            }
        }
    }
}