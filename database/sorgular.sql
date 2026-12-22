USE FiloYonetimiDB;
GO

SELECT
    a.arac_id,
    a.arac_plaka,
    a.arac_turu,
    a.arac_marka_model,
    a.toplam_km,
    d.depo_adi
FROM Arac a
JOIN Depo d ON a.depo_id = d.depo_id;
GO

SELECT
    r.rota_id,
    a.arac_plaka,
    s.siparis_no,
    s.agirlik,
    s.hacim,
    m.musteri_adi,
    m.musteri_soyadi
FROM AracaOzelRota r
JOIN Arac a ON r.arac_id = a.arac_id
JOIN Siparis s ON r.rota_id = s.rota_id
JOIN Musteri m ON s.musteri_id = m.musteri_id
ORDER BY r.rota_id;
GO

SELECT
    a.arac_plaka,
    s.servis_nedeni,
    s.yapilan_islem,
    s.yapan_firma,
    s.servis_baslangic_tarihi,
    s.servis_bitis_tarihi
FROM AracServis s
JOIN Arac a ON s.arac_id = a.arac_id
ORDER BY s.servis_baslangic_tarihi DESC;
GO