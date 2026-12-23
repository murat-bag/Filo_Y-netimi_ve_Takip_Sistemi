USE FiloYonetimiDB;
GO

DECLARE @gun DATE = CAST(SYSDATETIME() AS DATE);
DECLARE @simdi DATETIME2(0) = SYSDATETIME();
DECLARE @planGun DATE = DATEADD(DAY, 1, @gun);
DECLARE @baslangic DATETIME2(0) =
    DATEADD(HOUR, 9, CAST(@planGun AS DATETIME2(0)));

INSERT INTO Depo
(
    depo_adi,
    depo_iletisim_numarasi,
    depo_acilis_saati,
    depo_kapanis_saati
)
VALUES
(N'Kayseri Organize Sanayi Deposu', NULL, '07:00', '19:00'),
(N'Ankara Yenimahalle Deposu', NULL, '07:00', '20:00'),
(N'İstanbul Tuzla Deposu', NULL, '06:00', '22:00');

DECLARE @depo1 INT =
    (SELECT depo_id FROM Depo
     WHERE depo_adi = N'Kayseri Organize Sanayi Deposu');

DECLARE @depo2 INT =
    (SELECT depo_id FROM Depo
     WHERE depo_adi = N'Ankara Yenimahalle Deposu');

DECLARE @depo3 INT =
    (SELECT depo_id FROM Depo
     WHERE depo_adi = N'İstanbul Tuzla Deposu');

INSERT INTO Arac
(
    depo_id,
    arac_plaka,
    arac_turu,
    arac_marka_model,
    arac_model_yili,
    yakit_turu,
    toplam_km,
    anlik_hiz,
    anlik_yakit_miktari,
    anlik_konum,
    max_kg,
    max_hacim,
    sigorta_bitis_tarihi,
    muayene_bitis_tarihi
)
VALUES
(
    @depo1, N'38 FL 101', N'Kamyonet',
    N'Ford Transit', 2023, N'Dizel',
    48650, 0, 61,
    N'Kayseri Organize Sanayi Deposu',
    1200, 12,
    DATEADD(MONTH, 8, @gun),
    DATEADD(MONTH, 14, @gun)
),
(
    @depo2, N'06 FL 202', N'Kamyon',
    N'Mercedes-Benz Atego', 2022, N'Dizel',
    92400, 0, 135,
    N'Ankara Yenimahalle Deposu',
    4500, 22,
    DATEADD(MONTH, 5, @gun),
    DATEADD(MONTH, 9, @gun)
),
(
    @depo3, N'34 FL 303', N'Kamyonet',
    N'Fiat Ducato', 2024, N'Dizel',
    31200, 0, 54,
    N'İstanbul Tuzla Deposu',
    1300, 11,
    DATEADD(MONTH, 10, @gun),
    DATEADD(MONTH, 18, @gun)
);

DECLARE @arac1 INT =
    (SELECT arac_id FROM Arac WHERE arac_plaka = N'38 FL 101');

DECLARE @arac2 INT =
    (SELECT arac_id FROM Arac WHERE arac_plaka = N'06 FL 202');

DECLARE @arac3 INT =
    (SELECT arac_id FROM Arac WHERE arac_plaka = N'34 FL 303');

INSERT INTO Surucu
(
    sicil_no,
    ehliyet_turu,
    ehliyet_bitis_tarihi,
    dogum_tarihi,
    ise_baslangic_tarihi,
    gunluk_max_surus_saati
)
VALUES
(
    N'SRC-001', N'B',
    DATEADD(YEAR, 3, @gun),
    '19920418', '20210301', 8
),
(
    N'SRC-002', N'C',
    DATEADD(YEAR, 2, @gun),
    '19870823', '20180615', 8
),
(
    N'SRC-003', N'B',
    DATEADD(YEAR, 4, @gun),
    '19961105', '20220510', 8
);

DECLARE @surucu1 INT =
    (SELECT surucu_id FROM Surucu WHERE sicil_no = N'SRC-001');

DECLARE @surucu2 INT =
    (SELECT surucu_id FROM Surucu WHERE sicil_no = N'SRC-002');

DECLARE @surucu3 INT =
    (SELECT surucu_id FROM Surucu WHERE sicil_no = N'SRC-003');

INSERT INTO AracSurucuAtama
(
    arac_id,
    surucu_id,
    atama_baslangic_tarihi,
    atama_bitis_tarihi
)
VALUES
(@arac1, @surucu1, DATEADD(DAY, -10, @simdi), NULL),
(@arac2, @surucu2, DATEADD(DAY, -7, @simdi), NULL),
(@arac3, @surucu3, DATEADD(DAY, -15, @simdi), NULL);

