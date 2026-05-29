<%@ Page Title="Ürünler" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="WEB_Proje.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <div class="row mb-4">
            <div class="col-12">
                <h2 class="h3">Ürün Yönetimi</h2>
                <p class="text-muted">Tüm ürünleri görüntüleyin, kategori ve stok durumuna göre filtreleyin.</p>
            </div>
        </div>

        <%-- Filtre Alanı --%>
        <div class="card mb-4">
            <div class="card-body">
                <div class="row g-3 align-items-end">
                    <div class="col-md-3">
                        <label class="form-label">Kategori</label>
                        <asp:DropDownList ID="ddlKategori" runat="server" CssClass="form-select">
                            <asp:ListItem Value="" Text="-- Tüm Kategoriler --" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-4">
                        <label class="form-label">Ürün Adı</label>
                        <asp:TextBox ID="txtUrunAdiFiltre" runat="server" CssClass="form-control" placeholder="Ürün adında ara..."></asp:TextBox>
                    </div>
                    <div class="col-md-2">
                        <label class="form-label">Stok Durumu</label>
                        <asp:DropDownList ID="ddlStokDurum" runat="server" CssClass="form-select">
                            <asp:ListItem Value="" Text="-- Tümü --" />
                            <asp:ListItem Value="kritik" Text="Kritik / Az" />
                            <asp:ListItem Value="yeterli" Text="Yeterli" />
                            <asp:ListItem Value="tukendi" Text="Tükendi" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3 d-flex gap-2">
                        <asp:Button ID="btnFiltrele" runat="server" Text="Filtrele" CssClass="btn btn-primary" OnClick="btnFiltrele_Click" />
                        <asp:Button ID="btnTemizle" runat="server" Text="Temizle" CssClass="btn btn-outline-secondary" OnClick="btnTemizle_Click" />
                    </div>
                </div>
            </div>
        </div>

        <%-- Sonuç Bilgisi --%>
        <div class="d-flex justify-content-between align-items-center mb-2">
            <asp:Label ID="lblSonucBilgi" runat="server" CssClass="text-muted small"></asp:Label>
        </div>

        <%-- Ürün Tablosu --%>
        <div class="card">
            <div class="card-body table-responsive p-0">
                <asp:GridView ID="gvUrunler" runat="server"
                    CssClass="table table-hover align-middle mb-0"
                    AutoGenerateColumns="False"
                    GridLines="None"
                    AllowPaging="True"
                    PageSize="20"
                    OnPageIndexChanging="gvUrunler_PageIndexChanging"
                    EmptyDataText="Gösterilecek ürün bulunamadı.">
                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&laquo;" LastPageText="&raquo;" PageButtonCount="7" />
                    <PagerStyle CssClass="gv-pager" HorizontalAlign="Center" />
                    <Columns>
                        <asp:BoundField DataField="UrunID"  HeaderText="No" />
                        <asp:BoundField DataField="Barkod"  HeaderText="Barkod" />
                        <asp:BoundField DataField="UrunAdi" HeaderText="Ürün Adı" />
                        <asp:BoundField DataField="Kategori" HeaderText="Kategori" />
                        <asp:BoundField DataField="Renk"    HeaderText="Renk" />
                        <asp:BoundField DataField="Beden"   HeaderText="Beden" />
                        <asp:BoundField DataField="Fiyat"   HeaderText="Fiyat (₺)" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Miktar"  HeaderText="Stok" />
                        <asp:BoundField DataField="MinStokEsigi" HeaderText="Min. Eşik" />
                        <asp:TemplateField HeaderText="Durum">
                            <ItemTemplate>
                                <%# GetStokDurumu(Convert.ToInt32(Eval("Miktar")), Convert.ToInt32(Eval("MinStokEsigi"))) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Aktif">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("Aktif"))
                                    ? "<span class=\"badge bg-success\">Aktif</span>"
                                    : "<span class=\"badge bg-secondary\">Pasif</span>" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </main>
</asp:Content>
