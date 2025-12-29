-- Kütüphane Otomasyon - Puan ve Ceza Sistemi Migration Script
-- Bu script'i SQL Server Management Studio'da çalıştırın

-- 1. Uyeler tablosuna Puan ve ToplamCeza kolonlarını ekle
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Uyeler') AND name = 'Puan')
BEGIN
    ALTER TABLE Uyeler ADD Puan INT NOT NULL DEFAULT 100;
    PRINT 'Puan kolonu eklendi.';
END
ELSE
    PRINT 'Puan kolonu zaten mevcut.';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Uyeler') AND name = 'ToplamCeza')
BEGIN
    ALTER TABLE Uyeler ADD ToplamCeza DECIMAL(18,2) NOT NULL DEFAULT 0;
    PRINT 'ToplamCeza kolonu eklendi.';
END
ELSE
    PRINT 'ToplamCeza kolonu zaten mevcut.';

-- 2. GecikmeCezalari tablosunu oluştur
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'GecikmeCezalari')
BEGIN
    CREATE TABLE GecikmeCezalari (
        CezaId INT IDENTITY(1,1) PRIMARY KEY,
        OduncId INT NOT NULL,
        UyeId INT NOT NULL,
        GecikmeGunSayisi INT NOT NULL,
        GunlukCezaTutari DECIMAL(18,2) NOT NULL DEFAULT 5.00,
        ToplamCezaTutari DECIMAL(18,2) NOT NULL,
        DusulenPuan INT NOT NULL,
        OlusturmaTarihi DATETIME NOT NULL DEFAULT GETDATE(),
        OdenmeDurumu BIT NOT NULL DEFAULT 0,
        OdemeTarihi DATETIME NULL,
        CONSTRAINT FK_GecikmeCezalari_Oduncler FOREIGN KEY (OduncId) REFERENCES Oduncler(OduncId),
        CONSTRAINT FK_GecikmeCezalari_Uyeler FOREIGN KEY (UyeId) REFERENCES Uyeler(UyeId)
    );
    PRINT 'GecikmeCezalari tablosu oluşturuldu.';
END
ELSE
    PRINT 'GecikmeCezalari tablosu zaten mevcut.';

-- 3. Mevcut üyelere varsayılan puan ver (eğer NULL ise)
UPDATE Uyeler SET Puan = 100 WHERE Puan IS NULL OR Puan = 0;
UPDATE Uyeler SET ToplamCeza = 0 WHERE ToplamCeza IS NULL;

PRINT '✅ Migration tamamlandı!';
