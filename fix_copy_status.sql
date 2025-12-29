-- Tüm kopyaların durumunu kontrol et
SELECT k.KopyaId, kt.Baslik, k.RafKonumu, k.Durum,
       CASE k.Durum 
           WHEN 1 THEN 'Mevcut'
           WHEN 2 THEN 'OduncVerildi'
           WHEN 3 THEN 'Hasarli'
           WHEN 4 THEN 'Kayip'
       END AS DurumAdi
FROM KitapKopyalari k
JOIN Kitaplar kt ON k.KitapId = kt.KitapId;

-- Aktif ödünçleri kontrol et
SELECT o.OduncId, u.AdSoyad, kt.Baslik, k.RafKonumu, k.Durum,
       o.VerilmeTarihi, o.SonTeslimTarihi, o.IadeTarihi
FROM Oduncler o
JOIN Uyeler u ON o.UyeId = u.UyeId
JOIN KitapKopyalari k ON o.KopyaId = k.KopyaId
JOIN Kitaplar kt ON k.KitapId = kt.KitapId
WHERE o.IadeTarihi IS NULL;

-- Eğer durum yanlışsa düzelt (Ödünçte olan kopyaları güncelle)
UPDATE KitapKopyalari
SET Durum = 2  -- OduncVerildi
WHERE KopyaId IN (
    SELECT KopyaId FROM Oduncler WHERE IadeTarihi IS NULL
);

-- Ödünçte olmayan kopyaları Mevcut yap
UPDATE KitapKopyalari
SET Durum = 1  -- Mevcut
WHERE KopyaId NOT IN (
    SELECT KopyaId FROM Oduncler WHERE IadeTarihi IS NULL
) AND Durum = 2;
