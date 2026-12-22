USE FiloYonetimiDB;
GO

CREATE TRIGGER trg_AtamaCakisma
ON AracSurucuAtama
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS
    (
        SELECT 1
        FROM inserted i
        JOIN AracSurucuAtama a
            ON (a.arac_id = i.arac_id OR a.surucu_id = i.surucu_id)
            AND a.atama_id <> i.atama_id
        WHERE (a.atama_bitis_tarihi IS NULL
               OR i.atama_baslangic_tarihi < a.atama_bitis_tarihi)
          AND (i.atama_bitis_tarihi IS NULL
               OR a.atama_baslangic_tarihi < i.atama_bitis_tarihi)
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, N'Araç veya sürücü bu zaman aralığında zaten atanmış.', 1;
    END;
END;
GO


CREATE TRIGGER trg_SiparisKapasite
ON Siparis
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS
    (
        SELECT r.rota_id
        FROM AracaOzelRota r
        JOIN Arac a ON a.arac_id = r.arac_id
        JOIN Siparis s ON s.rota_id = r.rota_id
        WHERE r.rota_id IN (SELECT rota_id FROM inserted)
        GROUP BY r.rota_id, a.max_kg, a.max_hacim
        HAVING SUM(s.agirlik) > a.max_kg
            OR SUM(s.hacim) > a.max_hacim
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50002, N'Siparişler araç kapasitesini aşıyor.', 1;
    END;
END;
GO


CREATE TRIGGER trg_RotaKapasite
ON AracaOzelRota
AFTER UPDATE
AS
BEGIN
    IF EXISTS
    (
        SELECT r.rota_id
        FROM AracaOzelRota r
        JOIN Arac a ON a.arac_id = r.arac_id
        JOIN Siparis s ON s.rota_id = r.rota_id
        WHERE r.rota_id IN (SELECT rota_id FROM inserted)
        GROUP BY r.rota_id, a.max_kg, a.max_hacim
        HAVING SUM(s.agirlik) > a.max_kg
            OR SUM(s.hacim) > a.max_hacim
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50003, N'Rotadaki siparişler yeni araç kapasitesini aşıyor.', 1;
    END;
END;
GO

CREATE TRIGGER trg_AracKapasite
ON Arac
AFTER UPDATE
AS
BEGIN
    IF EXISTS
    (
        SELECT r.rota_id
        FROM AracaOzelRota r
        JOIN Arac a ON a.arac_id = r.arac_id
        JOIN Siparis s ON s.rota_id = r.rota_id
        WHERE a.arac_id IN (SELECT arac_id FROM inserted)
        GROUP BY r.rota_id, a.max_kg, a.max_hacim
        HAVING SUM(s.agirlik) > a.max_kg
            OR SUM(s.hacim) > a.max_hacim
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50004, N'Yeni araç kapasitesi rotadaki siparişler için yetersiz.', 1;
    END;
END;
GO