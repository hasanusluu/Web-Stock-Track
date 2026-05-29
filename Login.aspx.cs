using System;
using System.Configuration;
using System.Data.SqlClient;

namespace WEB_Proje
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["KullaniciID"] != null)
                {
                    Response.Redirect("Default.aspx", false);
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Kullanıcı adı veya şifre boş olamaz.";
                lblError.Visible = true;
                return;
            }

            string passwordHash = SecurityHelper.HashPassword(password);
            string connStr = ConfigurationManager.ConnectionStrings["StokTakipDb"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT KullaniciID, KullaniciAdi, AdSoyad, Rol FROM Kullanicilar WHERE KullaniciAdi = @kullaniciAdi AND SifreHash = @sifreHash";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kullaniciAdi", username);
                    cmd.Parameters.AddWithValue("@sifreHash", passwordHash);
                    
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Session["KullaniciID"] = reader["KullaniciID"].ToString();
                            Session["KullaniciAdi"] = reader["KullaniciAdi"].ToString();
                            Session["AdSoyad"] = reader["AdSoyad"].ToString();
                            Session["Rol"] = reader["Rol"].ToString();
                            
                            Response.Redirect("Default.aspx", false);
                        }
                        else
                        {
                            lblError.Text = "Kullanıcı adı veya şifre hatalı.";
                            lblError.Visible = true;
                        }
                    }
                }
            }
        }
    }
}
