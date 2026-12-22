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