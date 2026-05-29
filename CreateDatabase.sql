-- ============================================================
-- StokTakip Veritabanı Oluşturma Scripti
-- Web-Stock-Track (WEB-Proje) — Mağaza Stok Takip Sistemi
-- ============================================================

-- Veritabanını oluştur
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'StokTakip')
BEGIN
    CREATE DATABASE [StokTakip];
END
GO

USE [StokTakip];
GO

-- ============================================================
-- 1. Kategoriler
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Kategoriler')
BEGIN
    CREATE TABLE [dbo].[Kategoriler] (
        [KategoriID]  INT            IDENTITY(1,1) PRIMARY KEY,
        [Ad]          NVARCHAR(100)  NOT NULL,
        [Aciklama]    NVARCHAR(500)  NULL
    );
END
GO

-- ============================================================
-- 2. Urunler
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Urunler')
BEGIN
    CREATE TABLE [dbo].[Urunler] (
        [UrunID]       INT            IDENTITY(1,1) PRIMARY KEY,
        [KategoriID]   INT            NOT NULL,
        [Ad]           NVARCHAR(200)  NOT NULL,
        [Barkod]       NVARCHAR(50)   NULL,
        [Renk]         NVARCHAR(50)   NULL,
        [Beden]        NVARCHAR(20)   NULL,
        [Fiyat]        DECIMAL(18,2)  NOT NULL DEFAULT 0,
        [MinStokEsigi] INT            NOT NULL DEFAULT 5,
        [GorselURL]    NVARCHAR(500)  NULL,
        [Aktif]        BIT            NOT NULL DEFAULT 1,
        CONSTRAINT [FK_Urunler_Kategoriler] FOREIGN KEY ([KategoriID])
            REFERENCES [dbo].[Kategoriler] ([KategoriID])
    );
END
GO

-- ============================================================
-- 3. Stok
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Stok')
BEGIN
    CREATE TABLE [dbo].[Stok] (
        [StokID]          INT       IDENTITY(1,1) PRIMARY KEY,
        [UrunID]          INT       NOT NULL,
        [Miktar]          INT       NOT NULL DEFAULT 0,
        [SonGuncelleme]   DATETIME  NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [FK_Stok_Urunler] FOREIGN KEY ([UrunID])
            REFERENCES [dbo].[Urunler] ([UrunID])
    );
END
GO

-- ============================================================
-- 4. StokHareketleri
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StokHareketleri')
BEGIN
    CREATE TABLE [dbo].[StokHareketleri] (
        [HareketID]    INT            IDENTITY(1,1) PRIMARY KEY,
        [UrunID]       INT            NOT NULL,
        [HareketTipi]  NVARCHAR(20)   NOT NULL,   -- Giris / Cikis / Sayim
        [Miktar]       INT            NOT NULL,
        [Tarih]        DATETIME       NOT NULL DEFAULT GETDATE(),
        [Aciklama]     NVARCHAR(500)  NULL,
        CONSTRAINT [FK_StokHareketleri_Urunler] FOREIGN KEY ([UrunID])
            REFERENCES [dbo].[Urunler] ([UrunID])
    );
END
GO

-- ============================================================
-- 5. Satislar
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Satislar')
BEGIN
    CREATE TABLE [dbo].[Satislar] (
        [SatisID]     INT            IDENTITY(1,1) PRIMARY KEY,
        [UrunID]      INT            NOT NULL,
        [Miktar]      INT            NOT NULL,
        [BirimFiyat]  DECIMAL(18,2)  NOT NULL DEFAULT 0,
        [Tarih]       DATETIME       NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [FK_Satislar_Urunler] FOREIGN KEY ([UrunID])
            REFERENCES [dbo].[Urunler] ([UrunID])
    );
END
GO

-- ============================================================
-- 6. StokAlarmlari
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StokAlarmlari')
BEGIN
    CREATE TABLE [dbo].[StokAlarmlari] (
        [AlarmID]            INT       IDENTITY(1,1) PRIMARY KEY,
        [UrunID]             INT       NOT NULL,
        [TetiklendigiTarih]  DATETIME  NOT NULL DEFAULT GETDATE(),
        [EpostaGonderildi]   BIT       NOT NULL DEFAULT 0,
        [Cozuldu]            BIT       NOT NULL DEFAULT 0,
        CONSTRAINT [FK_StokAlarmlari_Urunler] FOREIGN KEY ([UrunID])
            REFERENCES [dbo].[Urunler] ([UrunID])
    );
END
GO

-- ============================================================
-- 7. ExcelImportLog
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ExcelImportLog')
BEGIN
    CREATE TABLE [dbo].[ExcelImportLog] (
        [LogID]         INT            IDENTITY(1,1) PRIMARY KEY,
        [Tarih]         DATETIME       NOT NULL DEFAULT GETDATE(),
        [DosyaAdi]      NVARCHAR(500)  NULL,
        [BasariliSatir] INT            NOT NULL DEFAULT 0,
        [HataliSatir]   INT            NOT NULL DEFAULT 0,
        [Notlar]        NVARCHAR(MAX)  NULL
    );
END
GO

