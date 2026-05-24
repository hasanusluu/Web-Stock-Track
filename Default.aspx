<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WEB_Proje._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
<div class="row gx-4">

    <%-- ══════════════════ ANA İÇERİK ══════════════════ --%>
    <div class="col-lg-9">
        <main class="dashboard">

            <div class="row mb-4">
                <div class="col-12">
                    <div class="card dashboard-hero">
                        <div class="card-body">
                            <h1 class="h2">Mağaza Stok Takip Paneli</h1>
                            <p class="lead">Kıyafet ve ürün stoklarını sorgulayın, ürün numaralarına göre arama yapın ve hızlıca stok bilgilerine ulaşın.</p>
                            <div class="d-flex flex-wrap gap-2">
                                <span class="badge bg-primary">Hızlı sorgulama</span>
                                <span class="badge bg-success">Kıyafet stok yönetimi</span>
                                <span class="badge bg-info text-dark">Chatbot destekli arama</span>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row gy-4">
                <div class="col-lg-6">
                    <div class="card dashboard-card">
                        <div class="card-header">
                            <h2 class="h5 mb-0">Ürün Numarası / Barkod ile Sorgula</h2>
                        </div>
                        <div class="card-body">
                            <div class="mb-3">
                                <label class="form-label">Ürün No veya Barkod</label>
                                <asp:TextBox ID="txtUrunNo" runat="server" CssClass="form-control" placeholder="Örn: 1001 veya barkod numarası"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnUrunSorgula" runat="server" Text="Sorgula" CssClass="btn btn-primary" OnClick="btnUrunSorgula_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-lg-6">
                    <div class="card dashboard-card">
                        <div class="card-header">
                            <h2 class="h5 mb-0">Kategori / Kıyafet Arama</h2>
                        </div>
                        <div class="card-body">
                            <div class="mb-3">
                                <label class="form-label">Ürün Adı veya Kategori</label>
                                <asp:TextBox ID="txtKategoriArama" runat="server" CssClass="form-control" placeholder="Örn: mont, gömlek, kaban"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnKategoriAra" runat="server" Text="Aramayı Başlat" CssClass="btn btn-primary" OnClick="btnKategoriAra_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="row gy-4 mt-1 stock-metrics">
                <div class="col-md-4">
                    <div class="card metric-card text-white" style="background: linear-gradient(135deg,#4f46e5,#7c3aed);">
                        <div class="card-body">
                            <div class="metric-value"><asp:Label ID="lblToplamUrun" runat="server" Text="..."></asp:Label></div>
                            <div class="metric-label">Toplam Ürün</div>
                        </div>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="card metric-card text-white" style="background: linear-gradient(135deg,#10b981,#059669);">
                        <div class="card-body">
                            <div class="metric-value"><asp:Label ID="lblToplamStok" runat="server" Text="..."></asp:Label></div>
                            <div class="metric-label">Toplam Stok Miktarı</div>
                        </div>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="card metric-card text-white" style="background: linear-gradient(135deg,#f59e0b,#d97706);">
                        <div class="card-body">
                            <div class="metric-value"><asp:Label ID="lblKritikStok" runat="server" Text="..."></asp:Label></div>
                            <div class="metric-label">Kritik Stok (Az Kalan)</div>
                        </div>
                    </div>
                </div>
            </div>

            <asp:HiddenField ID="hfActiveTab" runat="server" Value="#tabStok" />

            <div class="row gy-4">
                <div class="col-12">

                    <%-- Tab Navigasyon --%>
                    <ul class="nav nav-tabs" id="defaultTabs" role="tablist">
                        <li class="nav-item" role="presentation">
                            <button class="nav-link <%= hfActiveTab.Value == "#tabSatislarD" ? "" : "active" %>" id="tab-stok-btn" data-bs-toggle="tab"
                                    data-bs-target="#tabStok" type="button" role="tab">
                                Stok Listesi
                            </button>
                        </li>
                        <li class="nav-item" role="presentation">
                            <button class="nav-link <%= hfActiveTab.Value == "#tabSatislarD" ? "active" : "" %>" id="tab-satis-btn" data-bs-toggle="tab"
                                    data-bs-target="#tabSatislarD" type="button" role="tab">
                                Satışlar
                            </button>
                        </li>
                    </ul>

                    <div class="tab-content">

                        <%-- TAB 1: Stok Listesi --%>
                        <div class="tab-pane fade <%= hfActiveTab.Value == "#tabSatislarD" ? "" : "show active" %>" id="tabStok" role="tabpanel">
                            <div class="card border-top-0 rounded-top-0">
                                <div class="card-header d-flex justify-content-between align-items-center">
                                    <h2 class="h5 mb-0">Stok Listesi</h2>
                                    <asp:Label ID="lblAramaSonuc" runat="server" CssClass="text-muted small"></asp:Label>
                                </div>
                                <div class="card-body table-responsive">
                                    <asp:GridView ID="gvStokListesi" runat="server"
                                        CssClass="table table-hover align-middle mb-0"
                                        AutoGenerateColumns="False"
                                        GridLines="None"
                                        AllowPaging="True"
                                        PageSize="20"
                                        OnPageIndexChanging="gvStokListesi_PageIndexChanging"
                                        EmptyDataText="Kayıt bulunamadı.">
                                        <PagerSettings Mode="NumericFirstLast" FirstPageText="&laquo;" LastPageText="&raquo;" PageButtonCount="7" />
                                        <PagerStyle CssClass="gv-pager" HorizontalAlign="Center" />
                                        <Columns>
                                            <asp:BoundField DataField="UrunID"   HeaderText="Ürün No" />
                                            <asp:BoundField DataField="Barkod"   HeaderText="Barkod" />
                                            <asp:BoundField DataField="UrunAdi"  HeaderText="Ürün Adı" />
                                            <asp:BoundField DataField="Kategori" HeaderText="Kategori" />
                                            <asp:BoundField DataField="Renk"     HeaderText="Renk" />
                                            <asp:BoundField DataField="Beden"    HeaderText="Beden" />
                                            <asp:BoundField DataField="Fiyat"    HeaderText="Fiyat (₺)" DataFormatString="{0:N2}" />
                                            <asp:BoundField DataField="Miktar"   HeaderText="Stok" />
                                            <asp:TemplateField HeaderText="Durum">
                                                <ItemTemplate>
                                                    <%# GetStokDurumu(Convert.ToInt32(Eval("Miktar")), Convert.ToInt32(Eval("MinStokEsigi"))) %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <%-- TAB 2: Satışlar --%>
                        <div class="tab-pane fade <%= hfActiveTab.Value == "#tabSatislarD" ? "show active" : "" %>" id="tabSatislarD" role="tabpanel">
                            <div class="card border-top-0 rounded-top-0">
                                <div class="card-header d-flex justify-content-between align-items-center">
                                    <h2 class="h5 mb-0">Satış Kayıtları</h2>
                                    <asp:Label ID="lblSatisSonucD" runat="server" CssClass="text-muted small"></asp:Label>
                                </div>
                                <div class="card-body table-responsive">
                                    <asp:GridView ID="gvSatislarD" runat="server"
                                        CssClass="table table-hover align-middle mb-0"
                                        AutoGenerateColumns="False"
                                        GridLines="None"
                                        AllowPaging="True"
                                        PageSize="20"
                                        OnPageIndexChanging="gvSatislarD_PageIndexChanging"
                                        EmptyDataText="Kayıt bulunamadı.">
                                        <PagerSettings Mode="NumericFirstLast" FirstPageText="&laquo;" LastPageText="&raquo;" PageButtonCount="7" />
                                        <PagerStyle CssClass="gv-pager" HorizontalAlign="Center" />
                                        <Columns>
                                            <asp:BoundField DataField="SatisID"    HeaderText="Satış No" />
                                            <asp:BoundField DataField="Tarih"      HeaderText="Tarih" />
                                            <asp:BoundField DataField="UrunAdi"    HeaderText="Ürün Adı" />
                                            <asp:BoundField DataField="Kategori"   HeaderText="Kategori" />
                                            <asp:BoundField DataField="Miktar"     HeaderText="Miktar" />
                                            <asp:BoundField DataField="BirimFiyat" HeaderText="Birim Fiyat (₺)" DataFormatString="{0:N2}" />
                                            <asp:BoundField DataField="Tutar"      HeaderText="Tutar (₺)"       DataFormatString="{0:N2}" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                    </div><%-- /tab-content --%>

                </div>
            </div>

            <%-- Tab tıklamasında hidden field'ı güncelle --%>
            <script>
                document.querySelectorAll('#defaultTabs [data-bs-toggle="tab"]').forEach(function (btn) {
                    btn.addEventListener('shown.bs.tab', function (e) {
                        document.getElementById('<%= hfActiveTab.ClientID %>').value =
                            e.target.getAttribute('data-bs-target');
                    });
                });
            </script>

        </main>
    </div><%-- /col-lg-9 --%>

    <%-- ══════════════════ REKLAM SIDEBAR ══════════════════ --%>
    <div class="col-lg-3 d-none d-lg-block" id="adSidebar">
        <div class="ad-sidebar-inner">

            <%-- Gizle / Göster butonu --%>
            <div class="ad-toggle-wrap">
                <button id="adToggleBtn" class="ad-toggle-btn" onclick="toggleAds()">
                    Reklamları Gizle ✕
                </button>
            </div>

            <%-- ZARA --%>
            <div class="ad-banner ad-zara">
                <div class="ad-label">REKLAM</div>
                <div class="ad-brand">ZARA</div>
                <div class="ad-tagline">Yeni Sezon Koleksiyonu</div>
                <div class="ad-desc">2026 ilkbahar / yaz trendleri şimdi mağazada!</div>
                <a href="https://www.zara.com/tr/" target="_blank" rel="noopener" class="ad-btn">Alışverişe Başla</a>
            </div>

            <%-- LC WAİKİKİ --%>
            <div class="ad-banner ad-lcw">
                <div class="ad-label">REKLAM</div>
                <div class="ad-brand">LC WAİKİKİ</div>
                <div class="ad-tagline">Uygun Fiyat, Şık Tasarım</div>
                <div class="ad-desc">Tüm sezon kıyafetlerde %30'a varan indirim!</div>
                <a href="https://www.lcwaikiki.com/" target="_blank" rel="noopener" class="ad-btn">Fırsatları Gör</a>
            </div>

            <%-- PULL & BEAR --%>
            <div class="ad-banner ad-pb">
                <div class="ad-label">REKLAM</div>
                <div class="ad-brand">PULL&amp;BEAR</div>
                <div class="ad-tagline">Urban &amp; Street Style</div>
                <div class="ad-desc">Genç ruhlar için özgür koleksiyonlar seni bekliyor.</div>
                <a href="https://www.pullandbear.com/tr/" target="_blank" rel="noopener" class="ad-btn">Keşfet</a>
            </div>

        </div>
    </div><%-- /col-lg-3 --%>

