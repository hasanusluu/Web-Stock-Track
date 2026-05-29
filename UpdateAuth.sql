USE [StokTakip];
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Kullanicilar')
BEGIN
    CREATE TABLE [dbo].[Kullanicilar] (
        [KullaniciID] INT IDENTITY(1,1) PRIMARY KEY,
        [KullaniciAdi] NVARCHAR(50) NOT NULL UNIQUE,
        [SifreHash] NVARCHAR(256) NOT NULL,
        [AdSoyad] NVARCHAR(100) NOT NULL,
        [Rol] NVARCHAR(20) NOT NULL
    );
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[Kullanicilar])
BEGIN
    -- '123456' in SHA256 hex
    DECLARE @hash NVARCHAR(256) = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92';
    
    INSERT INTO [dbo].[Kullanicilar] ([KullaniciAdi], [SifreHash], [AdSoyad], [Rol]) VALUES
        ('admin', @hash, 'Sistem Yöneticisi', 'Admin'),
        ('satisci', @hash, 'Ahmet Satış', 'Satisci'),
        ('stokcu', @hash, 'Mehmet Stok', 'Stokcu'),
        ('izleyici', @hash, 'Ayşe İzleyici', 'Izleyici');
END
