CREATE DATABASE FiloYonetimiDB;
GO

USE FiloYonetimiDB;
GO

CREATE TABLE Depo
(
    depo_id INT IDENTITY(1,1) PRIMARY KEY,
    depo_adi NVARCHAR(100) NOT NULL,
    depo_iletisim_numarasi NVARCHAR(20) NULL,
    depo_acilis_saati TIME(0) NULL,
    depo_kapanis_saati TIME(0) NULL,
    depo_aktiflik_durumu BIT NOT NULL DEFAULT 1,
    kayit_tarihi DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()
);
GO

CREATE TABLE Arac
(
    arac_id INT IDENTITY(1,1) PRIMARY KEY,
    depo_id INT NOT NULL REFERENCES Depo(depo_id),
    arac_plaka NVARCHAR(15) NOT NULL UNIQUE,
    arac_turu NVARCHAR(40) NOT NULL,
    arac_marka_model NVARCHAR(100) NOT NULL,
    arac_model_yili SMALLINT NULL,
    yakit_turu NVARCHAR(20) NOT NULL,
    toplam_km DECIMAL(12,1) NOT NULL DEFAULT 0
        CHECK (toplam_km >= 0),
    anlik_hiz DECIMAL(6,2) NULL CHECK (anlik_hiz >= 0),
    anlik_yakit_miktari DECIMAL(8,2) NULL
        CHECK (anlik_yakit_miktari >= 0),
    anlik_konum NVARCHAR(100) NULL,
    max_kg DECIMAL(10,2) NOT NULL CHECK (max_kg > 0),
    max_hacim DECIMAL(10,3) NOT NULL CHECK (max_hacim > 0),
    sigorta_bitis_tarihi DATE NULL,
    muayene_bitis_tarihi DATE NULL,
    arac_aktiflik_durumu BIT NOT NULL DEFAULT 1,
    kayit_tarihi DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()
);
GO

CREATE TABLE Surucu
(
    surucu_id INT IDENTITY(1,1) PRIMARY KEY,
    sicil_no NVARCHAR(30) NOT NULL UNIQUE,
    ehliyet_turu NVARCHAR(20) NOT NULL,
    ehliyet_bitis_tarihi DATE NOT NULL,
    dogum_tarihi DATE NOT NULL,
    ise_baslangic_tarihi DATE NOT NULL,
    gunluk_max_surus_saati DECIMAL(4,2) NOT NULL
        CHECK (gunluk_max_surus_saati > 0 AND gunluk_max_surus_saati <= 24),
    kayit_tarihi DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),

    CHECK (ise_baslangic_tarihi >= dogum_tarihi)
);
GO

CREATE TABLE AracSurucuAtama
(
    atama_id INT IDENTITY(1,1) PRIMARY KEY,
    arac_id INT NOT NULL REFERENCES Arac(arac_id),
    surucu_id INT NOT NULL REFERENCES Surucu(surucu_id),
    atama_baslangic_tarihi DATETIME2(0) NOT NULL,
    atama_bitis_tarihi DATETIME2(0) NULL,
    kayit_tarihi DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),

    CHECK (atama_bitis_tarihi IS NULL
        OR atama_bitis_tarihi > atama_baslangic_tarihi)
);
GO

CREATE TABLE AracServis
(
    servis_id INT IDENTITY(1,1) PRIMARY KEY,
    arac_id INT NOT NULL REFERENCES Arac(arac_id),
    servis_nedeni NVARCHAR(200) NOT NULL,
    yapilan_islem NVARCHAR(500) NULL,
    yapan_firma NVARCHAR(150) NULL,
    servis_baslangic_km DECIMAL(12,1) NULL
        CHECK (servis_baslangic_km >= 0),
    servis_baslangic_tarihi DATETIME2(0) NOT NULL,
    servis_bitis_tarihi DATETIME2(0) NULL,
    sonraki_servis_km DECIMAL(12,1) NULL
        CHECK (sonraki_servis_km >= 0),
    sonraki_servis_tarihi DATE NULL,
    kayit_tarihi DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),

    CHECK (servis_bitis_tarihi IS NULL
        OR servis_bitis_tarihi >= servis_baslangic_tarihi)
);
GO

