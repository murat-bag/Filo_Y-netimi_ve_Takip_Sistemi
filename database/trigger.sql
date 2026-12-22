USE FiloYonetimi;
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