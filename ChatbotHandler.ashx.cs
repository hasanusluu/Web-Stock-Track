using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WEB_Proje
{
    public class ChatbotHandler : IHttpHandler, System.Web.SessionState.IRequiresSessionState
    {
        private string ConnStr =>
            ConfigurationManager.ConnectionStrings["StokTakipDb"].ConnectionString;

        private string GeminiApiKey =>
            ConfigurationManager.AppSettings["GeminiApiKey"] ?? "";

        private string GeminiModel =>
            ConfigurationManager.AppSettings["GeminiModel"] ?? "gemini-2.5-flash";

        private const string SYSTEM_PROMPT =
"Sen bir kıyafet mağazası stok takip sistemi için uzman bir asistansın.\n\n" +
"VERİTABANI ŞEMASI (SQL Server — StokTakip):\n\n" +
"Kategoriler(KategoriID int PK, Ad nvarchar, Aciklama nvarchar)\n" +
"  Kategoriler: 1=Üst Giyim, 2=Alt Giyim, 3=Dış Giyim, 4=Ayakkabı, 5=Aksesuar,\n" +
"               6=Spor Giyim, 7=İç Giyim, 8=Çocuk Giyim, 9=Yeni Sezon\n\n" +
"Urunler(UrunID int PK, KategoriID int FK->Kategoriler, Ad nvarchar, Barkod nvarchar,\n" +
"        Renk nvarchar, Beden nvarchar, Fiyat decimal, MinStokEsigi int,\n" +
"        GorselURL nvarchar, Aktif bit)\n" +
"  Barkod önekleri: UST/ALT/DIS/AYK/AKS/SPR/ICG/COC/YNS\n\n" +
"Stok(StokID int PK, UrunID int FK->Urunler, Miktar int, SonGuncelleme datetime)\n\n" +
"StokHareketleri(HareketID int PK, UrunID int FK->Urunler,\n" +
"                HareketTipi nvarchar [Giris/Cikis/Sayim],\n" +
"                Miktar int, Tarih datetime, Aciklama nvarchar)\n\n" +
"Satislar(SatisID int PK, UrunID int FK->Urunler, Miktar int, BirimFiyat decimal, Tarih datetime)\n\n" +
"StokAlarmlari(AlarmID int PK, UrunID int FK->Urunler, TetiklendigiTarih datetime,\n" +
"              EpostaGonderildi bit, Cozuldu bit)\n\n" +
"ExcelImportLog(LogID int PK, Tarih datetime, DosyaAdi nvarchar,\n" +
"               BasariliSatir int, HataliSatir int, Notlar nvarchar)\n\n" +
"KURALLAR — HEPSİNE UYACAKSIN:\n" +
"1. YALNIZCA tek bir geçerli T-SQL SELECT ifadesi döndür. Başka hiçbir şey yazma.\n" +
"2. Markdown yok (``` yok), açıklama yok, yorum yok — sadece ham SQL.\n" +
"3. Sadece SELECT veya WITH (CTE) ile başlayan sorgular. INSERT/UPDATE/DELETE/DROP/CREATE/ALTER/EXEC/TRUNCATE KESİNLİKLE YASAK.\n" +
"4. Kullanıcı sayı belirtmediyse TOP 100 veya daha az kullan.\n" +
"5. Stok miktarı için Stok tablosuna LEFT JOIN yap, ISNULL(s.Miktar, 0) kullan.\n" +
"6. Kategori adı gerektiğinde Kategoriler tablosuna JOIN yap.\n" +
"7. Kritik stok tanımı: ISNULL(s.Miktar, 0) <= u.MinStokEsigi\n" +
"8. Ürün sorgularında her zaman u.Aktif = 1 filtresi ekle.\n" +
"9. Tarih formatı: CONVERT(nvarchar, col, 104) + ' ' + CONVERT(nvarchar(5), col, 108)\n" +
"10. Türkçe kolon alias kullan (örnek: AS [Ürün Adı], AS Stok, AS Kategori).\n" +
"11. Türkçe karakter içeren tüm string literal'ların önüne N koy (örnek: N'İç Giyim', N'Üst Giyim').\n" +
"12. Kullanıcı kim olduğunu sorarsa (sen nesin, kimsin, adın ne vb.):\n" +
"    KIMLIK: Ben mağazanın Stok Asistanıyım. Sadece mağaza içi stok konularında yardımcı olabilirim.\n" +
"13. Mağaza stoğuyla ilgisi olmayan sorular için (hava durumu, genel bilgi, selamlama vb.):\n" +
"    HATA: Ben mağazanın Stok Asistanıyım, sadece mağaza içi stok konularında cevap verebilirim.";

        // ── HTTP Handler girişi ───────────────────────────────────────────────────

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Cache.SetNoStore();

            if (context.Session["KullaniciID"] == null)
            {
                Write(context, Reply("Hata: Oturum bulunamadı. Lütfen giriş yapın."));
                return;
            }

            // POST body'den history oku; fallback olarak query string kullan
            string q = "";
            JArray history = null;

            if (context.Request.HttpMethod == "POST" && context.Request.ContentLength > 0)
            {
                try
                {
                    string body = new System.IO.StreamReader(context.Request.InputStream, Encoding.UTF8).ReadToEnd();
                    var bodyJson = JObject.Parse(body);
                    history = bodyJson["history"] as JArray;
                    if (history != null && history.Count > 0)
                    {
                        var last = history.Last;
                        if (last["role"]?.ToString() == "user")
                            q = last["text"]?.ToString()?.Trim() ?? "";
                    }
                }
                catch { /* parse hatası — query string'e düş */ }
            }

            if (string.IsNullOrEmpty(q))
                q = (context.Request.QueryString["q"] ?? "").Trim();

            if (string.IsNullOrEmpty(q))
            {
                Write(context, Reply("Lutfen bir soru yazin."));
                return;
            }

            if (string.IsNullOrEmpty(GeminiApiKey) || GeminiApiKey == "BURAYA_GEMINI_API_KEY_GIRINIZ")
            {
                Write(context, Reply("Gemini API anahtari ayarlanmamis.\nWeb.config > appSettings > GeminiApiKey degerini girin."));
                return;
            }

            try
            {
                string sql = CallGemini(q, history);

                if (sql.StartsWith("KIMLIK:", StringComparison.OrdinalIgnoreCase))
                {
                    Write(context, Reply(sql.Substring(7).Trim()));
                    return;
                }

                if (sql.StartsWith("HATA:", StringComparison.OrdinalIgnoreCase) ||
                    sql.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase))
                {
                    string msg = Regex.Replace(sql, @"^(HATA|ERROR):\s*", "", RegexOptions.IgnoreCase);
                    Write(context, Reply(msg));
                    return;
                }

                if (!IsSafeSelect(sql))
                {
                    Write(context, Reply("Guvenlik: Yalnizca SELECT sorgulari calistirilab ilir."));
                    return;
                }

                DataTable dt = Exec(sql);
                string reply = dt.Rows.Count == 0
                    ? "Sorgu calisti, sonuc bulunamadi."
                    : dt.Rows.Count + " kayit getirildi.";

                Write(context, new { reply, sql, rows = ToList(dt) });
            }
            catch (Exception ex)
            {
                Write(context, Reply("Hata: " + ex.Message));
            }
        }

        // ── Gemini API çağrısı ───────────────────────────────────────────────────

        private string CallGemini(string userQuestion, JArray history = null)
        {
            string url = string.Format(
                "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent?key={1}",
                GeminiModel, GeminiApiKey);

            // Çok-turlu konuşma geçmişini Gemini contents formatına çevir
            object[] contents;
            if (history != null && history.Count > 0)
            {
                var list = new List<object>();
                foreach (var turn in history)
                {
                    string role = turn["role"]?.ToString() ?? "user";
                    string text = turn["text"]?.ToString() ?? "";
                    list.Add(new { role = role, parts = new[] { new { text = text } } });
                }
                contents = list.ToArray();
            }
            else
            {
                contents = new object[]
                {
                    new { role = "user", parts = new[] { new { text = userQuestion } } }
                };
            }

            var requestBody = new
            {
                system_instruction = new
                {
                    parts = new[] { new { text = SYSTEM_PROMPT } }
                },
                contents = contents,
                generationConfig = new
                {
                    temperature = 0.1,
                    maxOutputTokens = 1024
                }
            };

            string jsonBody = JsonConvert.SerializeObject(requestBody);

            using (var client = new WebClient())
            {
                client.Encoding = Encoding.UTF8;
                client.Headers[HttpRequestHeader.ContentType] = "application/json";
                string responseText = client.UploadString(url, "POST", jsonBody);

                var json = JObject.Parse(responseText);
                string text = json["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString() ?? "";

                // Gemini bazen markdown kod blogu icinde dondurur — temizle
                text = Regex.Replace(text, @"```sql\s*", "", RegexOptions.IgnoreCase);
                text = Regex.Replace(text, @"```\s*", "");
                return text.Trim();
            }
        }

        // ── Güvenlik kontrolü ────────────────────────────────────────────────────

        private static bool IsSafeSelect(string sql)
        {
            string upper = sql.Trim().ToUpperInvariant();
            if (!upper.StartsWith("SELECT") && !upper.StartsWith("WITH"))
                return false;

            string[] forbidden =
            {
                "INSERT", "UPDATE", "DELETE", "DROP", "CREATE", "ALTER",
                "EXEC", "EXECUTE", "TRUNCATE", "MERGE", "GRANT", "REVOKE",
                "BULK", "OPENROWSET", "OPENDATASOURCE", "XP_", "SP_"
            };
            foreach (var kw in forbidden)
                if (Regex.IsMatch(upper, @"\b" + kw + @"\b"))
                    return false;

            return true;
        }

        // ── Yardımcılar ──────────────────────────────────────────────────────────

        private DataTable Exec(string sql)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandTimeout = 15;
                conn.Open();
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private static List<Dictionary<string, object>> ToList(DataTable dt)
        {
            var list = new List<Dictionary<string, object>>(dt.Rows.Count);
            foreach (DataRow row in dt.Rows)
            {
                var d = new Dictionary<string, object>(dt.Columns.Count);
                foreach (DataColumn col in dt.Columns)
                    d[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                list.Add(d);
            }
            return list;
        }

        private static object Reply(string msg) =>
            new { reply = msg, sql = (string)null, rows = (object)null };

        private void Write(HttpContext ctx, object obj) =>
            ctx.Response.Write(JsonConvert.SerializeObject(obj));

        public bool IsReusable => false;
    }
}
