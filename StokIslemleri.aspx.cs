using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using ExcelDataReader;

namespace WEB_Proje
{
    public partial class StokIslemleri : Page
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["StokTakipDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["KullaniciID"] == null)
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            string rol = Session["Rol"]?.ToString() ?? "";

            if (rol == "Izleyici")
            {
                Response.Redirect("Default.aspx", false);
                return;
            }

            if (!IsPostBack)
            {
                YukleKategoriler(ddlKategoriEkle);
                YukleKategoriler(ddlKategoriG);
                YukleUrunDropdown(ddlGirisUrun);
                YukleUrunDropdown(ddlCikisUrun);
                YukleUrunListesi();
                YukleSatislar();

                // Rol bazlı sekmeleri gizleme
                if (rol == "Stokcu")
                {
                    liTabCikis.Visible = false;
                    liTabSatislar.Visible = false;
                    hfActiveTab.Value = "#tabEkle";
                }
                else if (rol == "Satisci")
                {
                    liTabEkle.Visible = false;
                    liTabGuncelle.Visible = false;
                    liTabGiris.Visible = false;
                    liTabExcel.Visible = false;
                    hfActiveTab.Value = "#tabCikis";
                }
            }
        }

        private void YukleKategoriler(DropDownList ddl)
        {
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(
                "SELECT KategoriID, Ad FROM Kategoriler ORDER BY Ad", conn))
            {
                conn.Open();
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                ddl.Items.Clear();
                ddl.Items.Add(new ListItem("-- Kategori Seç --", "0"));
                foreach (DataRow row in dt.Rows)
                    ddl.Items.Add(new ListItem(row["Ad"].ToString(), row["KategoriID"].ToString()));
            }
        }

        private void YukleUrunDropdown(DropDownList ddl)
        {
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(@"
                SELECT u.UrunID,
                       u.Ad + ' (' + ISNULL(u.Beden,'') + ISNULL(' '+u.Renk,'') + ') — Stok: '
                           + CAST(ISNULL(s.Miktar,0) AS NVARCHAR) AS Gosterim
                FROM   Urunler u
                LEFT   JOIN Stok s ON s.UrunID = u.UrunID
                WHERE  u.Aktif = 1
                ORDER  BY u.Ad", conn))
            {
                conn.Open();
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                ddl.Items.Clear();
                ddl.Items.Add(new ListItem("-- Ürün Seç --", "0"));
                foreach (DataRow row in dt.Rows)
                    ddl.Items.Add(new ListItem(row["Gosterim"].ToString(), row["UrunID"].ToString()));
            }
        }

        private int GetMevcutStok(int urunId)
        {
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(
                "SELECT ISNULL(Miktar,0) FROM Stok WHERE UrunID=@ID", conn))
            {
                cmd.Parameters.AddWithValue("@ID", urunId);
                conn.Open();
                var r = cmd.ExecuteScalar();
                return r == null ? 0 : Convert.ToInt32(r);
            }
        }

        // ─── YENİ ÜRÜN EKLE ───────────────────────────────────────────────────────

        protected void btnEkle_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "#tabEkle";

            string ad = txtAd.Text.Trim();
            if (string.IsNullOrEmpty(ad) || ddlKategoriEkle.SelectedValue == "0")
            {
                lblEkleSonuc.Text = "<div class=\"alert alert-danger\">Ürün adı ve kategori zorunludur.</div>";
                return;
            }

            decimal fiyat = 0;
            int minStok = 5, baslangicStok = 0;
            decimal.TryParse(txtFiyatEkle.Text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out fiyat);
            int.TryParse(txtMinStokEkle.Text, out minStok);
            int.TryParse(txtBaslangicStok.Text, out baslangicStok);

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1) Ürün ekle
                        string sqlUrun = @"
                            INSERT INTO Urunler
                                (KategoriID, Ad, Barkod, Renk, Beden, Fiyat, MinStokEsigi, GorselURL, Aktif)
                            VALUES
                                (@KategoriID, @Ad, @Barkod, @Renk, @Beden, @Fiyat, @MinStok, @GorselURL, @Aktif);
                            SELECT SCOPE_IDENTITY();";

                        int newID;
                        using (var cmd = new SqlCommand(sqlUrun, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@KategoriID", int.Parse(ddlKategoriEkle.SelectedValue));
                            cmd.Parameters.AddWithValue("@Ad", ad);
                            cmd.Parameters.AddWithValue("@Barkod",
                                string.IsNullOrEmpty(txtBarkodEkle.Text.Trim()) ? (object)DBNull.Value : txtBarkodEkle.Text.Trim());
                            cmd.Parameters.AddWithValue("@Renk",
                                string.IsNullOrEmpty(txtRenkEkle.Text.Trim()) ? (object)DBNull.Value : txtRenkEkle.Text.Trim());
                            cmd.Parameters.AddWithValue("@Beden",
                                string.IsNullOrEmpty(txtBedenEkle.Text.Trim()) ? (object)DBNull.Value : txtBedenEkle.Text.Trim());
                            cmd.Parameters.AddWithValue("@Fiyat", fiyat);
                            cmd.Parameters.AddWithValue("@MinStok", minStok);
                            cmd.Parameters.AddWithValue("@GorselURL",
                                string.IsNullOrEmpty(txtGorselURL.Text.Trim()) ? (object)DBNull.Value : txtGorselURL.Text.Trim());
                            cmd.Parameters.AddWithValue("@Aktif", chkAktifEkle.Checked);
                            newID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2) Stok kaydı ekle
                        using (var cmd = new SqlCommand(
                            "INSERT INTO Stok (UrunID, Miktar, SonGuncelleme) VALUES (@UrunID, @Miktar, @Tarih)",
                            conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@UrunID", newID);
                            cmd.Parameters.AddWithValue("@Miktar", baslangicStok);
                            cmd.Parameters.AddWithValue("@Tarih", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }

                        // 3) Başlangıç stok hareketi (sadece > 0 ise)
                        if (baslangicStok > 0)
                        {
                            using (var cmd = new SqlCommand(@"
                                INSERT INTO StokHareketleri (UrunID, HareketTipi, Miktar, Tarih, Aciklama)
                                VALUES (@UrunID, 'Giris', @Miktar, @Tarih, N'İlk stok girişi')",
                                conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@UrunID", newID);
                                cmd.Parameters.AddWithValue("@Miktar", baslangicStok);
                                cmd.Parameters.AddWithValue("@Tarih", DateTime.Now);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();

                        // Formu temizle
                        txtAd.Text = txtBarkodEkle.Text = txtRenkEkle.Text = "";
                        txtBedenEkle.Text = txtFiyatEkle.Text = txtGorselURL.Text = "";
                        txtMinStokEkle.Text = "5";
                        txtBaslangicStok.Text = "0";
                        ddlKategoriEkle.SelectedIndex = 0;
                        chkAktifEkle.Checked = true;

                        lblEkleSonuc.Text = string.Format(
                            "<div class=\"alert alert-success\">&#10003; '{0}' başarıyla eklendi. (Ürün No: {1})</div>",
                            ad, newID);
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        lblEkleSonuc.Text = string.Format(
                            "<div class=\"alert alert-danger\">Hata: {0}</div>", ex.Message);
                    }
                }
            }
        }

        // ─── ÜRÜN GETİR ───────────────────────────────────────────────────────────

        protected void btnGetir_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "#tabGuncelle";
            lblGetirHata.Text = "";
            pnlGuncelleForm.Visible = false;

            string aranan = txtGuncelleArama.Text.Trim();
            if (string.IsNullOrEmpty(aranan)) return;

            int urunId;
            int.TryParse(aranan, out urunId);

            string sql = @"
                SELECT u.UrunID, u.Ad, u.KategoriID, u.Barkod, u.Renk, u.Beden,
                       u.Fiyat, u.MinStokEsigi, u.GorselURL, u.Aktif,
                       ISNULL(s.Miktar, 0) AS Miktar
                FROM   Urunler u
                LEFT   JOIN Stok s ON s.UrunID = u.UrunID
                WHERE  (@UrunID > 0 AND u.UrunID = @UrunID)
                    OR (@UrunID = 0 AND u.Barkod = @Barkod)";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UrunID", urunId);
                cmd.Parameters.AddWithValue("@Barkod", aranan);
                conn.Open();
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    lblGetirHata.Text = string.Format("'{0}' ile eşleşen ürün bulunamadı.", aranan);
                    return;
                }

                var row = dt.Rows[0];
                hfUrunID.Value = row["UrunID"].ToString();
                txtAdG.Text = row["Ad"].ToString();
                txtBarkodG.Text = row["Barkod"] == DBNull.Value ? "" : row["Barkod"].ToString();
                txtRenkG.Text = row["Renk"] == DBNull.Value ? "" : row["Renk"].ToString();
                txtBedenG.Text = row["Beden"] == DBNull.Value ? "" : row["Beden"].ToString();
                txtFiyatG.Text = row["Fiyat"].ToString();
                txtMinStokG.Text = row["MinStokEsigi"].ToString();
                txtStokMiktar.Text = row["Miktar"].ToString();
                txtGorselURLG.Text = row["GorselURL"] == DBNull.Value ? "" : row["GorselURL"].ToString();
                chkAktifG.Checked = Convert.ToBoolean(row["Aktif"]);

                YukleKategoriler(ddlKategoriG);
                ddlKategoriG.SelectedValue = row["KategoriID"].ToString();

                pnlGuncelleForm.Visible = true;
                lblGuncelleSonuc.Text = "";
            }
        }

        // ─── ÜRÜN / STOK GÜNCELLE ─────────────────────────────────────────────────

        protected void btnGuncelle_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "#tabGuncelle";
            pnlGuncelleForm.Visible = true;

            int urunId;
            if (!int.TryParse(hfUrunID.Value, out urunId)) return;

            string ad = txtAdG.Text.Trim();
            if (string.IsNullOrEmpty(ad))
            {
                lblGuncelleSonuc.Text = "<div class=\"alert alert-danger\">Ürün adı boş olamaz.</div>";
                return;
            }

            decimal fiyat = 0;
            int minStok = 5, yeniMiktar = 0;
            decimal.TryParse(txtFiyatG.Text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out fiyat);
            int.TryParse(txtMinStokG.Text, out minStok);
            int.TryParse(txtStokMiktar.Text, out yeniMiktar);

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1) Ürün tablosunu güncelle
                        using (var cmd = new SqlCommand(@"
                            UPDATE Urunler
                            SET Ad = @Ad, KategoriID = @KategoriID, Barkod = @Barkod,
                                Renk = @Renk, Beden = @Beden, Fiyat = @Fiyat,
                                MinStokEsigi = @MinStok, GorselURL = @GorselURL, Aktif = @Aktif
                            WHERE UrunID = @UrunID", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@Ad", ad);
                            cmd.Parameters.AddWithValue("@KategoriID", int.Parse(ddlKategoriG.SelectedValue));
                            cmd.Parameters.AddWithValue("@Barkod",
                                string.IsNullOrEmpty(txtBarkodG.Text.Trim()) ? (object)DBNull.Value : txtBarkodG.Text.Trim());
                            cmd.Parameters.AddWithValue("@Renk",
                                string.IsNullOrEmpty(txtRenkG.Text.Trim()) ? (object)DBNull.Value : txtRenkG.Text.Trim());
                            cmd.Parameters.AddWithValue("@Beden",
                                string.IsNullOrEmpty(txtBedenG.Text.Trim()) ? (object)DBNull.Value : txtBedenG.Text.Trim());
                            cmd.Parameters.AddWithValue("@Fiyat", fiyat);
                            cmd.Parameters.AddWithValue("@MinStok", minStok);
                            cmd.Parameters.AddWithValue("@GorselURL",
                                string.IsNullOrEmpty(txtGorselURLG.Text.Trim()) ? (object)DBNull.Value : txtGorselURLG.Text.Trim());
                            cmd.Parameters.AddWithValue("@Aktif", chkAktifG.Checked);
                            cmd.Parameters.AddWithValue("@UrunID", urunId);
                            cmd.ExecuteNonQuery();
                        }

                        // 2) Mevcut stok miktarını oku
                        int eskiMiktar = 0;
                        using (var cmd = new SqlCommand(
                            "SELECT ISNULL(Miktar, 0) FROM Stok WHERE UrunID = @UrunID", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@UrunID", urunId);
                            var res = cmd.ExecuteScalar();
                            if (res != null && res != DBNull.Value)
                                eskiMiktar = Convert.ToInt32(res);
                        }

                        // 3) Stok değiştiyse güncelle + hareket kaydet
                        if (yeniMiktar != eskiMiktar)
                        {
                            int stokVar = 0;
                            using (var cmd = new SqlCommand(
                                "SELECT COUNT(*) FROM Stok WHERE UrunID = @UrunID", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@UrunID", urunId);
                                stokVar = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            if (stokVar > 0)
                            {
                                using (var cmd = new SqlCommand(
                                    "UPDATE Stok SET Miktar = @Miktar, SonGuncelleme = @Tarih WHERE UrunID = @UrunID",
                                    conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@Miktar", yeniMiktar);
                                    cmd.Parameters.AddWithValue("@Tarih", DateTime.Now);
                                    cmd.Parameters.AddWithValue("@UrunID", urunId);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                using (var cmd = new SqlCommand(
                                    "INSERT INTO Stok (UrunID, Miktar, SonGuncelleme) VALUES (@UrunID, @Miktar, @Tarih)",
                                    conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@UrunID", urunId);
                                    cmd.Parameters.AddWithValue("@Miktar", yeniMiktar);
                                    cmd.Parameters.AddWithValue("@Tarih", DateTime.Now);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Sayım hareketi
                            int fark = Math.Abs(yeniMiktar - eskiMiktar);
                            using (var cmd = new SqlCommand(@"
                                INSERT INTO StokHareketleri (UrunID, HareketTipi, Miktar, Tarih, Aciklama)
                                VALUES (@UrunID, 'Sayim', @Miktar, @Tarih, @Aciklama)",
                                conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@UrunID", urunId);
                                cmd.Parameters.AddWithValue("@Miktar", fark);
                                cmd.Parameters.AddWithValue("@Tarih", DateTime.Now);
                                cmd.Parameters.AddWithValue("@Aciklama",
                                    string.Format("Manuel güncelleme: {0} → {1}", eskiMiktar, yeniMiktar));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        lblGuncelleSonuc.Text = string.Format(
                            "<div class=\"alert alert-success\">&#10003; '{0}' başarıyla güncellendi.</div>", ad);
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        lblGuncelleSonuc.Text = string.Format(
                            "<div class=\"alert alert-danger\">Hata: {0}</div>", ex.Message);
                    }
                }
            }
        }
        // ─── STOK GİRİŞİ ──────────────────────────────────────────────────────────

        protected void btnGirisKaydet_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "#tabGiris";
            lblGirisSonuc.Text = "";

            int urunId;
            if (!int.TryParse(ddlGirisUrun.SelectedValue, out urunId) || urunId == 0)
            {
                lblGirisSonuc.Text = "<div class=\"alert alert-danger\">Lütfen bir ürün seçin.</div>";
                return;
            }

            int miktar = 0;
            if (!int.TryParse(txtGirisMiktar.Text.Trim(), out miktar) || miktar <= 0)
            {
                lblGirisSonuc.Text = "<div class=\"alert alert-danger\">Geçerli bir miktar girin (en az 1).</div>";
                return;
            }

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Stok kaydı var mı?
                        int stokVar = 0;
                        using (var cmd = new SqlCommand(
                            "SELECT COUNT(*) FROM Stok WHERE UrunID=@ID", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ID", urunId);
                            stokVar = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        if (stokVar > 0)
                        {
                            using (var cmd = new SqlCommand(
                                "UPDATE Stok SET Miktar = Miktar + @M, SonGuncelleme=@T WHERE UrunID=@ID",
                                conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@M", miktar);
                                cmd.Parameters.AddWithValue("@T", DateTime.Now);
                                cmd.Parameters.AddWithValue("@ID", urunId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (var cmd = new SqlCommand(
                                "INSERT INTO Stok (UrunID,Miktar,SonGuncelleme) VALUES (@ID,@M,@T)",
                                conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@ID", urunId);
                                cmd.Parameters.AddWithValue("@M", miktar);
                                cmd.Parameters.AddWithValue("@T", DateTime.Now);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Hareket kaydı
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO StokHareketleri (UrunID,HareketTipi,Miktar,Tarih,Aciklama)
                            VALUES (@ID,'Giris',@M,@T,@A)", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ID", urunId);
                            cmd.Parameters.AddWithValue("@M", miktar);
                            cmd.Parameters.AddWithValue("@T", DateTime.Now);
                            cmd.Parameters.AddWithValue("@A",
                                string.IsNullOrWhiteSpace(txtGirisAciklama.Text)
                                ? "Manuel stok girişi" : txtGirisAciklama.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();

                        int yeniStok = GetMevcutStok(urunId);
                        lblGirisSonuc.Text = string.Format(
                            "<div class=\"alert alert-success\">&#10003; {0} adet giriş yapıldı. Güncel stok: <strong>{1}</strong></div>",
                            miktar, yeniStok);

                        txtGirisMiktar.Text = "1";
                        txtGirisAciklama.Text = "";
                        YukleUrunDropdown(ddlGirisUrun);
                        lblGirisMevcutStok.Text = "-";
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        lblGirisSonuc.Text = string.Format(
                            "<div class=\"alert alert-danger\">Hata: {0}</div>", ex.Message);
                    }
                }
            }
        }

        // ─── STOK ÇIKIŞI / SATIŞ ──────────────────────────────────────────────────

        protected void btnCikisKaydet_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "#tabCikis";
            lblCikisSonuc.Text = "";

            int urunId;
            if (!int.TryParse(ddlCikisUrun.SelectedValue, out urunId) || urunId == 0)
            {
                lblCikisSonuc.Text = "<div class=\"alert alert-danger\">Lütfen bir ürün seçin.</div>";
                return;
            }

            int miktar = 0;
            if (!int.TryParse(txtCikisMiktar.Text.Trim(), out miktar) || miktar <= 0)
            {
                lblCikisSonuc.Text = "<div class=\"alert alert-danger\">Geçerli bir miktar girin (en az 1).</div>";
                return;
            }

            int mevcutStok = GetMevcutStok(urunId);
            if (miktar > mevcutStok)
            {
                lblCikisSonuc.Text = string.Format(
                    "<div class=\"alert alert-danger\">Yetersiz stok! Mevcut stok: <strong>{0}</strong></div>",
                    mevcutStok);
                return;
            }

            decimal birimFiyat = 0;
            decimal.TryParse(txtCikisBirimFiyat.Text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out birimFiyat);

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Stok düş
                        using (var cmd = new SqlCommand(
                            "UPDATE Stok SET Miktar = Miktar - @M, SonGuncelleme=@T WHERE UrunID=@ID",
                            conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@M", miktar);
                            cmd.Parameters.AddWithValue("@T", DateTime.Now);
                            cmd.Parameters.AddWithValue("@ID", urunId);
                            cmd.ExecuteNonQuery();
                        }

                        // Hareket kaydı
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO StokHareketleri (UrunID,HareketTipi,Miktar,Tarih,Aciklama)
                            VALUES (@ID,'Cikis',@M,@T,@A)", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ID", urunId);
                            cmd.Parameters.AddWithValue("@M", miktar);
                            cmd.Parameters.AddWithValue("@T", DateTime.Now);
                            cmd.Parameters.AddWithValue("@A",
                                string.IsNullOrWhiteSpace(txtCikisAciklama.Text)
                                ? "Satış / çıkış" : txtCikisAciklama.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }

                        // Satışlar tablosuna kaydet
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO Satislar (UrunID,Miktar,BirimFiyat,Tarih)
                            VALUES (@ID,@M,@F,@T)", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ID", urunId);
                            cmd.Parameters.AddWithValue("@M", miktar);
                            cmd.Parameters.AddWithValue("@F", birimFiyat);
                            cmd.Parameters.AddWithValue("@T", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();

                        int yeniStok = GetMevcutStok(urunId);
                        lblCikisSonuc.Text = string.Format(
                            "<div class=\"alert alert-success\">&#10003; {0} adet çıkış kaydedildi. Güncel stok: <strong>{1}</strong> — Tutar: <strong>{2:N2} ₺</strong></div>",
                            miktar, yeniStok, miktar * birimFiyat);

                        txtCikisMiktar.Text = "1";
                        txtCikisBirimFiyat.Text = "";
                        txtCikisAciklama.Text = "";
                        YukleUrunDropdown(ddlCikisUrun);
                        lblCikisMevcutStok.Text = "-";
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        lblCikisSonuc.Text = string.Format(
                            "<div class=\"alert alert-danger\">Hata: {0}</div>", ex.Message);
                    }
                }
            }
        }

        // ─── ÜRÜN SİL ─────────────────────────────────────────────────────────────────────

        protected void btnSil_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "#tabGuncelle";

            int urunId;
            if (!int.TryParse(hfUrunID.Value, out urunId)) return;

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // FK sırasına göre bağlı kayıtları sil
                        foreach (string sql in new[]
                        {
                            "DELETE FROM StokAlarmlari   WHERE UrunID = @ID",
                            "DELETE FROM StokHareketleri WHERE UrunID = @ID",
                            "DELETE FROM Satislar        WHERE UrunID = @ID",
                            "DELETE FROM Stok            WHERE UrunID = @ID",
                            "DELETE FROM Urunler         WHERE UrunID = @ID"
                        })
                        {
                            using (var cmd = new SqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@ID", urunId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();

                        // Formu temizle
                        pnlGuncelleForm.Visible = false;
                        txtGuncelleArama.Text = "";
                        lblGetirHata.Text = string.Format(
                            "<div class=\"alert alert-success\">&#10003; Ürün No {0} başarıyla silindi.</div>", urunId);
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        pnlGuncelleForm.Visible = true;
                        lblGuncelleSonuc.Text = string.Format(
                            "<div class=\"alert alert-danger\">Silme hatası: {0}</div>", ex.Message);
                    }
                }
            }
        }
        // --- URUN LISTESI ---

        protected void gvUrunler_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            hfActiveTab.Value    = "#tabUrunler";
            gvUrunler.PageIndex  = e.NewPageIndex;
            YukleUrunListesi();
        }

        private void YukleUrunListesi()
        {
            const string sql = @"
                SELECT u.UrunID, u.Barkod, u.Ad AS UrunAdi, k.Ad AS Kategori,
                       u.Renk, u.Beden, u.Fiyat,
                       ISNULL(s.Miktar, 0) AS Miktar
                FROM   Urunler u
                INNER  JOIN Kategoriler k ON u.KategoriID = k.KategoriID
                LEFT   JOIN Stok s        ON s.UrunID     = u.UrunID
                WHERE  u.Aktif = 1
                ORDER  BY u.UrunID";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd  = new SqlCommand(sql, conn))
            {
                conn.Open();
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                gvUrunler.DataSource = dt;
                gvUrunler.DataBind();
                int pages = gvUrunler.PageCount;
                int cur   = gvUrunler.PageIndex + 1;
                lblUrunListeSonuc.Text = dt.Rows.Count + " ürün"
                    + (pages > 1 ? " | Sayfa " + cur + "/" + pages : "");
            }
        }

        // --- SATISLAR ---

        protected void gvSatislar_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            hfActiveTab.Value     = "#tabSatislar";
            gvSatislar.PageIndex  = e.NewPageIndex;
            YukleSatislar();
        }

        private void YukleSatislar()
        {
            const string sql = @"
                SELECT sa.SatisID,
                       CONVERT(VARCHAR, sa.Tarih, 104) AS Tarih,
                       u.Ad  AS UrunAdi,
                       k.Ad  AS Kategori,
                       sa.Miktar,
                       sa.BirimFiyat,
                       sa.Miktar * sa.BirimFiyat AS Tutar
                FROM   Satislar sa
                INNER  JOIN Urunler u     ON sa.UrunID    = u.UrunID
                INNER  JOIN Kategoriler k ON u.KategoriID = k.KategoriID
                ORDER  BY sa.Tarih DESC, sa.SatisID DESC";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd  = new SqlCommand(sql, conn))
            {
                conn.Open();
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                gvSatislar.DataSource = dt;
                gvSatislar.DataBind();
                int pages = gvSatislar.PageCount;
                int cur   = gvSatislar.PageIndex + 1;
                lblSatisSonuc.Text = dt.Rows.Count + " kayıt"
                    + (pages > 1 ? " | Sayfa " + cur + "/" + pages : "");
            }
        }

        // ── EXCEL İÇE AKTAR ──────────────────────────────────────────────────

        protected void btnSablonIndir_Click(object sender, EventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Ad,Barkod,Kategori,Renk,Beden,Fiyat,MinStokEsigi,BaslangicStok,GorselURL,Aktif");
            sb.AppendLine("Örnek Ürün,1234567890,Gömlek,Beyaz,M,299.90,5,10,,1");

            Response.Clear();
            Response.ContentType = "text/csv; charset=utf-8";
            Response.AddHeader("Content-Disposition", "attachment; filename=urun_sablon.csv");
            Response.BinaryWrite(Encoding.UTF8.GetPreamble());
            Response.Write(sb.ToString());
            Response.End();
        }

        protected void btnImport_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "#tabExcel";
            gvImportHatalar.Visible = false;
            lblImportSonuc.Text = "";

            if (!fuExcel.HasFile)
            {
                lblImportSonuc.Text = "<div class=\"alert alert-warning\">Lütfen bir .xlsx dosyası seçin.</div>";
                return;
            }

            string ext = System.IO.Path.GetExtension(fuExcel.FileName).ToLower();
            if (ext != ".xlsx")
            {
                lblImportSonuc.Text = "<div class=\"alert alert-danger\">Yalnızca .xlsx dosyaları desteklenmektedir.</div>";
                return;
            }

            int eklenen = 0, guncellenen = 0, atlanan = 0;
            var hatalar = new List<HataItem>();

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();

                using (var stream = fuExcel.FileContent)
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var config = new ExcelDataSetConfiguration
                    {
                        ConfigureDataTable = _ => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    };
                    var ds = reader.AsDataSet(config);
                    if (ds.Tables.Count == 0)
                    {
                        lblImportSonuc.Text = "<div class=\"alert alert-warning\">Excel boş veya okunamıyor.</div>";
                        return;
                    }

                    var tbl = ds.Tables[0];

                    for (int i = 0; i < tbl.Rows.Count; i++)
                    {
                        var row = tbl.Rows[i];
                        int satirNo = i + 2; // 1=başlık

                        string ad = GetCell(row, "Ad");
                        string barkod = GetCell(row, "Barkod");
                        string kategoriAd = GetCell(row, "Kategori");

                        if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(barkod) || string.IsNullOrWhiteSpace(kategoriAd))
                        {
                            hatalar.Add(new HataItem { Satir = satirNo, Mesaj = "Ad, Barkod veya Kategori boş — satır atlandı." });
                            atlanan++;
                            continue;
                        }

                        decimal fiyat;
                        int minStok, basStok;
                        if (!decimal.TryParse(GetCell(row, "Fiyat").Replace(',', '.'), System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture, out fiyat))
                        { hatalar.Add(new HataItem { Satir = satirNo, Mesaj = "Fiyat geçersiz — satır atlandı." }); atlanan++; continue; }

                        if (!int.TryParse(GetCell(row, "MinStokEsigi"), out minStok)) minStok = 0;
                        if (!int.TryParse(GetCell(row, "BaslangicStok"), out basStok)) basStok = 0;

                        string renk     = GetCell(row, "Renk");
                        string beden    = GetCell(row, "Beden");
                        string gorselUrl = GetCell(row, "GorselURL");
                        string aktifStr = GetCell(row, "Aktif");
                        int aktif = (aktifStr == "0") ? 0 : 1;

                        // Barkod mevcut mu? → varsa güncelle, yoksa ekle
                        int mevcutUrunId = 0;
                        using (var cmd = new SqlCommand("SELECT UrunID FROM Urunler WHERE Barkod = @B", conn))
                        {
                            cmd.Parameters.AddWithValue("@B", barkod);
                            var obj = cmd.ExecuteScalar();
                            if (obj != null) mevcutUrunId = Convert.ToInt32(obj);
                        }

                        // Kategori: yok ise oluştur
                        int kategoriId;
                        using (var cmd = new SqlCommand("SELECT KategoriID FROM Kategoriler WHERE Ad COLLATE Turkish_CI_AI = @A COLLATE Turkish_CI_AI", conn))
                        {
                            cmd.Parameters.AddWithValue("@A", kategoriAd);
                            var obj = cmd.ExecuteScalar();
                            if (obj != null)
                            {
                                kategoriId = (int)obj;
                            }
                            else
                            {
                                using (var ins = new SqlCommand(
                                    "INSERT INTO Kategoriler(Ad) VALUES(@A); SELECT SCOPE_IDENTITY()", conn))
                                {
                                    ins.Parameters.AddWithValue("@A", kategoriAd);
                                    kategoriId = Convert.ToInt32(ins.ExecuteScalar());
                                }
                                hatalar.Add(new HataItem { Satir = satirNo, Mesaj = $"'{kategoriAd}' kategorisi yeni oluşturuldu." });
                            }
                        }

                        // Ürün ekle veya güncelle
                        int urunId;
                        if (mevcutUrunId > 0)
                        {
                            // Mevcut ürünü güncelle
                            using (var cmd = new SqlCommand(@"
                                UPDATE Urunler SET
                                    KategoriID=@KID, Ad=@Ad, Renk=@Renk, Beden=@Beden,
                                    Fiyat=@Fiyat, MinStokEsigi=@Min, GorselURL=@Gorsel, Aktif=@Aktif
                                WHERE UrunID=@UID", conn))
                            {
                                cmd.Parameters.AddWithValue("@KID",    kategoriId);
                                cmd.Parameters.AddWithValue("@Ad",     ad);
                                cmd.Parameters.AddWithValue("@Renk",   string.IsNullOrEmpty(renk)     ? (object)DBNull.Value : renk);
                                cmd.Parameters.AddWithValue("@Beden",  string.IsNullOrEmpty(beden)    ? (object)DBNull.Value : beden);
                                cmd.Parameters.AddWithValue("@Fiyat",  fiyat);
                                cmd.Parameters.AddWithValue("@Min",    minStok);
                                cmd.Parameters.AddWithValue("@Gorsel", string.IsNullOrEmpty(gorselUrl) ? (object)DBNull.Value : gorselUrl);
                                cmd.Parameters.AddWithValue("@Aktif",  aktif);
                                cmd.Parameters.AddWithValue("@UID",    mevcutUrunId);
                                cmd.ExecuteNonQuery();
                            }
                            urunId = mevcutUrunId;
                            guncellenen++;
                        }
                        else
                        {
                            // Yeni ürün ekle
                            using (var cmd = new SqlCommand(@"
                                INSERT INTO Urunler(KategoriID,Ad,Barkod,Renk,Beden,Fiyat,MinStokEsigi,GorselURL,Aktif)
                                VALUES(@KID,@Ad,@Barkod,@Renk,@Beden,@Fiyat,@Min,@Gorsel,@Aktif);
                                SELECT SCOPE_IDENTITY()", conn))
                            {
                                cmd.Parameters.AddWithValue("@KID",    kategoriId);
                                cmd.Parameters.AddWithValue("@Ad",     ad);
                                cmd.Parameters.AddWithValue("@Barkod", barkod);
                                cmd.Parameters.AddWithValue("@Renk",   string.IsNullOrEmpty(renk)     ? (object)DBNull.Value : renk);
                                cmd.Parameters.AddWithValue("@Beden",  string.IsNullOrEmpty(beden)    ? (object)DBNull.Value : beden);
                                cmd.Parameters.AddWithValue("@Fiyat",  fiyat);
                                cmd.Parameters.AddWithValue("@Min",    minStok);
                                cmd.Parameters.AddWithValue("@Gorsel", string.IsNullOrEmpty(gorselUrl) ? (object)DBNull.Value : gorselUrl);
                                cmd.Parameters.AddWithValue("@Aktif",  aktif);
                                urunId = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                            eklenen++;
                        }

                        // Stok ekle veya güncelle
                        // Mevcut ürün → mevcut stoğa EKLE; yeni ürün → direkt yaz
                        string stokSql = mevcutUrunId > 0
                            ? @"IF EXISTS (SELECT 1 FROM Stok WHERE UrunID=@UID)
                                    UPDATE Stok SET Miktar = Miktar + @M, SonGuncelleme=GETDATE() WHERE UrunID=@UID
                                ELSE
                                    INSERT INTO Stok(UrunID,Miktar,SonGuncelleme) VALUES(@UID,@M,GETDATE())"
                            : @"IF EXISTS (SELECT 1 FROM Stok WHERE UrunID=@UID)
                                    UPDATE Stok SET Miktar=@M, SonGuncelleme=GETDATE() WHERE UrunID=@UID
                                ELSE
                                    INSERT INTO Stok(UrunID,Miktar,SonGuncelleme) VALUES(@UID,@M,GETDATE())";

                        using (var cmd = new SqlCommand(stokSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@UID", urunId);
                            cmd.Parameters.AddWithValue("@M",   basStok);
                            cmd.ExecuteNonQuery();
                        }

                    } // end row loop
                }
            }

            // Sonuç
            var sb = new System.Text.StringBuilder();
            sb.Append("<div class=\"alert alert-success\">");
            if (eklenen > 0)   sb.Append($"<strong>{eklenen} yeni ürün</strong> eklendi. ");
            if (guncellenen > 0) sb.Append($"<strong>{guncellenen} ürün</strong> güncellendi. ");
            if (atlanan > 0)   sb.Append($"<strong>{atlanan} satır</strong> atlandı.");
            if (eklenen == 0 && guncellenen == 0) sb.Append("Hiçbir değişiklik yapılmadı.");
            sb.Append("</div>");
            lblImportSonuc.Text = sb.ToString();

            if (hatalar.Count > 0)
            {
                gvImportHatalar.DataSource = hatalar;
                gvImportHatalar.DataBind();
                gvImportHatalar.Visible = true;
            }
        }

        private static string GetCell(DataRow row, string col)
        {
            if (!row.Table.Columns.Contains(col)) return "";
            var v = row[col];
            return (v == null || v == DBNull.Value) ? "" : v.ToString().Trim();
        }

        protected void btnKategoriTemizle_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "#tabExcel";
            gvImportHatalar.Visible = false;

            var birlestirilenler = new List<HataItem>();

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();

                var dt = new DataTable();
                using (var cmd = new SqlCommand(@"
                    SELECT a.KategoriID AS TutulacakID, a.Ad AS TutulacakAd,
                           b.KategoriID AS SilinecekID, b.Ad AS SilinecekAd
                    FROM Kategoriler a
                    JOIN Kategoriler b
                        ON a.Ad COLLATE Turkish_CI_AI = b.Ad COLLATE Turkish_CI_AI
                       AND a.KategoriID < b.KategoriID", conn))
                {
                    new SqlDataAdapter(cmd).Fill(dt);
                }

                if (dt.Rows.Count == 0)
                {
                    lblImportSonuc.Text = "<div class=\"alert alert-success\">Duplicate kategori bulunamadı, her şey temiz!</div>";
                    return;
                }

                foreach (DataRow row in dt.Rows)
                {
                    int tutulacak   = (int)row["TutulacakID"];
                    int silinecek   = (int)row["SilinecekID"];
                    string tutAdStr = row["TutulacakAd"].ToString();
                    string silAdStr = row["SilinecekAd"].ToString();

                    using (var cmd = new SqlCommand(
                        "UPDATE Urunler SET KategoriID=@K WHERE KategoriID=@D", conn))
                    {
                        cmd.Parameters.AddWithValue("@K", tutulacak);
                        cmd.Parameters.AddWithValue("@D", silinecek);
                        cmd.ExecuteNonQuery();
                    }

                    using (var cmd = new SqlCommand(
                        "DELETE FROM Kategoriler WHERE KategoriID=@D", conn))
                    {
                        cmd.Parameters.AddWithValue("@D", silinecek);
                        cmd.ExecuteNonQuery();
                    }

                    birlestirilenler.Add(new HataItem
                    {
                        Satir = silinecek,
                        Mesaj = $"'{silAdStr}' → '{tutAdStr}' ile birleştirildi, tüm ürünler taşındı."
                    });
                }
            }

            lblImportSonuc.Text = $"<div class=\"alert alert-success\"><strong>{birlestirilenler.Count} duplicate kategori</strong> temizlendi.</div>";
            gvImportHatalar.DataSource = birlestirilenler;
            gvImportHatalar.DataBind();
            gvImportHatalar.Visible = true;
        }

        // ── SATIŞ EXCEL İÇE AKTAR ─────────────────────────────────────────────

        protected void btnSatisSablon_Click(object sender, EventArgs e)
        {
            var sb2 = new StringBuilder();
            sb2.AppendLine("Barkod,Miktar,BirimFiyat,Tarih");
            sb2.AppendLine("UST-001,3,949.90,24.05.2026");
            sb2.AppendLine("ALT-016,2,1099.90,24.05.2026");
            Response.Clear();
            Response.ContentType = "text/csv; charset=utf-8";
            Response.AddHeader("Content-Disposition", "attachment; filename=satis_sablon.csv");
            Response.BinaryWrite(Encoding.UTF8.GetPreamble());
            Response.Write(sb2.ToString());
            Response.End();
        }

        protected void btnSatisImport_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "#tabSatislar";
            gvSatisImportHatalar.Visible = false;
            lblSatisImportSonuc.Text = "";

            if (!fuSatisExcel.HasFile)
            {
                lblSatisImportSonuc.Text = "<div class=\"alert alert-warning\">Lütfen bir .xlsx dosyası seçin.</div>";
                return;
            }
            if (System.IO.Path.GetExtension(fuSatisExcel.FileName).ToLower() != ".xlsx")
            {
                lblSatisImportSonuc.Text = "<div class=\"alert alert-danger\">Yalnızca .xlsx dosyaları desteklenmektedir.</div>";
                return;
            }

            int eklenen = 0, atlanan = 0;
            var hatalarS = new List<HataItem>();

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var stream = fuSatisExcel.FileContent)
                using (var rdr = ExcelReaderFactory.CreateReader(stream))
                {
                    var ds = rdr.AsDataSet(new ExcelDataSetConfiguration
                    {
                        ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
                    });
                    if (ds.Tables.Count == 0)
                    {
                        lblSatisImportSonuc.Text = "<div class=\"alert alert-warning\">Excel boş veya okunamıyor.</div>";
                        return;
                    }

                    var tbl = ds.Tables[0];
                    for (int i = 0; i < tbl.Rows.Count; i++)
                    {
                        var row    = tbl.Rows[i];
                        int satirNo = i + 2;

                        // --- Validasyon ---
                        string barkod = GetCell(row, "Barkod");
                        if (string.IsNullOrWhiteSpace(barkod))
                        { hatalarS.Add(new HataItem { Satir = satirNo, Mesaj = "Barkod boş — atlandı." }); atlanan++; continue; }

                        int miktar;
                        if (!int.TryParse(GetCell(row, "Miktar"), out miktar) || miktar <= 0)
                        { hatalarS.Add(new HataItem { Satir = satirNo, Mesaj = "Miktar geçersiz — atlandı." }); atlanan++; continue; }

                        decimal birimFiyat;
                        if (!decimal.TryParse(GetCell(row, "BirimFiyat").Replace(',', '.'),
                                System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture, out birimFiyat) || birimFiyat < 0)
                        { hatalarS.Add(new HataItem { Satir = satirNo, Mesaj = "BirimFiyat geçersiz — atlandı." }); atlanan++; continue; }

                        DateTime tarih = DateTime.Today;
                        string tarihStr = GetCell(row, "Tarih");
                        if (!string.IsNullOrEmpty(tarihStr))
                            DateTime.TryParseExact(tarihStr,
                                new[] { "dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd", "dd/MM/yyyy" },
                                System.Globalization.CultureInfo.InvariantCulture,
                                System.Globalization.DateTimeStyles.None, out tarih);

                        // --- UrunID bul ---
                        int urunId = 0;
                        using (var cmd = new SqlCommand(
                            "SELECT UrunID FROM Urunler WHERE Barkod = @B AND Aktif = 1", conn))
                        {
                            cmd.Parameters.AddWithValue("@B", barkod);
                            var obj = cmd.ExecuteScalar();
                            if (obj == null)
                            { hatalarS.Add(new HataItem { Satir = satirNo, Mesaj = "Barkod '" + barkod + "' bulunamadı — atlandı." }); atlanan++; continue; }
                            urunId = Convert.ToInt32(obj);
                        }

                        // --- Stok kontrolü ---
                        int mevcutStok = 0;
                        using (var cmd = new SqlCommand(
                            "SELECT ISNULL(Miktar, 0) FROM Stok WHERE UrunID = @UID", conn))
                        {
                            cmd.Parameters.AddWithValue("@UID", urunId);
                            var obj = cmd.ExecuteScalar();
                            if (obj != null) mevcutStok = Convert.ToInt32(obj);
                        }
                        if (mevcutStok < miktar)
                        { hatalarS.Add(new HataItem { Satir = satirNo, Mesaj = "Barkod '" + barkod + "': yetersiz stok (mevcut: " + mevcutStok + ", istenen: " + miktar + ") — atlandı." }); atlanan++; continue; }

                        // --- Per-row transaction: Satış + Stok + Hareket + Alarm ---
                        using (var tran = conn.BeginTransaction())
                        {
                            try
                            {
                                // 1) Satislar INSERT
                                using (var cmd = new SqlCommand(
                                    "INSERT INTO Satislar(UrunID,Miktar,BirimFiyat,Tarih) VALUES(@UID,@M,@F,@T)",
                                    conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@UID", urunId);
                                    cmd.Parameters.AddWithValue("@M",   miktar);
                                    cmd.Parameters.AddWithValue("@F",   birimFiyat);
                                    cmd.Parameters.AddWithValue("@T",   tarih);
                                    cmd.ExecuteNonQuery();
                                }

                                // 2) Stok azalt
                                using (var cmd = new SqlCommand(
                                    "UPDATE Stok SET Miktar = Miktar - @M, SonGuncelleme = GETDATE() WHERE UrunID = @UID",
                                    conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@M",   miktar);
                                    cmd.Parameters.AddWithValue("@UID", urunId);
                                    cmd.ExecuteNonQuery();
                                }

                                // 3) StokHareketleri — Cikis
                                using (var cmd = new SqlCommand(
                                    "INSERT INTO StokHareketleri(UrunID,HareketTipi,Miktar,Tarih,Aciklama) VALUES(@UID,'Cikis',@M,@T,N'Excel satış aktarımı')",
                                    conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@UID", urunId);
                                    cmd.Parameters.AddWithValue("@M",   miktar);
                                    cmd.Parameters.AddWithValue("@T",   tarih);
                                    cmd.ExecuteNonQuery();
                                }

                                // 4) MinStokEsigi alarm kontrolü
                                int yeniStok = 0, minEsik = 0;
                                using (var cmd = new SqlCommand(
                                    "SELECT u.MinStokEsigi, ISNULL(s.Miktar,0) FROM Urunler u LEFT JOIN Stok s ON s.UrunID = u.UrunID WHERE u.UrunID = @UID",
                                    conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@UID", urunId);
                                    using (var rd2 = cmd.ExecuteReader())
                                    {
                                        if (rd2.Read())
                                        {
                                            minEsik  = rd2.IsDBNull(0) ? 0 : rd2.GetInt32(0);
                                            yeniStok = rd2.GetInt32(1);
                                        }
                                    }
                                }

                                if (yeniStok < minEsik)
                                {
                                    int alarmVar = 0;
                                    using (var cmd = new SqlCommand(
                                        "SELECT COUNT(*) FROM StokAlarmlari WHERE UrunID = @UID AND Cozuldu = 0",
                                        conn, tran))
                                    {
                                        cmd.Parameters.AddWithValue("@UID", urunId);
                                        alarmVar = (int)cmd.ExecuteScalar();
                                    }
                                    if (alarmVar == 0)
                                    {
                                        using (var cmd = new SqlCommand(
                                            "INSERT INTO StokAlarmlari(UrunID,TetiklendigiTarih,EpostaGonderildi,Cozuldu) VALUES(@UID,GETDATE(),0,0)",
                                            conn, tran))
                                        {
                                            cmd.Parameters.AddWithValue("@UID", urunId);
                                            cmd.ExecuteNonQuery();
                                        }
                                    }
                                }

                                tran.Commit();
                                eklenen++;
                            }
                            catch (Exception ex)
                            {
                                tran.Rollback();
                                hatalarS.Add(new HataItem { Satir = satirNo, Mesaj = "DB hatası: " + ex.Message });
                                atlanan++;
                            }
                        }
                    }
                }
            }

            // Listeyi yenile
            gvSatislar.PageIndex = 0;
            YukleSatislar();

            lblSatisImportSonuc.Text = "<div class=\"alert alert-success\"><strong>" + eklenen + " satış</strong> kaydedildi"
                + (atlanan > 0 ? ", <strong>" + atlanan + " satır</strong> atlandı." : ".") + "</div>";

            if (hatalarS.Count > 0)
            {
                gvSatisImportHatalar.DataSource = hatalarS;
                gvSatisImportHatalar.DataBind();
                gvSatisImportHatalar.Visible = true;
            }
        }

        private class HataItem
        {
            public int    Satir { get; set; }
            public string Mesaj { get; set; }
        }
    }
}