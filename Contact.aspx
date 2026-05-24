<%@ Page Title="Stok Hareketleri" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="WEB_Proje.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <div class="row mb-4">
            <div class="col-12">
                <h2 class="h3">Stok Hareketleri &amp; Alarmlar</h2>
                <p class="text-muted">Son stok giriş/çıkış hareketlerini ve kritik stok alarmlarını görüntüleyin.</p>
            </div>
        </div>

        <%-- Tarih Filtresi --%>
        <div class="card mb-4">
            <div class="card-body">
                <div class="row g-3 align-items-end">
                    <div class="col-md-3">
                        <label class="form-label">Başlangıç Tarihi</label>
                        <asp:TextBox ID="txtBaslangic" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <label class="form-label">Bitiş Tarihi</label>
                        <asp:TextBox ID="txtBitis" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <label class="form-label">Hareket Tipi</label>
                        <asp:DropDownList ID="ddlHareketTipi" runat="server" CssClass="form-select">
                            <asp:ListItem Value="" Text="-- Tümü --" />
                            <asp:ListItem Value="Giris" Text="Giriş" />
                            <asp:ListItem Value="Cikis" Text="Çıkış" />
                            <asp:ListItem Value="Sayim" Text="Sayım" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Button ID="btnHareketFiltrele" runat="server" Text="Filtrele" CssClass="btn btn-primary" OnClick="btnHareketFiltrele_Click" />
                    </div>
                </div>
            </div>
        </div>

        <%-- Stok Hareketleri --%>
        <div class="card mb-4">
            <div class="card-header d-flex justify-content-between align-items-center">
                <h5 class="mb-0">Stok Hareketleri</h5>
                <asp:Label ID="lblHareketSonuc" runat="server" CssClass="text-muted small"></asp:Label>
            </div>
            <div class="card-body table-responsive p-0">
                <asp:GridView ID="gvHareketler" runat="server"
                    CssClass="table table-hover align-middle mb-0"
                    AutoGenerateColumns="False"
                    GridLines="None"
                    EmptyDataText="Gösterilecek hareket bulunamadı.">
                    <Columns>
                        <asp:BoundField DataField="HareketID"   HeaderText="No" />
                        <asp:BoundField DataField="UrunAdi"     HeaderText="Ürün" />
                        <asp:BoundField DataField="HareketTipi" HeaderText="Tip" />
                        <asp:BoundField DataField="Miktar"      HeaderText="Miktar" />
                        <asp:BoundField DataField="Tarih"       HeaderText="Tarih" DataFormatString="{0:dd.MM.yyyy HH:mm}" />
                        <asp:BoundField DataField="Aciklama"    HeaderText="Açıklama" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <%-- Stok Alarmları --%>
        <div class="card">
            <div class="card-header">
                <h5 class="mb-0">Aktif Stok Alarmları</h5>
            </div>
            <div class="card-body table-responsive p-0">
                <asp:GridView ID="gvAlarmlar" runat="server"
                    CssClass="table table-hover align-middle mb-0"
                    AutoGenerateColumns="False"
                    GridLines="None"
                    EmptyDataText="Aktif alarm bulunmuyor.">
                    <Columns>
                        <asp:BoundField DataField="AlarmID"          HeaderText="No" />
                        <asp:BoundField DataField="UrunAdi"          HeaderText="Ürün" />
                        <asp:BoundField DataField="Miktar"           HeaderText="Stok" />
                        <asp:BoundField DataField="MinStokEsigi"     HeaderText="Min. Eşik" />
                        <asp:BoundField DataField="TetiklendigiTarih" HeaderText="Alarm Tarihi" DataFormatString="{0:dd.MM.yyyy HH:mm}" />
                        <asp:TemplateField HeaderText="E-posta">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("EpostaGonderildi"))
                                    ? "<span class=\"badge bg-success\">Gönderildi</span>"
                                    : "<span class=\"badge bg-secondary\">Bekliyor</span>" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </main>
</asp:Content>
