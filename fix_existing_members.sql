-- Mevcut üyelerin puanını 100 yap
UPDATE Uyeler SET Puan = 100 WHERE Puan = 0 OR Puan IS NULL;
UPDATE Uyeler SET ToplamCeza = 0 WHERE ToplamCeza IS NULL;

-- NULL row'ları temizle (UyeId 4 gibi)
DELETE FROM Uyeler WHERE AdSoyad IS NULL OR AdSoyad = '';

PRINT 'Mevcut üyeler güncellendi!';
