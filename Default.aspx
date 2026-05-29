<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WEB_Proje._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<%-- ══════════════════ REKLAM TOGGLE ══════════════════ --%>
<div class="ad-toggle-bar d-none d-lg-flex">
    <button id="adToggleBtn" class="ad-toggle-btn" onclick="toggleAds()">
        Reklamları Gizle ✕
    </button>
</div>

<div class="row gx-3" id="mainLayout">

    <%-- ══════════════════ SOL REKLAM SIDEBAR ══════════════════ --%>
    <div class="col-lg-2 d-none d-lg-block ad-col" id="adSidebarLeft">
        <div class="ad-sidebar-inner">

            <%-- ZARA --%>
            <a href="https://www.zara.com/tr/" target="_blank" rel="noopener" class="ad-banner-link">
                <div class="ad-banner ad-zara">
                    <div class="ad-label">REKLAM</div>
                    <div class="ad-img-wrap">
                        <img src="reklam resimleri/zara.jpg" alt="ZARA" class="ad-img" />
                    </div>
                    <div class="ad-brand">ZARA</div>
                    <div class="ad-tagline">Yeni Sezon Koleksiyonu</div>
                    <div class="ad-desc">2026 ilkbahar/yaz trendleri şimdi mağazalarda! Şıklığı uygun fiyata yakalayın.</div>
                    <span class="ad-btn">Alışverişe Başla →</span>
                </div>
            </a>

            <%-- LC WAİKİKİ --%>
            <a href="https://www.lcwaikiki.com/" target="_blank" rel="noopener" class="ad-banner-link">
                <div class="ad-banner ad-lcw">
                    <div class="ad-label">REKLAM</div>
                    <div class="ad-img-wrap">
                        <img src="reklam resimleri/lcw.jpg" alt="LC Waikiki" class="ad-img" />
                    </div>
                    <div class="ad-brand">LC WAİKİKİ</div>
                    <div class="ad-tagline">Herkes Bi' Şık!</div>
                    <div class="ad-desc">Tüm sezon kıyafetlerde %30'a varan indirim fırsatı! Aile boyu şıklık burada.</div>
                    <span class="ad-btn">Fırsatları Gör →</span>
                </div>
            </a>

        </div>
    </div><%-- /sol sidebar --%>

    <%-- ══════════════════ ANA İÇERİK ══════════════════ --%>
    <div class="col-lg-8" id="mainContentCol">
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
                    <div class="nav-tabs-mobile-scroll">
                    <ul class="nav nav-tabs flex-nowrap" id="defaultTabs" role="tablist">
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
                    </div><%-- /nav-tabs-mobile-scroll --%>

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
    </div><%-- /col-lg-8 --%>

    <%-- ══════════════════ SAĞ REKLAM SIDEBAR ══════════════════ --%>
    <div class="col-lg-2 d-none d-lg-block ad-col" id="adSidebarRight">
        <div class="ad-sidebar-inner">

            <%-- PULL & BEAR --%>
            <a href="https://www.pullandbear.com/tr/" target="_blank" rel="noopener" class="ad-banner-link">
                <div class="ad-banner ad-pb">
                    <div class="ad-label">REKLAM</div>
                    <div class="ad-img-wrap">
                        <img src="reklam resimleri/pulnbear.jpg" alt="Pull&amp;Bear" class="ad-img" />
                    </div>
                    <div class="ad-brand">PULL&amp;BEAR</div>
                    <div class="ad-tagline">Urban &amp; Street Style</div>
                    <div class="ad-desc">%50'ye varan indirimlerle genç ve özgür koleksiyonlar seni bekliyor!</div>
                    <span class="ad-btn">Keşfet →</span>
                </div>
            </a>

            <%-- DEFACTO --%>
            <a href="https://www.defacto.com.tr/" target="_blank" rel="noopener" class="ad-banner-link">
                <div class="ad-banner ad-defacto">
                    <div class="ad-label">REKLAM</div>
                    <div class="ad-img-wrap">
                        <img src="reklam resimleri/defacto.jpg" alt="DeFacto" class="ad-img" />
                    </div>
                    <div class="ad-brand">DeFacto</div>
                    <div class="ad-tagline">Tüm Ürünlerde Fırsat!</div>
                    <div class="ad-desc">Çocuk ve yetişkin koleksiyonlarında 2. ürüne %50 indirim kampanyası!</div>
                    <span class="ad-btn">Hemen İncele →</span>
                </div>
            </a>

        </div>
    </div><%-- /sağ sidebar --%>

</div><%-- /row --%>