INSERT INTO AracServis
(
    arac_id,
    servis_nedeni,
    yapilan_islem,
    yapan_firma,
    servis_baslangic_km,
    servis_baslangic_tarihi,
    servis_bitis_tarihi,
    sonraki_servis_km,
    sonraki_servis_tarihi
)
VALUES
(
    @arac1,
    N'Periyodik bakım',
    N'Motor yağı, yağ filtresi ve hava filtresi değişimi',
    N'Kayseri Filo Servisi',
    47400,
    DATEADD(DAY, -35, @simdi),
    DATEADD(DAY, -35, @simdi),
    57400,
    DATEADD(MONTH, 6, @gun)
),
(
    @arac2,
    N'Fren sistemi kontrolü',
    N'Ön fren balataları değiştirildi',
    N'Ankara Ticari Araç Servisi',
    90100,
    DATEADD(DAY, -24, @simdi),
    DATEADD(DAY, -23, @simdi),
    100000,
    DATEADD(MONTH, 5, @gun)
),
(
    @arac3,
    N'Lastik ve rot kontrolü',
    N'Rot ayarı ve lastik balans işlemi yapıldı',
    N'Tuzla Araç Servisi',
    30500,
    DATEADD(DAY, -18, @simdi),
    DATEADD(DAY, -18, @simdi),
    40000,
    DATEADD(MONTH, 6, @gun)
);

INSERT INTO Musteri
(
    musteri_adi,
    musteri_soyadi,
    telefon_numarasi,
    mail_adresi,
    adres
)
VALUES
(
    N'Mehmet', N'Kaya', NULL,
    N'mehmet.kaya@example.com',
    N'Organize Sanayi Bölgesi, Melikgazi, Kayseri'
),
(
    N'Zeynep', N'Demir', NULL,
    N'zeynep.demir@example.com',
    N'Sahabiye Mahallesi, Kocasinan, Kayseri'
),
(
    N'Emre', N'Yıldız', NULL,
    N'emre.yildiz@example.com',
    N'İvedik Organize Sanayi Bölgesi, Yenimahalle, Ankara'
),
(
    N'Ece', N'Çelik', NULL,
    N'ece.celik@example.com',
    N'Ostim Mahallesi, Yenimahalle, Ankara'
);

DECLARE @musteri1 INT =
    (SELECT musteri_id FROM Musteri
     WHERE mail_adresi = N'mehmet.kaya@example.com');

DECLARE @musteri2 INT =
    (SELECT musteri_id FROM Musteri
     WHERE mail_adresi = N'zeynep.demir@example.com');

DECLARE @musteri3 INT =
    (SELECT musteri_id FROM Musteri
     WHERE mail_adresi = N'emre.yildiz@example.com');

DECLARE @musteri4 INT =
    (SELECT musteri_id FROM Musteri
     WHERE mail_adresi = N'ece.celik@example.com');

INSERT INTO GunlukPlan
(
    plan_tarihi,
    plan_durumu,
    plani_onaylayan,
    onay_zamani,
    toplam_km,
    toplam_siparis,
    toplam_sure,
    plan_notu
)
VALUES
(
    @planGun,
    N'Onaylandı',
    N'Filo Sorumlusu',
    @simdi,
    112,
    4,
    360,
    N'Kayseri ve Ankara bölgesel teslimat planı'
);

DECLARE @plan INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO AracaOzelRota
(
    plan_id,
    arac_id,
    surucu_id,
    depo_id,
    rota_durumu,
    toplam_yuk,
    baslangic_zamani,
    bitis_zamani,
    toplam_mesafe
)
VALUES
(
    @plan, @arac1, @surucu1, @depo1,
    N'Planlandı',
    700,
    @baslangic,
    DATEADD(HOUR, 3, @baslangic),
    48
);

DECLARE @rota1 INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO AracaOzelRota
(
    plan_id,
    arac_id,
    surucu_id,
    depo_id,
    rota_durumu,
    toplam_yuk,
    baslangic_zamani,
    bitis_zamani,
    toplam_mesafe
)
VALUES
(
    @plan, @arac2, @surucu2, @depo2,
    N'Planlandı',
    1500,
    @baslangic,
    DATEADD(HOUR, 3, @baslangic),
    64
);

DECLARE @rota2 INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO Siparis
(
    siparis_no,
    agirlik,
    hacim,
    oncelik_durumu,
    musteri_id,
    rota_id,
    teslimat_baslangic_tarihi,
    teslimat_bitis_tarihi,
    teslimat_suresi,
    teslimat_notu,
    teslimat_durumu
)
VALUES
(
    N'SPR-1001', 280, 2.400, N'Normal',
    @musteri1, @rota1,
    DATEADD(MINUTE, 20, @baslangic),
    DATEADD(MINUTE, 90, @baslangic),
    25,
    N'Yükleme alanına teslim edilecek',
    N'Bekliyor'
),
(
    N'SPR-1002', 420, 3.100, N'Yüksek',
    @musteri2, @rota1,
    DATEADD(MINUTE, 90, @baslangic),
    DATEADD(MINUTE, 150, @baslangic),
    35,
    N'Teslimattan önce müşteri aranacak',
    N'Bekliyor'
),
(
    N'SPR-1003', 850, 5.200, N'Normal',
    @musteri3, @rota2,
    DATEADD(MINUTE, 15, @baslangic),
    DATEADD(MINUTE, 90, @baslangic),
    30,
    N'Paletli ürün teslimatı',
    N'Bekliyor'
),
(
    N'SPR-1004', 650, 4.100, N'Normal',
    @musteri4, @rota2,
    DATEADD(MINUTE, 90, @baslangic),
    DATEADD(MINUTE, 160, @baslangic),
    25,
    N'Depo girişinden teslim edilecek',
    N'Bekliyor'
);
GO