</div><%-- /row --%>

<style>
    /* ── Sidebar sarmalayıcı ── */
    .ad-sidebar-inner {
        position: sticky;
        top: 1.5rem;
        display: flex;
        flex-direction: column;
        gap: 1rem;
    }

    /* ── Gizle butonu ── */
    .ad-toggle-wrap { text-align: right; }

    .ad-toggle-btn {
        font-size: .72rem;
        font-weight: 600;
        color: var(--text-secondary);
        background: none;
        border: 1px solid var(--border-color);
        border-radius: 20px;
        padding: .25rem .75rem;
        cursor: pointer;
        transition: all .2s ease;
        letter-spacing: .2px;
    }

    .ad-toggle-btn:hover {
        background: var(--bg-card);
        color: var(--text-primary);
    }

    /* ── Banner ortak ── */
    .ad-banner {
        border-radius: 16px;
        padding: 1.4rem 1.2rem;
        color: #fff;
        display: flex;
        flex-direction: column;
        gap: .45rem;
        box-shadow: 0 6px 24px rgba(0,0,0,.18);
        transition: transform .25s ease, box-shadow .25s ease;
        overflow: hidden;
        position: relative;
    }

    .ad-banner:hover {
        transform: translateY(-3px);
        box-shadow: 0 10px 32px rgba(0,0,0,.26);
    }

    .ad-label {
        font-size: .6rem;
        font-weight: 700;
        letter-spacing: 1.5px;
        opacity: .65;
        text-transform: uppercase;
    }

    .ad-brand {
        font-size: 1.5rem;
        font-weight: 900;
        letter-spacing: -.5px;
        line-height: 1;
    }

    .ad-tagline {
        font-size: .8rem;
        font-weight: 700;
        opacity: .92;
    }

    .ad-desc {
        font-size: .75rem;
        opacity: .80;
        line-height: 1.5;
    }

    .ad-btn {
        display: inline-block;
        margin-top: .4rem;
        padding: .4rem .9rem;
        border-radius: 50px;
        font-size: .75rem;
        font-weight: 700;
        text-decoration: none;
        background: rgba(255,255,255,.22);
        color: #fff;
        border: 1.5px solid rgba(255,255,255,.45);
        transition: all .2s ease;
        width: fit-content;
    }

    .ad-btn:hover {
        background: rgba(255,255,255,.38);
        color: #fff;
        border-color: rgba(255,255,255,.8);
    }

    /* ── Marka renkleri ── */
    .ad-zara { background: linear-gradient(145deg, #111111 0%, #2d2d2d 100%); }
    .ad-lcw  { background: linear-gradient(145deg, #c0392b 0%, #e74c3c 100%); }
    .ad-pb   { background: linear-gradient(145deg, #1a3a2a 0%, #2d6a4f 100%); }

    /* ── Gizli durum ── */
    #adSidebar.ads-hidden .ad-banner { display: none; }

    #adSidebar.ads-hidden .ad-toggle-btn {
        color: var(--accent);
        border-color: var(--accent);
    }
</style>

<script>
    (function () {
        if (localStorage.getItem('adsHidden') === '1') {
            var s = document.getElementById('adSidebar');
            var b = document.getElementById('adToggleBtn');
            if (s) s.classList.add('ads-hidden');
            if (b) b.textContent = 'Reklamları Göster ☰';
        }
    })();

    function toggleAds() {
        var sidebar = document.getElementById('adSidebar');
        var btn = document.getElementById('adToggleBtn');
        var hidden = sidebar.classList.toggle('ads-hidden');
        btn.textContent = hidden ? 'Reklamları Göster ☰' : 'Reklamları Gizle ✕';
        localStorage.setItem('adsHidden', hidden ? '1' : '0');
    }
</script>

</asp:Content>