<style>
    /* ── Reklam Toggle Bar ── */
    .ad-toggle-bar {
        justify-content: flex-end;
        margin-bottom: .5rem;
        padding-right: .25rem;
    }

    .ad-toggle-btn {
        font-size: .72rem;
        font-weight: 600;
        color: var(--text-secondary);
        background: var(--bg-card);
        border: 1px solid var(--border-color);
        border-radius: 20px;
        padding: .3rem .85rem;
        cursor: pointer;
        transition: all .25s ease;
        letter-spacing: .2px;
        box-shadow: var(--shadow-sm);
    }

    .ad-toggle-btn:hover {
        background: var(--accent);
        color: #fff;
        border-color: var(--accent);
        transform: translateY(-1px);
    }

    /* ── Sidebar sarmalayıcı ── */
    .ad-sidebar-inner {
        position: sticky;
        top: 1.5rem;
        display: flex;
        flex-direction: column;
        gap: 1rem;
    }

    /* ── Banner link sarmalayıcı ── */
    .ad-banner-link {
        text-decoration: none;
        color: inherit;
        display: block;
    }

    /* ── Banner ortak ── */
    .ad-banner {
        border-radius: 16px;
        padding: 1rem .9rem;
        color: #fff;
        display: flex;
        flex-direction: column;
        gap: .35rem;
        box-shadow: 0 6px 24px rgba(0,0,0,.18);
        transition: transform .3s cubic-bezier(.4,0,.2,1), box-shadow .3s ease;
        overflow: hidden;
        position: relative;
    }

    .ad-banner:hover {
        transform: translateY(-4px) scale(1.02);
        box-shadow: 0 12px 36px rgba(0,0,0,.3);
    }

    /* ── Reklam resmi ── */
    .ad-img-wrap {
        width: 100%;
        border-radius: 10px;
        overflow: hidden;
        margin: .25rem 0;
        box-shadow: 0 2px 12px rgba(0,0,0,.2);
        position: relative;
    }

    .ad-img-wrap::after {
        content: '';
        position: absolute;
        inset: 0;
        border-radius: 10px;
        border: 1.5px solid rgba(255,255,255,.15);
        pointer-events: none;
    }

    .ad-img {
        width: 100%;
        height: 140px;
        object-fit: cover;
        display: block;
        transition: transform .4s ease;
    }

    .ad-banner:hover .ad-img {
        transform: scale(1.08);
    }

    .ad-label {
        font-size: .55rem;
        font-weight: 700;
        letter-spacing: 1.8px;
        opacity: .6;
        text-transform: uppercase;
    }

    .ad-brand {
        font-size: 1.15rem;
        font-weight: 900;
        letter-spacing: -.3px;
        line-height: 1;
    }

    .ad-tagline {
        font-size: .72rem;
        font-weight: 700;
        opacity: .92;
    }

    .ad-desc {
        font-size: .68rem;
        opacity: .78;
        line-height: 1.45;
    }

    .ad-btn {
        display: inline-block;
        margin-top: .3rem;
        padding: .35rem .75rem;
        border-radius: 50px;
        font-size: .68rem;
        font-weight: 700;
        text-decoration: none;
        background: rgba(255,255,255,.2);
        color: #fff;
        border: 1.5px solid rgba(255,255,255,.4);
        transition: all .25s ease;
        width: fit-content;
        backdrop-filter: blur(4px);
    }

    .ad-banner:hover .ad-btn {
        background: rgba(255,255,255,.35);
        border-color: rgba(255,255,255,.75);
    }

    /* ── Marka renkleri ── */
    .ad-zara    { background: linear-gradient(155deg, #0a0a0a 0%, #2c2c2c 50%, #1a1a1a 100%); }
    .ad-lcw     { background: linear-gradient(155deg, #1a6b8a 0%, #2980b9 50%, #1a6b8a 100%); }
    .ad-pb      { background: linear-gradient(155deg, #c0392b 0%, #e74c3c 50%, #c0392b 100%); }
    .ad-defacto { background: linear-gradient(155deg, #e67e22 0%, #f39c12 50%, #e67e22 100%); }

    /* ── Gizli durum — reklamlar gizlenince orta alan genişler ── */
    .ads-hidden .ad-col { display: none !important; }
    .ads-hidden #mainContentCol {
        flex: 0 0 100% !important;
        max-width: 100% !important;
    }

    .ads-hidden .ad-toggle-btn {
        color: var(--accent);
        border-color: var(--accent);
        background: transparent;
    }

    /* ── Responsive ── */
    @media (min-width: 992px) and (max-width: 1399px) {
        .ad-img { height: 110px; }
        .ad-brand { font-size: 1rem; }
        .ad-desc { font-size: .64rem; }
    }

    @media (min-width: 1400px) {
        .ad-img { height: 160px; }
    }
</style>

<script>
    (function () {
        var layout = document.getElementById('mainLayout');
        if (localStorage.getItem('adsHidden') === '1') {
            if (layout) layout.classList.add('ads-hidden');
            var b = document.getElementById('adToggleBtn');
            if (b) b.textContent = 'Reklamları Göster ☰';
        }
    })();

    function toggleAds() {
        var layout = document.getElementById('mainLayout');
        var btn = document.getElementById('adToggleBtn');
        var hidden = layout.classList.toggle('ads-hidden');
        btn.textContent = hidden ? 'Reklamları Göster ☰' : 'Reklamları Gizle ✕';
        localStorage.setItem('adsHidden', hidden ? '1' : '0');
    }
</script>

</asp:Content>