CREATE TABLE Musteri
(
    musteri_id INT IDENTITY(1,1) PRIMARY KEY,
    musteri_adi NVARCHAR(50) NOT NULL,
    musteri_soyadi NVARCHAR(50) NOT NULL,
    telefon_numarasi NVARCHAR(20) NULL,
    mail_adresi NVARCHAR(254) NULL,
    adres NVARCHAR(300) NOT NULL,
    aktiflik_durumu BIT NOT NULL DEFAULT 1,
    kayit_tarihi DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()
);
GO

CREATE TABLE GunlukPlan
(
    plan_id INT IDENTITY(1,1) PRIMARY KEY,
    plan_tarihi DATE NOT NULL,
    plan_durumu NVARCHAR(20) NOT NULL,
    plani_onaylayan NVARCHAR(100) NULL,
    onay_zamani DATETIME2(0) NULL,
    toplam_km DECIMAL(12,1) NULL CHECK (toplam_km >= 0),
    toplam_siparis INT NOT NULL DEFAULT 0 CHECK (toplam_siparis >= 0),
    toplam_sure INT NULL CHECK (toplam_sure >= 0),
    plan_notu NVARCHAR(500) NULL,
    kayit_tarihi DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()
);
GO

CREATE TABLE AracaOzelRota
(
    rota_id INT IDENTITY(1,1) PRIMARY KEY,
    plan_id INT NOT NULL REFERENCES GunlukPlan(plan_id),
    arac_id INT NOT NULL REFERENCES Arac(arac_id),
    surucu_id INT NOT NULL REFERENCES Surucu(surucu_id),
    depo_id INT NOT NULL REFERENCES Depo(depo_id),
    rota_durumu NVARCHAR(20) NOT NULL,
    toplam_yuk DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (toplam_yuk >= 0),
    baslangic_zamani DATETIME2(0) NULL,
    bitis_zamani DATETIME2(0) NULL,
    toplam_mesafe DECIMAL(12,1) NULL CHECK (toplam_mesafe >= 0),
    gercek_baslangic_zamani DATETIME2(0) NULL,
    gercek_bitis_zamani DATETIME2(0) NULL,
    gercek_toplam_mesafe DECIMAL(12,1) NULL
        CHECK (gercek_toplam_mesafe >= 0),
    kayit_tarihi DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),

    CHECK (bitis_zamani IS NULL OR baslangic_zamani IS NULL
        OR bitis_zamani >= baslangic_zamani),

    CHECK (gercek_bitis_zamani IS NULL OR gercek_baslangic_zamani IS NULL
        OR gercek_bitis_zamani >= gercek_baslangic_zamani)
);
GO

CREATE TABLE Siparis
(
    siparis_id INT IDENTITY(1,1) PRIMARY KEY,
    siparis_no NVARCHAR(30) NOT NULL UNIQUE,
    agirlik DECIMAL(10,2) NOT NULL CHECK (agirlik >= 0),
    hacim DECIMAL(10,3) NOT NULL CHECK (hacim >= 0),
    oncelik_durumu NVARCHAR(20) NOT NULL,
    musteri_id INT NOT NULL REFERENCES Musteri(musteri_id),
    rota_id INT NULL REFERENCES AracaOzelRota(rota_id),
    teslimat_baslangic_tarihi DATETIME2(0) NOT NULL,
    teslimat_bitis_tarihi DATETIME2(0) NOT NULL,
    teslimat_suresi INT NOT NULL CHECK (teslimat_suresi >= 0),
    teslimat_notu NVARCHAR(500) NULL,
    teslimat_durumu NVARCHAR(20) NOT NULL,
    kayit_tarihi DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),

    CHECK (teslimat_bitis_tarihi >= teslimat_baslangic_tarihi)
);
GO