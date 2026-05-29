<%@ Page Title="Stok İşlemleri" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StokIslemleri.aspx.cs" Inherits="WEB_Proje.StokIslemleri" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <asp:HiddenField ID="hfActiveTab" runat="server" Value="#tabEkle" />

    <main>
        <div class="row mb-3">
            <div class="col-12">
                <h2 class="h3">Stok İşlemleri</h2>
                <p class="text-muted">Yeni ürün ekleyin veya mevcut ürünlerin stok ve özelliklerini güncelleyin.</p>
            </div>
        </div>

        <div class="nav-tabs-mobile-scroll">
        <ul class="nav nav-tabs mb-4 flex-nowrap" role="tablist">
            <li class="nav-item" id="liTabEkle" runat="server">
                <button class="nav-link active" data-bs-toggle="tab" data-bs-target="#tabEkle" type="button" role="tab">
                    Yeni Ürün Ekle
                </button>
            </li>
            <li class="nav-item" id="liTabGuncelle" runat="server">
                <button class="nav-link" data-bs-toggle="tab" data-bs-target="#tabGuncelle" type="button" role="tab">
                    Ürün Güncelle / Sil
                </button>
            </li>
            <li class="nav-item" id="liTabGiris" runat="server">
                <button class="nav-link" data-bs-toggle="tab" data-bs-target="#tabGiris" type="button" role="tab">
                    Stok Girişi
                </button>
            </li>
            <li class="nav-item" id="liTabCikis" runat="server">
                <button class="nav-link" data-bs-toggle="tab" data-bs-target="#tabCikis" type="button" role="tab">
                    Stok Çıkışı / Satış
                </button>
            </li>
            <li class="nav-item" id="liTabUrunler" runat="server">
                <button class="nav-link" data-bs-toggle="tab" data-bs-target="#tabUrunler" type="button" role="tab">
                    Ürün Listesi
                </button>
            </li>
            <li class="nav-item" id="liTabSatislar" runat="server">
                <button class="nav-link" data-bs-toggle="tab" data-bs-target="#tabSatislar" type="button" role="tab">
                    Satışlar
                </button>
            </li>
            <li class="nav-item" id="liTabExcel" runat="server">
                <button class="nav-link" data-bs-toggle="tab" data-bs-target="#tabExcel" type="button" role="tab">
                    📅 Excel İçe Aktar
                </button>
            </li>
        </ul>
        </div><%-- /nav-tabs-mobile-scroll --%>

        <div class="tab-content">

            <%-- ===== TAB 1: YENİ ÜRÜN EKLE ===== --%>
            <div class="tab-pane fade show active" id="tabEkle" role="tabpanel">
                <div class="card">
                    <div class="card-header"><h5 class="mb-0">Yeni Ürün Ekle</h5></div>
                    <div class="card-body">
                        <asp:Label ID="lblEkleSonuc" runat="server" CssClass="mb-3 d-block"></asp:Label>
                        <div class="row g-3">
                            <div class="col-md-6">
                                <label class="form-label">Ürün Adı <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtAd" runat="server" CssClass="form-control" placeholder="Ürün adını girin"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label">Kategori <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlKategoriEkle" runat="server" CssClass="form-select"></asp:DropDownList>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label">Barkod</label>
                                <asp:TextBox ID="txtBarkodEkle" runat="server" CssClass="form-control" placeholder="Barkod numarası"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label">Renk</label>
                                <asp:TextBox ID="txtRenkEkle" runat="server" CssClass="form-control" placeholder="Örn: Kırmızı"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label">Beden</label>
                                <asp:TextBox ID="txtBedenEkle" runat="server" CssClass="form-control" placeholder="Örn: M, L, XL"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label">Fiyat (₺)</label>
                                <asp:TextBox ID="txtFiyatEkle" runat="server" CssClass="form-control" placeholder="0.00"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label">Min. Stok Eşiği</label>
                                <asp:TextBox ID="txtMinStokEkle" runat="server" CssClass="form-control" placeholder="Örn: 5" Text="5"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label">Başlangıç Stok Miktarı</label>
                                <asp:TextBox ID="txtBaslangicStok" runat="server" CssClass="form-control" placeholder="0" Text="0"></asp:TextBox>
                            </div>
                            <div class="col-md-8">
                                <label class="form-label">Görsel URL</label>
                                <asp:TextBox ID="txtGorselURL" runat="server" CssClass="form-control" placeholder="https://..."></asp:TextBox>
                            </div>
                            <div class="col-md-4 d-flex align-items-end pb-2">
                                <div class="form-check">
                                    <asp:CheckBox ID="chkAktifEkle" runat="server" CssClass="form-check-input" Checked="true" />
                                    <label class="form-check-label ms-1">Aktif</label>
                                </div>
                            </div>
                        </div>
                        <hr />
                        <asp:Button ID="btnEkle" runat="server" Text="Ürünü Kaydet" CssClass="btn btn-success" OnClick="btnEkle_Click" />
                    </div>
                </div>
            </div>

            <%-- ===== TAB 2: STOK / ÜRÜN GÜNCELLE ===== --%>
            <div class="tab-pane fade" id="tabGuncelle" role="tabpanel">
                <div class="card mb-3">
                    <div class="card-header"><h5 class="mb-0">Ürünü Getir</h5></div>
                    <div class="card-body">
                        <div class="row g-3 align-items-end">
                            <div class="col-md-5">
                                <label class="form-label">Ürün No veya Barkod</label>
                                <asp:TextBox ID="txtGuncelleArama" runat="server" CssClass="form-control" placeholder="Örn: 1001 veya barkod"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <asp:Button ID="btnGetir" runat="server" Text="Getir" CssClass="btn btn-primary" OnClick="btnGetir_Click" />
                            </div>
                        </div>
                        <asp:Label ID="lblGetirHata" runat="server" CssClass="text-danger mt-2 d-block"></asp:Label>
                    </div>
                </div>

                <asp:Panel ID="pnlGuncelleForm" runat="server" Visible="false">
                    <asp:HiddenField ID="hfUrunID" runat="server" />
                    <div class="card">
                        <div class="card-header"><h5 class="mb-0">Ürün Bilgilerini Güncelle</h5></div>
                        <div class="card-body">
                            <asp:Label ID="lblGuncelleSonuc" runat="server" CssClass="mb-3 d-block"></asp:Label>
                            <div class="row g-3">
                                <div class="col-md-6">
                                    <label class="form-label">Ürün Adı <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtAdG" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Kategori</label>
                                    <asp:DropDownList ID="ddlKategoriG" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Barkod</label>
                                    <asp:TextBox ID="txtBarkodG" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Renk</label>
                                    <asp:TextBox ID="txtRenkG" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Beden</label>
                                    <asp:TextBox ID="txtBedenG" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Fiyat (₺)</label>
                                    <asp:TextBox ID="txtFiyatG" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Min. Stok Eşiği</label>
                                    <asp:TextBox ID="txtMinStokG" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label fw-bold text-primary">Stok Miktarı</label>
                                    <asp:TextBox ID="txtStokMiktar" runat="server" CssClass="form-control border-primary"></asp:TextBox>
                                    <div class="form-text">Değiştirirseniz "Sayım" hareketi oluşturulur.</div>
                                </div>
                                <div class="col-md-8">
                                    <label class="form-label">Görsel URL</label>
                                    <asp:TextBox ID="txtGorselURLG" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-md-4 d-flex align-items-end pb-2">
                                    <div class="form-check">
                                        <asp:CheckBox ID="chkAktifG" runat="server" CssClass="form-check-input" />
                                        <label class="form-check-label ms-1">Aktif</label>
                                    </div>
                                </div>
                            </div>
                            <hr />
                            <asp:Button ID="btnGuncelle" runat="server" Text="Değişiklikleri Kaydet" CssClass="btn btn-warning" OnClick="btnGuncelle_Click" />
                            <asp:Button ID="btnSil" runat="server" Text="Ürünü Sil" CssClass="btn btn-danger ms-2"
                                OnClick="btnSil_Click"
                                OnClientClick="return confirm('Bu ürünü silmek istediğinizden emin misiniz? Tüm stok ve hareket kayıtları da silinecek!');" />
                        </div>
                    </div>
                </asp:Panel>
            </div>

            <%-- ===== TAB 3: STOK GİRİŞİ ===== --%>
            <div class="tab-pane fade" id="tabGiris" role="tabpanel">
                <div class="card">
                    <div class="card-header"><h5 class="mb-0">Stok Girişi &mdash; Depoya Ürün Geldi</h5></div>
                    <div class="card-body">
                        <asp:Label ID="lblGirisSonuc" runat="server" CssClass="mb-3 d-block"></asp:Label>
                        <div class="row g-3">
                            <div class="col-md-6">
                                <label class="form-label">Ürün <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlGirisUrun" runat="server" CssClass="form-select"></asp:DropDownList>
                            </div>
                            <div class="col-md-3">
                                <label class="form-label">Giriş Miktarı <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtGirisMiktar" runat="server" CssClass="form-control" placeholder="Adet" Text="1"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <label class="form-label">&nbsp;</label>
                                <div class="p-2 rounded" style="background:rgba(16,185,129,.1);">
                                    <small class="text-muted d-block">Mevcut Stok</small>
                                    <asp:Label ID="lblGirisMevcutStok" runat="server" CssClass="fw-bold fs-5 text-success" Text="-"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-9">
                                <label class="form-label">Açıklama</label>
                                <asp:TextBox ID="txtGirisAciklama" runat="server" CssClass="form-control" placeholder="Örn: Tedarikçi teslimatı"></asp:TextBox>
                            </div>
                        </div>
                        <hr />
                        <asp:Button ID="btnGirisKaydet" runat="server" Text="Stok Girişi Kaydet" CssClass="btn btn-success" OnClick="btnGirisKaydet_Click" />
                    </div>
                </div>
            </div>

            <%-- ===== TAB 4: STOK ÇIKIŞI / SATIŞ ===== --%>
            <div class="tab-pane fade" id="tabCikis" role="tabpanel">
                <div class="card">
                    <div class="card-header"><h5 class="mb-0">Stok Çıkışı / Satış</h5></div>
                    <div class="card-body">
                        <asp:Label ID="lblCikisSonuc" runat="server" CssClass="mb-3 d-block"></asp:Label>
                        <div class="row g-3">
                            <div class="col-md-6">
                                <label class="form-label">Ürün <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlCikisUrun" runat="server" CssClass="form-select"></asp:DropDownList>
                            </div>
                            <div class="col-md-3">
                                <label class="form-label">Çıkış Miktarı <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtCikisMiktar" runat="server" CssClass="form-control" placeholder="Adet" Text="1"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <label class="form-label">&nbsp;</label>
                                <div class="p-2 rounded" style="background:rgba(239,68,68,.08);">
                                    <small class="text-muted d-block">Mevcut Stok</small>
                                    <asp:Label ID="lblCikisMevcutStok" runat="server" CssClass="fw-bold fs-5 text-danger" Text="-"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label">Birim Fiyat (₺)</label>
                                <asp:TextBox ID="txtCikisBirimFiyat" runat="server" CssClass="form-control" placeholder="0.00"></asp:TextBox>
                                <div class="form-text">Satışlar tablosuna kaydedilir.</div>
                            </div>
                            <div class="col-md-8">
                                <label class="form-label">Açıklama</label>
                                <asp:TextBox ID="txtCikisAciklama" runat="server" CssClass="form-control" placeholder="Örn: Kasa satışı"></asp:TextBox>
                            </div>
                        </div>
                        <hr />
                        <asp:Button ID="btnCikisKaydet" runat="server" Text="Satış / Çıkışı Kaydet" CssClass="btn btn-danger" OnClick="btnCikisKaydet_Click" />
                    </div>
                </div>
            </div>

            <%-- ===== TAB 5: ÜRÜN LİSTESİ ===== --%>
            <div class="tab-pane fade" id="tabUrunler" role="tabpanel">
                <div class="card">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <h5 class="mb-0">Tüm Ürünler</h5>
                        <asp:Label ID="lblUrunListeSonuc" runat="server" CssClass="text-muted small"></asp:Label>
                    </div>
                    <div class="card-body table-responsive">
                        <asp:GridView ID="gvUrunler" runat="server"
                            CssClass="table table-hover align-middle mb-0"
                            AutoGenerateColumns="False"
                            GridLines="None"
                            AllowPaging="True"
                            PageSize="20"
                            OnPageIndexChanging="gvUrunler_PageIndexChanging"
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
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <%-- ===== TAB 6: SATIŞLAR ===== --%>
            <div class="tab-pane fade" id="tabSatislar" role="tabpanel">

                <%-- Excel Satış Aktarımı --%>
                <div class="card mb-3">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <h5 class="mb-0">&#128229; Excel ile Satış Aktar</h5>
                        <asp:Button ID="btnSatisSablon" runat="server" Text="Sablon Indir (.csv)"
                            CssClass="btn btn-outline-secondary btn-sm"
                            OnClick="btnSatisSablon_Click" CausesValidation="false" />
                    </div>
                    <div class="card-body">
                        <div class="alert alert-info py-2 small mb-3">
                            Kolon sırası: <code>Barkod | Miktar | BirimFiyat | Tarih (GG.AA.YYYY, boş=bugün)</code>
                        </div>
                        <div class="row g-3 align-items-end mb-3">
                            <div class="col-md-8">
                                <label class="form-label">Excel Dosyası (.xlsx)</label>
                                <asp:FileUpload ID="fuSatisExcel" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-4">
                                <asp:Button ID="btnSatisImport" runat="server" Text="Ice Aktar"
                                    CssClass="btn btn-success w-100"
                                    OnClick="btnSatisImport_Click" CausesValidation="false" />
                            </div>
                        </div>
                        <asp:Label ID="lblSatisImportSonuc" runat="server" CssClass="mb-3 d-block"></asp:Label>
                        <div class="table-responsive">
                        <asp:GridView ID="gvSatisImportHatalar" runat="server"
                            CssClass="table table-sm table-warning align-middle mb-0"
                            AutoGenerateColumns="False"
                            GridLines="None"
                            Visible="false">
                            <Columns>
                                <asp:BoundField DataField="Satir" HeaderText="Satır" ItemStyle-Width="60px" />
                                <asp:BoundField DataField="Mesaj" HeaderText="Uyarı / Hata" />
                            </Columns>
                        </asp:GridView>
                        </div><%-- /table-responsive --%>
                    </div><%-- /card-body --%>
                </div><%-- /card --%>

                <%-- Satış Listesi --%>
                <div class="card">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <h5 class="mb-0">Satış Kayıtları</h5>
                        <asp:Label ID="lblSatisSonuc" runat="server" CssClass="text-muted small"></asp:Label>
                    </div>
                    <div class="card-body table-responsive">
                        <asp:GridView ID="gvSatislar" runat="server"
                            CssClass="table table-hover align-middle mb-0"
                            AutoGenerateColumns="False"
                            GridLines="None"
                            AllowPaging="True"
                            PageSize="20"
                            OnPageIndexChanging="gvSatislar_PageIndexChanging"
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
                                <asp:BoundField DataField="Tutar"      HeaderText="Tutar (₺)" DataFormatString="{0:N2}" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <%-- ===== TAB 7: EXCEL İÇE AKTAR ===== --%>
            <div class="tab-pane fade" id="tabExcel" role="tabpanel">
                <div class="card">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <h5 class="mb-0">Excel ile Toplu Ürün Aktar</h5>
                        <asp:Button ID="btnSablonIndir" runat="server" Text="📅 Şablon İndir (.csv)"
                            CssClass="btn btn-outline-secondary btn-sm"
                            OnClick="btnSablonIndir_Click" CausesValidation="false" />
                    </div>
                    <div class="card-body">
                        <div class="alert alert-info py-2 small mb-3">
                            İlk satır <strong>başlık satırı</strong> olmalıdır.
                            Kolon sırası: <code>Ad | Barkod | Kategori | Renk | Beden | Fiyat | MinStokEsigi | BaslangicStok | GorselURL | Aktif</code>
                        </div>
                        <div class="row g-3 align-items-end mb-4">
                            <div class="col-md-8">
                                <label class="form-label">Excel Dosyası (.xlsx)</label>
                                <asp:FileUpload ID="fuExcel" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-4">
                                <asp:Button ID="btnImport" runat="server" Text="İçe Aktar"
                                    CssClass="btn btn-primary w-100"
                                    OnClick="btnImport_Click" CausesValidation="false" />
                            </div>
                        </div>
                        <asp:Label ID="lblImportSonuc" runat="server" CssClass="mb-3 d-block"></asp:Label>
                        <asp:GridView ID="gvImportHatalar" runat="server"
                            CssClass="table table-sm table-warning align-middle mb-0"
                            AutoGenerateColumns="False"
                            GridLines="None"
                            Visible="false">
                            <Columns>
                                <asp:BoundField DataField="Satir" HeaderText="Satır" ItemStyle-Width="60px" />
                                <asp:BoundField DataField="Mesaj" HeaderText="Uyarı / Hata" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <%-- Kategori Yönetimi --%>
                <div class="card mt-3">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <h5 class="mb-0">🗂️ Kategori Yönetimi</h5>
                        <small class="text-muted">Türkçe karakter farkından oluşan duplicate kategorileri birleştirir</small>
                    </div>
                    <div class="card-body">
                        <p class="text-muted small mb-3">
                            Örneğin <strong>"İç Giyim"</strong> ile <strong>"Ic Giyim"</strong> aynı kategori sayılır.
                            Düşük ID'li kayıt korunur, diğerleri ona birleştirilir.
                        </p>
                        <asp:Button ID="btnKategoriTemizle" runat="server"
                            Text="🔄 Duplicate Kategorileri Temizle"
                            CssClass="btn btn-warning"
                            OnClick="btnKategoriTemizle_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

        </div><%-- tab-content --%>
    </main>

    <script>
        window.addEventListener('DOMContentLoaded', function () {
            var hf = document.getElementById('<%= hfActiveTab.ClientID %>');
            if (hf && hf.value && hf.value !== '#tabEkle') {
                var tabEl = document.querySelector('[data-bs-target="' + hf.value + '"]');
                if (tabEl) new bootstrap.Tab(tabEl).show();
            }
            document.querySelectorAll('[data-bs-toggle="tab"]').forEach(function (el) {
                el.addEventListener('shown.bs.tab', function (e) {
                    document.getElementById('<%= hfActiveTab.ClientID %>').value =
                        e.target.getAttribute('data-bs-target');
                });
            });
        });
    </script>

</asp:Content>
