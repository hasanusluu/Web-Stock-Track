<%@ Page Title="Raporlar" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="WEB_Proje.Reports" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
<main>

    <%-- Başlık --%>
    <div class="row mb-4">
        <div class="col-12">
            <h2 class="h3">Raporlar</h2>
            <p class="text-muted">Stok ve satış verilerini grafiklerle inceleyin, Excel raporu indirin.</p>
        </div>
    </div>

    <%-- Satır 1: Pasta + Halka Grafik --%>
    <div class="row g-4 mb-4">
        <div class="col-md-6">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-header fw-semibold">Kategori Bazlı Stok Dağılımı</div>
                <div class="card-body d-flex align-items-center justify-content-center" style="min-height:320px;">
                    <canvas id="chartKategori"></canvas>
                </div>
            </div>
        </div>
        <div class="col-md-6">
            <div class="card border-0 shadow-sm h-100">
                <div class="card-header fw-semibold">Stok Durum Dağılımı</div>
                <div class="card-body d-flex align-items-center justify-content-center" style="min-height:320px;">
                    <canvas id="chartStokDurum"></canvas>
                </div>
            </div>
        </div>
    </div>

    <%-- Satır 2: Yatay Bar --%>
    <div class="row g-4 mb-4">
        <div class="col-12">
            <div class="card border-0 shadow-sm">
                <div class="card-header fw-semibold">En Çok Satılan 10 Ürün</div>
                <div class="card-body" style="min-height:340px;">
                    <canvas id="chartTopSatis"></canvas>
                </div>
            </div>
        </div>
    </div>

    <%-- Satır 3: Çizgi Grafik --%>
    <div class="row g-4 mb-4">
        <div class="col-12">
            <div class="card border-0 shadow-sm">
                <div class="card-header fw-semibold">Son 6 Ay Satış Trendi (Ciro)</div>
                <div class="card-body" style="min-height:300px;">
                    <canvas id="chartAylikSatis"></canvas>
                </div>
            </div>
        </div>
    </div>


</main>

<%-- Chart.js CDN --%>
<script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.0/dist/chart.umd.min.js"></script>
<script>
(function () {
    'use strict';

    // Sunucudan gelen JSON verileri
    var kategoriData  = <%=KategoriStokJson%>;
    var stokDurumData = <%=StokDurumJson%>;
    var topSatisData  = <%=TopSatisJson%>;
    var aylikData     = <%=AylikSatisJson%>;

    // Renk paleti
    var palette = ['#4f46e5','#10b981','#f59e0b','#ef4444','#8b5cf6','#06b6d4','#ec4899','#84cc16','#f97316','#6366f1'];

    // Dark mode desteği
    var isDark = document.documentElement.getAttribute('data-theme') === 'dark';
    var gridColor  = isDark ? 'rgba(255,255,255,0.1)' : 'rgba(0,0,0,0.08)';
    var labelColor = isDark ? '#e2e8f0' : '#334155';

    Chart.defaults.color = labelColor;
    Chart.defaults.borderColor = gridColor;

    // 1. Kategori Pasta Grafiği
    new Chart(document.getElementById('chartKategori'), {
        type: 'pie',
        data: {
            labels: kategoriData.labels,
            datasets: [{ data: kategoriData.data, backgroundColor: palette, borderWidth: 2 }]
        },
        options: { responsive: true, plugins: { legend: { position: 'bottom' } } }
    });

    // 2. Stok Durum Halka Grafiği
    new Chart(document.getElementById('chartStokDurum'), {
        type: 'doughnut',
        data: {
            labels: stokDurumData.labels,
            datasets: [{ data: stokDurumData.data, backgroundColor: ['#ef4444','#f97316','#f59e0b','#10b981'], borderWidth: 2 }]
        },
        options: { responsive: true, plugins: { legend: { position: 'bottom' } } }
    });

    // 3. En Çok Satılan (Yatay Bar)
    new Chart(document.getElementById('chartTopSatis'), {
        type: 'bar',
        data: {
            labels: topSatisData.labels,
            datasets: [{
                label: 'Satış Adedi',
                data: topSatisData.data,
                backgroundColor: '#4f46e5',
                borderRadius: 4
            }]
        },
        options: {
            indexAxis: 'y',
            responsive: true,
            plugins: { legend: { display: false } },
            scales: { x: { beginAtZero: true, grid: { color: gridColor } }, y: { grid: { display: false } } }
        }
    });

    // 4. Aylık Satış Trendi (Çizgi)
    new Chart(document.getElementById('chartAylikSatis'), {
        type: 'line',
        data: {
            labels: aylikData.labels,
            datasets: [{
                label: 'Ciro (₺)',
                data: aylikData.data,
                borderColor: '#10b981',
                backgroundColor: 'rgba(16,185,129,0.12)',
                tension: 0.4,
                fill: true,
                pointBackgroundColor: '#10b981',
                pointRadius: 5
            }]
        },
        options: {
            responsive: true,
            plugins: { legend: { display: false } },
            scales: {
                x: { grid: { color: gridColor } },
                y: { beginAtZero: true, grid: { color: gridColor } }
            }
        }
    });
})();
</script>

</asp:Content>