-- ============================================================
-- Varsayılan Kategoriler
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM [dbo].[Kategoriler])
BEGIN
    SET IDENTITY_INSERT [dbo].[Kategoriler] ON;

    INSERT INTO [dbo].[Kategoriler] ([KategoriID], [Ad], [Aciklama]) VALUES
        (1, N'Üst Giyim',    N'Tişört, gömlek, bluz, kazak vb.'),
        (2, N'Alt Giyim',    N'Pantolon, şort, etek vb.'),
        (3, N'Dış Giyim',    N'Mont, kaban, ceket, yağmurluk vb.'),
        (4, N'Ayakkabı',     N'Spor ayakkabı, bot, sandalet vb.'),
        (5, N'Aksesuar',     N'Şapka, çanta, kemer, takı vb.'),
        (6, N'Spor Giyim',   N'Eşofman, spor tayt, forma vb.'),
        (7, N'İç Giyim',     N'İç çamaşırı, pijama, çorap vb.'),
        (8, N'Çocuk Giyim',  N'Çocuk kıyafetleri'),
        (9, N'Yeni Sezon',   N'Yeni sezon ürünleri');

    SET IDENTITY_INSERT [dbo].[Kategoriler] OFF;
END
GO

-- ============================================================
-- Örnek Ürünler (opsiyonel — başlangıç verisi)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM [dbo].[Urunler])
BEGIN
    INSERT INTO [dbo].[Urunler] ([KategoriID], [Ad], [Barkod], [Renk], [Beden], [Fiyat], [MinStokEsigi], [GorselURL], [Aktif]) VALUES
        (1, N'Basic Pamuklu Tişört',     N'UST-001', N'Beyaz',  N'M',  149.90,  10, NULL, 1),
        (1, N'Oversize Sweatshirt',      N'UST-002', N'Siyah',  N'L',  349.90,  5,  NULL, 1),
        (2, N'Slim Fit Jean Pantolon',   N'ALT-001', N'Mavi',   N'32', 449.90,  8,  NULL, 1),
        (2, N'Kargo Şort',              N'ALT-002', N'Haki',   N'M',  249.90,  5,  NULL, 1),
        (3, N'Puffer Mont',             N'DIS-001', N'Lacivert',N'L',  899.90,  3,  NULL, 1),
        (4, N'Sneaker Spor Ayakkabı',   N'AYK-001', N'Beyaz',  N'42', 699.90,  5,  NULL, 1),
        (5, N'Deri Kemer',              N'AKS-001', N'Kahverengi', N'105', 199.90, 10, NULL, 1),
        (6, N'Eşofman Takımı',          N'SPR-001', N'Gri',    N'M',  549.90,  5,  NULL, 1),
        (7, N'Pamuklu Çorap (3lü)',     N'ICG-001', N'Siyah',  N'39-42', 79.90, 20, NULL, 1),
        (8, N'Çocuk Eşofman Altı',      N'COC-001', N'Lacivert', N'8 Yaş', 179.90, 5, NULL, 1);

    -- Stok kayıtları
    INSERT INTO [dbo].[Stok] ([UrunID], [Miktar], [SonGuncelleme]) VALUES
        (1, 50,  GETDATE()),
        (2, 25,  GETDATE()),
        (3, 30,  GETDATE()),
        (4, 15,  GETDATE()),
        (5, 8,   GETDATE()),
        (6, 20,  GETDATE()),
        (7, 45,  GETDATE()),
        (8, 12,  GETDATE()),
        (9, 100, GETDATE()),
        (10, 3,  GETDATE());

    -- Örnek stok hareketleri
    INSERT INTO [dbo].[StokHareketleri] ([UrunID], [HareketTipi], [Miktar], [Tarih], [Aciklama]) VALUES
        (1, N'Giris', 50,  DATEADD(DAY, -30, GETDATE()), N'İlk stok girişi'),
        (2, N'Giris', 25,  DATEADD(DAY, -28, GETDATE()), N'İlk stok girişi'),
        (3, N'Giris', 40,  DATEADD(DAY, -25, GETDATE()), N'İlk stok girişi'),
        (3, N'Cikis', 10,  DATEADD(DAY, -10, GETDATE()), N'Satış'),
        (1, N'Cikis', 5,   DATEADD(DAY, -5,  GETDATE()), N'Satış'),
        (10, N'Giris', 10, DATEADD(DAY, -20, GETDATE()), N'İlk stok girişi'),
        (10, N'Cikis', 7,  DATEADD(DAY, -3,  GETDATE()), N'Toplu satış');

    -- Örnek satışlar
    INSERT INTO [dbo].[Satislar] ([UrunID], [Miktar], [BirimFiyat], [Tarih]) VALUES
        (1, 5,  149.90, DATEADD(DAY, -5,  GETDATE())),
        (3, 10, 449.90, DATEADD(DAY, -10, GETDATE())),
        (10, 7, 179.90, DATEADD(DAY, -3,  GETDATE())),
        (2, 3,  349.90, DATEADD(DAY, -7,  GETDATE())),
        (6, 2,  699.90, DATEADD(DAY, -15, GETDATE()));

    -- Örnek alarm (düşük stok)
    INSERT INTO [dbo].[StokAlarmlari] ([UrunID], [TetiklendigiTarih], [EpostaGonderildi], [Cozuldu]) VALUES
        (10, DATEADD(DAY, -3, GETDATE()), 0, 0);
END
GO

PRINT N'StokTakip veritabanı başarıyla oluşturuldu ve örnek veriler yüklendi.';
GO
