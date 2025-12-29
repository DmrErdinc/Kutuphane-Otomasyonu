-- Test için Nutuk kitabının ödünç süresini düzelt
-- OduncId 2 için SonTeslimTarihi'ni 14 gün sonra olacak şekilde güncelle

UPDATE Oduncler 
SET SonTeslimTarihi = DATEADD(DAY, 14, VerilmeTarihi)
WHERE OduncId = 2 AND IadeTarihi IS NULL;

-- Sonucu kontrol et
SELECT 
    OduncId, 
    VerilmeTarihi, 
    SonTeslimTarihi,
    DATEDIFF(DAY, SonTeslimTarihi, GETDATE()) as GecikmeGunleri,
    CASE 
        WHEN GETDATE() > SonTeslimTarihi THEN 'GECİKMİŞ ⚠️'
        ELSE 'ZAMANINDA ✅'
    END as Durum
FROM Oduncler
WHERE IadeTarihi IS NULL;

PRINT '✅ SonTeslimTarihi güncellendi! Şimdi İade Al işlemini test edebilirsiniz.';
