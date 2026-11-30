-- MySQL Workbench Forward Engineering

SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0;
SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0;
SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';

USE `hastane_db`;
-- -----------------------------------------------------
-- Schema mydb
-- -----------------------------------------------------

-- -----------------------------------------------------
-- Table `Sehirler`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Sehirler` ;

CREATE TABLE IF NOT EXISTS `Sehirler` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `sehir_ad` VARCHAR(50) NOT NULL,
  `plaka_kod` TINYINT UNSIGNED NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE INDEX `plaka_kod_UNIQUE` (`plaka_kod` ASC) VISIBLE)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Ilceler`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Ilceler` ;

CREATE TABLE IF NOT EXISTS `Ilceler` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `sehir_id` INT UNSIGNED NOT NULL,
  `ilce_ad` VARCHAR(50) NOT NULL,
  `posta_kodu` CHAR(5) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE INDEX `posta_kodu_UNIQUE` (`posta_kodu` ASC) VISIBLE,
  INDEX `sehir_id_idx` (`sehir_id` ASC) VISIBLE,
  CONSTRAINT `ilceler_sehir_id`
    FOREIGN KEY (`sehir_id`)
    REFERENCES `Sehirler` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Kullanicilar`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Kullanicilar` ;

CREATE TABLE IF NOT EXISTS `Kullanicilar` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `tc_no` CHAR(11) NOT NULL,
  `ad` VARCHAR(45) NOT NULL,
  `soyad` VARCHAR(45) NOT NULL,
  `sifre` VARCHAR(255) NOT NULL,
  `rol` ENUM('Sekreter', 'Yonetici', 'Hemsire', 'Mudur', 'Doktor', 'Hasta') NOT NULL,
  `kayit_tarihi` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE INDEX `tc_no_UNIQUE` (`tc_no` ASC) VISIBLE,
  CONSTRAINT `chk_kullanici_tc` CHECK (`tc_no` REGEXP '^[0-9]{11}$'),
  CONSTRAINT `chk_kullanici_sifre` CHECK (CHAR_LENGTH(`sifre`) >= 8))
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Hastalar`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Hastalar` ;

CREATE TABLE IF NOT EXISTS `Hastalar` (
  `id` INT UNSIGNED NOT NULL,
  `cinsiyet` ENUM('Erkek', 'Kadin') NOT NULL,
  `kan_grubu` ENUM('A+', 'A-', 'B+', 'B-', 'O+', 'O-', 'AB+', 'AB-') NULL,
  `dogum_tarihi` DATE NOT NULL,
  `boy` DECIMAL(4,2) UNSIGNED NULL,
  `kilo` SMALLINT UNSIGNED NULL,
  `telefon` VARCHAR(15) NOT NULL,
  `yakin_tel` VARCHAR(15) NULL,
  `eposta` VARCHAR(100) NULL,
  `adres` VARCHAR(255) NULL,
  `ilce_id` INT UNSIGNED NOT NULL,
  `hasta_notlari` TEXT NULL,
  `kayit_zamani` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `aktifmi` TINYINT(1) NOT NULL DEFAULT 1,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE INDEX `telefon_UNIQUE` (`telefon` ASC) VISIBLE,
  INDEX `hastalar_ilce_id_idx` (`ilce_id` ASC) VISIBLE,
  CONSTRAINT `hasta_kullanici_id`
    FOREIGN KEY (`id`)
    REFERENCES `Kullanicilar` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `hastalar_ilce_id`
    FOREIGN KEY (`ilce_id`)
    REFERENCES `Ilceler` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Subeler`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Subeler` ;

CREATE TABLE IF NOT EXISTS `Subeler` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `ad` VARCHAR(100) NOT NULL,
  `ilce_id` INT UNSIGNED NOT NULL,
  `telefon1` VARCHAR(15) NOT NULL,
  `telefon2` VARCHAR(15) NULL,
  `adres` VARCHAR(255) NOT NULL,
  PRIMARY KEY (`id`),
  INDEX `sube_ilce_id_idx` (`ilce_id` ASC) VISIBLE,
  CONSTRAINT `subeler_ilce_id`
    FOREIGN KEY (`ilce_id`)
    REFERENCES `Ilceler` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Poliklinikler`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Poliklinikler` ;

CREATE TABLE IF NOT EXISTS `Poliklinikler` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `sube_id` INT UNSIGNED NOT NULL,
  `ad` VARCHAR(100) NOT NULL,
  `kat_no` TINYINT NULL,
  PRIMARY KEY (`id`),
  INDEX `poliklinikler_sube_id_idx` (`sube_id` ASC) VISIBLE,
  CONSTRAINT `poliklinikler_sube_id`
    FOREIGN KEY (`sube_id`)
    REFERENCES `Subeler` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Doktorlar`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Doktorlar` ;

CREATE TABLE IF NOT EXISTS `Doktorlar` (
  `id` INT UNSIGNED NOT NULL,
  `klinik_id` INT UNSIGNED NOT NULL,
  `unvan` VARCHAR(45) NULL,
  `uzmanlik_alani` VARCHAR(100) NOT NULL,
  `diploma_no` VARCHAR(20) NOT NULL,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE INDEX `diploma_no_UNIQUE` (`diploma_no` ASC) VISIBLE,
  INDEX `doktor_klinik_id_idx` (`klinik_id` ASC) VISIBLE,
  CONSTRAINT `doktor_kullanici_id`
    FOREIGN KEY (`id`)
    REFERENCES `Kullanicilar` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `doktor_klinik_id`
    FOREIGN KEY (`klinik_id`)
    REFERENCES `Poliklinikler` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Doktor_calisma_saatleri`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Doktor_calisma_saatleri` ;

CREATE TABLE IF NOT EXISTS `Doktor_calisma_saatleri` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `doktor_id` INT UNSIGNED NOT NULL,
  `gun` TINYINT UNSIGNED NOT NULL COMMENT '1=Pazartesi, 7=Pazar',
  `baslangic` TIME NOT NULL,
  `bitis` TIME NOT NULL,
  `randevu_suresi_dk` TINYINT UNSIGNED NOT NULL DEFAULT 15 COMMENT 'Varsayilan randevu suresi (dakika)',
  PRIMARY KEY (`id`),
  UNIQUE INDEX `uq_doktor_gun_baslangic` (`doktor_id` ASC, `gun` ASC, `baslangic` ASC) VISIBLE,
  CONSTRAINT `calisma_saat_doktor_id`
    FOREIGN KEY (`doktor_id`)
    REFERENCES `Doktorlar` (`id`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION,
  CONSTRAINT `chk_calisma_saat` CHECK (`baslangic` < `bitis`))
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Doktor_izinler`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Doktor_izinler` ;

CREATE TABLE IF NOT EXISTS `Doktor_izinler` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `doktor_id` INT UNSIGNED NOT NULL,
  `baslangic_tarihi` DATE NOT NULL,
  `bitis_tarihi` DATE NOT NULL,
  `izin_nedeni` VARCHAR(100) NULL,
  PRIMARY KEY (`id`),
  INDEX `izin_doktor_id_idx` (`doktor_id` ASC) VISIBLE,
  CONSTRAINT `izin_doktor_id`
    FOREIGN KEY (`doktor_id`)
    REFERENCES `Doktorlar` (`id`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION,
  CONSTRAINT `chk_izin_tarih` CHECK (`baslangic_tarihi` <= `bitis_tarihi`))
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Randevular`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Randevular` ;

CREATE TABLE IF NOT EXISTS `Randevular` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `hasta_id` INT UNSIGNED NOT NULL,
  `doktor_id` INT UNSIGNED NOT NULL,
  `randevu_tarihi` DATETIME NOT NULL,
  `sikayet` TEXT NULL,
  `olusturulma_tarihi` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `son_islem_tarihi` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `durum` ENUM('Bekliyor', 'Onaylandi', 'Iptal', 'Tamamlandi') NOT NULL,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `idx_randevu_doktor_zaman` (`doktor_id` ASC, `randevu_tarihi` ASC) VISIBLE,
  INDEX `randevu_hasta_id_idx` (`hasta_id` ASC) VISIBLE,
  INDEX `idx_randevu_hasta_durum` (`hasta_id` ASC, `durum` ASC) VISIBLE,
  INDEX `idx_randevu_doktor_durum` (`doktor_id` ASC, `durum` ASC) VISIBLE,
  CONSTRAINT `randevu_hasta_id`
    FOREIGN KEY (`hasta_id`)
    REFERENCES `Hastalar` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `randevu_doktor_id`
    FOREIGN KEY (`doktor_id`)
    REFERENCES `Doktorlar` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Personel`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Personel` ;

CREATE TABLE IF NOT EXISTS `Personel` (
  `id` INT UNSIGNED NOT NULL,
  `sube_id` INT UNSIGNED NOT NULL,
  `ise_baslama` DATE NULL,
  `dahili_no` VARCHAR(10) NULL,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `personel_sube_id_idx` (`sube_id` ASC) VISIBLE,
  CONSTRAINT `personel_kullanici_id`
    FOREIGN KEY (`id`)
    REFERENCES `Kullanicilar` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `personel_sube_id`
    FOREIGN KEY (`sube_id`)
    REFERENCES `Subeler` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Log`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Log` ;

CREATE TABLE IF NOT EXISTS `Log` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `kullanici_id` INT UNSIGNED NULL,
  `actor_type` ENUM('Kullanici', 'Sistem') NOT NULL DEFAULT 'Kullanici',
  `islem_tipi` VARCHAR(100) NOT NULL,
  `detay` TEXT NULL,
  `ip_address` VARCHAR(45) NULL,
  `tarih` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  INDEX `log_kullanici_id_idx` (`kullanici_id` ASC) VISIBLE,
  CONSTRAINT `log_kullanici_id`
    FOREIGN KEY (`kullanici_id`)
    REFERENCES `Kullanicilar` (`id`)
    ON DELETE SET NULL
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Muayeneler`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Muayeneler` ;

CREATE TABLE IF NOT EXISTS `Muayeneler` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `randevu_id` INT UNSIGNED NOT NULL,
  `sikayet` TEXT NULL,
  `bulgular` TEXT NULL,
  `teshis` TEXT NOT NULL,
  `muayene_tarihi` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE INDEX `randevu_id_UNIQUE` (`randevu_id` ASC) VISIBLE,
  CONSTRAINT `muayene_randevu_id`
    FOREIGN KEY (`randevu_id`)
    REFERENCES `Randevular` (`id`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Receteler`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Receteler` ;

CREATE TABLE IF NOT EXISTS `Receteler` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `muayene_id` INT UNSIGNED NOT NULL,
  `recete_kod` VARCHAR(45) NOT NULL,
  `tarih` TIMESTAMP NOT NULL,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE INDEX `recete_kod_UNIQUE` (`recete_kod` ASC) VISIBLE,
  INDEX `recete_muayene_id_idx` (`muayene_id` ASC) VISIBLE,
  CONSTRAINT `recete_muayene_id`
    FOREIGN KEY (`muayene_id`)
    REFERENCES `Muayeneler` (`id`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Ilaclar`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Ilaclar` ;

CREATE TABLE IF NOT EXISTS `Ilaclar` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `ilac_adi` VARCHAR(100) NOT NULL,
  `barkod_no` VARCHAR(45) NULL,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE INDEX `barkod_no_UNIQUE` (`barkod_no` ASC) VISIBLE)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Recete_detay`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Recete_detay` ;

CREATE TABLE IF NOT EXISTS `Recete_detay` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `recete_id` INT UNSIGNED NOT NULL,
  `ilac_id` INT UNSIGNED NOT NULL,
  `dozaj` VARCHAR(45) NULL,
  `kullanim_sekli` VARCHAR(45) NULL,
  `kutu_sayisi` TINYINT UNSIGNED NOT NULL DEFAULT 1,
  `kullanim_suresi_gun` SMALLINT UNSIGNED NULL,
  PRIMARY KEY (`id`),
  INDEX `recete_detay_recete_id_idx` (`recete_id` ASC) VISIBLE,
  INDEX `recete_detay_ilac_id_idx` (`ilac_id` ASC) VISIBLE,
  CONSTRAINT `recete_detay_recete_id`
    FOREIGN KEY (`recete_id`)
    REFERENCES `Receteler` (`id`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION,
  CONSTRAINT `recete_detay_ilac_id`
    FOREIGN KEY (`ilac_id`)
    REFERENCES `Ilaclar` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Sube_stoklari`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Sube_stoklari` ;

CREATE TABLE IF NOT EXISTS `Sube_stoklari` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `sube_id` INT UNSIGNED NOT NULL,
  `ilac_id` INT UNSIGNED NOT NULL,
  `miktar` INT UNSIGNED NOT NULL,
  `esik` INT UNSIGNED NULL,
  PRIMARY KEY (`id`),
  UNIQUE INDEX `uq_sube_ilac` (`sube_id` ASC, `ilac_id` ASC) VISIBLE,
  INDEX `stok_ilac_id_idx` (`ilac_id` ASC) VISIBLE,
  CONSTRAINT `stok_sube_id`
    FOREIGN KEY (`sube_id`)
    REFERENCES `Subeler` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `stok_ilac_id`
    FOREIGN KEY (`ilac_id`)
    REFERENCES `Ilaclar` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Tibbi_cihazlar`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Tibbi_cihazlar` ;

CREATE TABLE IF NOT EXISTS `Tibbi_cihazlar` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `sube_id` INT UNSIGNED NOT NULL,
  `cihaz_adi` VARCHAR(100) NOT NULL,
  `seri_no` VARCHAR(45) NULL,
  `son_bakim_tarihi` DATE NULL,
  PRIMARY KEY (`id`),
  UNIQUE INDEX `seri_no_UNIQUE` (`seri_no` ASC) VISIBLE,
  INDEX `cihaz_sube_id_idx` (`sube_id` ASC) VISIBLE,
  CONSTRAINT `cihaz_sube_id`
    FOREIGN KEY (`sube_id`)
    REFERENCES `Subeler` (`id`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Hasta_alerjiler`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Hasta_alerjiler` ;

CREATE TABLE IF NOT EXISTS `Hasta_alerjiler` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `hasta_id` INT UNSIGNED NOT NULL,
  `alerjen_adi` VARCHAR(100) NOT NULL,
  `reaksiyon` VARCHAR(255) NULL,
  `siddet` ENUM('Hafif', 'Orta', 'Agir', 'Hayati') NULL,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `alerji_hasta_id_idx` (`hasta_id` ASC) VISIBLE,
  CONSTRAINT `alerji_hasta_id`
    FOREIGN KEY (`hasta_id`)
    REFERENCES `Hastalar` (`id`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Hasta_kronik_hastaliklar`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Hasta_kronik_hastaliklar` ;

CREATE TABLE IF NOT EXISTS `Hasta_kronik_hastaliklar` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `hasta_id` INT UNSIGNED NOT NULL,
  `hastalik_adi` VARCHAR(100) NOT NULL,
  `teshis_tarihi` DATE NULL,
  `aciklama` TEXT NULL,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `kronik_hasta_id_idx` (`hasta_id` ASC) VISIBLE,
  CONSTRAINT `kronik_hasta_id`
    FOREIGN KEY (`hasta_id`)
    REFERENCES `Hastalar` (`id`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Hasta_operasyonlar`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Hasta_operasyonlar` ;

CREATE TABLE IF NOT EXISTS `Hasta_operasyonlar` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `hasta_id` INT UNSIGNED NOT NULL,
  `operasyon_adi` VARCHAR(100) NOT NULL,
  `operasyon_tarihi` DATE NOT NULL,
  `hastane_adi` VARCHAR(100) NULL,
  `aciklama` TEXT NULL,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `operasyon_hasta_id_idx` (`hasta_id` ASC) VISIBLE,
  CONSTRAINT `operasyon_hasta_id`
    FOREIGN KEY (`hasta_id`)
    REFERENCES `Hastalar` (`id`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Hasta_lab_sonuclari`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Hasta_lab_sonuclari` ;

CREATE TABLE IF NOT EXISTS `Hasta_lab_sonuclari` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `hasta_id` INT UNSIGNED NOT NULL,
  `muayene_id` INT UNSIGNED NULL,
  `test_adi` VARCHAR(100) NOT NULL,
  `sonuc` TEXT NOT NULL,
  `referans_araligi` VARCHAR(100) NULL,
  `birim` VARCHAR(20) NULL,
  `test_tarihi` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `lab_hasta_id_idx` (`hasta_id` ASC) VISIBLE,
  INDEX `lab_muayene_id_idx` (`muayene_id` ASC) VISIBLE,
  INDEX `idx_lab_test_tarihi` (`test_tarihi` ASC) VISIBLE,
  CONSTRAINT `lab_hasta_id`
    FOREIGN KEY (`hasta_id`)
    REFERENCES `Hastalar` (`id`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION,
  CONSTRAINT `lab_muayene_id`
    FOREIGN KEY (`muayene_id`)
    REFERENCES `Muayeneler` (`id`)
    ON DELETE SET NULL
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Hasta_goruntuleme`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Hasta_goruntuleme` ;

CREATE TABLE IF NOT EXISTS `Hasta_goruntuleme` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `hasta_id` INT UNSIGNED NOT NULL,
  `muayene_id` INT UNSIGNED NULL,
  `goruntuleme_tipi` VARCHAR(100) NOT NULL COMMENT 'Rontgen, MR, BT, Ultrason vb.',
  `vucut_bolgesi` VARCHAR(100) NULL,
  `sonuc` TEXT NULL,
  `rapor_url` VARCHAR(255) NULL,
  `cekim_tarihi` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `goruntuleme_hasta_id_idx` (`hasta_id` ASC) VISIBLE,
  INDEX `goruntuleme_muayene_id_idx` (`muayene_id` ASC) VISIBLE,
  INDEX `idx_goruntuleme_tarihi` (`cekim_tarihi` ASC) VISIBLE,
  CONSTRAINT `goruntuleme_hasta_id`
    FOREIGN KEY (`hasta_id`)
    REFERENCES `Hastalar` (`id`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION,
  CONSTRAINT `goruntuleme_muayene_id`
    FOREIGN KEY (`muayene_id`)
    REFERENCES `Muayeneler` (`id`)
    ON DELETE SET NULL
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Hasta_vital_bulgular`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Hasta_vital_bulgular` ;

CREATE TABLE IF NOT EXISTS `Hasta_vital_bulgular` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `hasta_id` INT UNSIGNED NOT NULL,
  `muayene_id` INT UNSIGNED NULL,
  `kan_basinci` VARCHAR(10) NULL COMMENT '120/80 format',
  `nabiz` SMALLINT UNSIGNED NULL,
  `ates` DECIMAL(3,1) NULL,
  `solunum_hizi` TINYINT UNSIGNED NULL,
  `oksijen_saturasyonu` TINYINT UNSIGNED NULL COMMENT '%',
  `olcum_tarihi` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `silindi_mi` TINYINT(1) NOT NULL DEFAULT 0,
  `silinme_tarihi` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `vital_hasta_id_idx` (`hasta_id` ASC) VISIBLE,
  INDEX `vital_muayene_id_idx` (`muayene_id` ASC) VISIBLE,
  INDEX `idx_vital_tarihi` (`olcum_tarihi` ASC) VISIBLE,
  CONSTRAINT `vital_hasta_id`
    FOREIGN KEY (`hasta_id`)
    REFERENCES `Hastalar` (`id`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION,
  CONSTRAINT `vital_muayene_id`
    FOREIGN KEY (`muayene_id`)
    REFERENCES `Muayeneler` (`id`)
    ON DELETE SET NULL
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `Audit_log`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `Audit_log` ;

CREATE TABLE IF NOT EXISTS `Audit_log` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `kullanici_id` INT UNSIGNED NULL,
  `kullanici_rol` ENUM('Sekreter', 'Yonetici', 'Hemsire', 'Vezne', 'Doktor', 'Hasta', 'Sistem') NOT NULL DEFAULT 'Sistem',
  `islem_tipi` VARCHAR(50) NOT NULL COMMENT 'CREATE, READ, UPDATE, DELETE',
  `tablo_adi` VARCHAR(50) NOT NULL,
  `kayit_id` INT UNSIGNED NULL,
  `eski_deger` JSON NULL,
  `yeni_deger` JSON NULL,
  `ip_address` VARCHAR(45) NULL,
  `tarih` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  INDEX `idx_audit_kullanici` (`kullanici_id` ASC) VISIBLE,
  INDEX `idx_audit_tablo` (`tablo_adi` ASC, `kayit_id` ASC) VISIBLE,
  INDEX `idx_audit_tarih` (`tarih` ASC) VISIBLE)
ENGINE = InnoDB;


DELIMITER $$

-- ---------------------------------------------------
-- Randevu iş kuralları
-- ---------------------------------------------------

DROP TRIGGER IF EXISTS `tg_randevu_aktif_kontrol` $$
CREATE TRIGGER `tg_randevu_aktif_kontrol` BEFORE INSERT ON `Randevular` FOR EACH ROW
BEGIN
    DECLARE slot_dolumu INT;
    DECLARE aktif_randevu_varmi INT;
    DECLARE hedef_klinik_id INT;
    DECLARE calisma_kaydi INT;
    DECLARE izin_kaydi INT;
    DECLARE randevu_saat TIME;
    DECLARE randevu_gun TINYINT;

    -- 1. Slot çakışma kontrolü
    SELECT COUNT(*) INTO slot_dolumu
    FROM Randevular
    WHERE doktor_id = NEW.doktor_id
      AND randevu_tarihi = NEW.randevu_tarihi
      AND durum != 'Iptal'
      AND silindi_mi = 0;

    IF slot_dolumu > 0 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Hata: Secilen randevu saati az once doldu. Lutfen baska bir saat secin.';
    END IF;

    -- 2. Aynı poliklinikte aktif randevu kontrolü
    SELECT klinik_id INTO hedef_klinik_id FROM Doktorlar WHERE id = NEW.doktor_id;

    SELECT COUNT(*) INTO aktif_randevu_varmi
    FROM Randevular r
    JOIN Doktorlar d ON r.doktor_id = d.id
    WHERE r.hasta_id = NEW.hasta_id
      AND d.klinik_id = hedef_klinik_id
      AND r.durum IN ('Bekliyor', 'Onaylandi')
      AND r.silindi_mi = 0;

    IF aktif_randevu_varmi > 0 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Hata: Bu poliklinikte zaten aktif bir randevunuz bulunmaktadir. Mevcut randevunuz sonuclanmadan yenisini alamazsiniz.';
    END IF;

    -- 3. Doktor çalışma saati kontrolü
    SET randevu_saat = TIME(NEW.randevu_tarihi);
    SET randevu_gun = WEEKDAY(NEW.randevu_tarihi) + 1;

    SELECT COUNT(*) INTO calisma_kaydi
    FROM Doktor_calisma_saatleri
    WHERE doktor_id = NEW.doktor_id
      AND gun = randevu_gun
      AND randevu_saat >= baslangic
      AND randevu_saat < bitis;

    IF calisma_kaydi = 0 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Hata: Doktor bu gun ve saatte calismamaktadir!';
    END IF;

    -- 4. Doktor izin kontrolü
    SELECT COUNT(*) INTO izin_kaydi
    FROM Doktor_izinler
    WHERE doktor_id = NEW.doktor_id
      AND DATE(NEW.randevu_tarihi) BETWEEN baslangic_tarihi AND bitis_tarihi;

    IF izin_kaydi > 0 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Hata: Doktor bu tarihte izinlidir!';
    END IF;
END$$


DROP TRIGGER IF EXISTS `tg_randevu_durum_kilidi` $$
CREATE TRIGGER `tg_randevu_durum_kilidi` BEFORE UPDATE ON `Randevular` FOR EACH ROW
BEGIN
    IF (OLD.durum = 'Tamamlandi' OR OLD.durum = 'Iptal') AND NEW.durum != OLD.durum THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Hata: Sonuclanmis bir randevunun durumu tekrar degistirilemez!';
    END IF;
END$$


DROP TRIGGER IF EXISTS `tg_randevu_tamamla` $$
CREATE TRIGGER `tg_randevu_tamamla` AFTER INSERT ON `Muayeneler` FOR EACH ROW
BEGIN
    UPDATE Randevular
    SET durum = 'Tamamlandi', son_islem_tarihi = NOW()
    WHERE id = NEW.randevu_id;
END$$


-- ---------------------------------------------------
-- Stok iş kuralları
-- ---------------------------------------------------

DROP TRIGGER IF EXISTS `tg_stok_kontrol_ve_dusur` $$
CREATE TRIGGER `tg_stok_kontrol_ve_dusur` BEFORE INSERT ON `Recete_detay` FOR EACH ROW
BEGIN
    DECLARE mevcut_stok INT;
    DECLARE hedef_sube_id INT;
    DECLARE dusulecek_miktar INT;

    SELECT p.sube_id INTO hedef_sube_id
    FROM Receteler r
    JOIN Muayeneler m ON r.muayene_id = m.id
    JOIN Randevular ran ON m.randevu_id = ran.id
    JOIN Doktorlar d ON ran.doktor_id = d.id
    JOIN Poliklinikler p ON d.klinik_id = p.id
    WHERE r.id = NEW.recete_id;

    SELECT miktar INTO mevcut_stok
    FROM Sube_stoklari
    WHERE ilac_id = NEW.ilac_id AND sube_id = hedef_sube_id;

    SET dusulecek_miktar = COALESCE(NEW.kutu_sayisi, 1);

    IF mevcut_stok IS NULL OR mevcut_stok < dusulecek_miktar THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Hata: Secilen ilac bu subede yetersiz stokta! Islem iptal edildi.';
    ELSE
        UPDATE Sube_stoklari
        SET miktar = miktar - dusulecek_miktar
        WHERE ilac_id = NEW.ilac_id AND sube_id = hedef_sube_id;
    END IF;
END$$


DROP TRIGGER IF EXISTS `tg_kritik_stok_uyari` $$
CREATE TRIGGER `tg_kritik_stok_uyari` AFTER UPDATE ON `Sube_stoklari` FOR EACH ROW
BEGIN
    IF NEW.miktar <= NEW.esik AND OLD.miktar > NEW.esik THEN
        INSERT INTO Log (kullanici_id, actor_type, islem_tipi, detay, tarih)
        VALUES (NULL, 'Sistem', 'KRITIK STOK',
                CONCAT('Ilac ID: ', NEW.ilac_id, ' stok kritik seviyeye dustu! Kalan: ', NEW.miktar),
                NOW());
    END IF;
END$$


-- ---------------------------------------------------
-- Audit trigger'ları (KVKK/HIPAA uyumluluğu)
-- Uygulama, DML öncesinde şu session değişkenlerini ayarlamalıdır:
--   SET @audit_user_id = <kullanici_id>;
--   SET @audit_user_rol = '<rol>';
-- ---------------------------------------------------

-- *** Hasta / Kullanıcı audit ***
DROP TRIGGER IF EXISTS `tg_audit_hasta_update` $$
CREATE TRIGGER `tg_audit_hasta_update` AFTER UPDATE ON `Hastalar` FOR EACH ROW
BEGIN
    IF @audit_old_json IS NOT NULL AND @audit_new_json IS NOT NULL THEN
        INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id,
                               eski_deger, yeni_deger, tarih)
        VALUES (
            @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'UPDATE', 'Hastalar', NEW.id,
            @audit_old_json, @audit_new_json, NOW()
        );
    ELSE
        INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id,
                               eski_deger, yeni_deger, tarih)
        VALUES (
            @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'UPDATE', 'Hastalar', NEW.id,
            JSON_OBJECT('cinsiyet', OLD.cinsiyet, 'kan_grubu', OLD.kan_grubu,
                        'dogum_tarihi', OLD.dogum_tarihi, 'boy', OLD.boy, 'kilo', OLD.kilo,
                        'telefon', OLD.telefon, 'yakin_tel', OLD.yakin_tel,
                        'eposta', OLD.eposta, 'adres', OLD.adres, 'ilce_id', OLD.ilce_id,
                        'aktifmi', OLD.aktifmi, 'silindi_mi', OLD.silindi_mi),
            JSON_OBJECT('cinsiyet', NEW.cinsiyet, 'kan_grubu', NEW.kan_grubu,
                        'dogum_tarihi', NEW.dogum_tarihi, 'boy', NEW.boy, 'kilo', NEW.kilo,
                        'telefon', NEW.telefon, 'yakin_tel', NEW.yakin_tel,
                        'eposta', NEW.eposta, 'adres', NEW.adres, 'ilce_id', NEW.ilce_id,
                        'aktifmi', NEW.aktifmi, 'silindi_mi', NEW.silindi_mi),
            NOW()
        );
    END IF;
END$$


DROP TRIGGER IF EXISTS `tg_audit_kullanici_update` $$
CREATE TRIGGER `tg_audit_kullanici_update` AFTER UPDATE ON `Kullanicilar` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'UPDATE', 'Kullanicilar', NEW.id,
        JSON_OBJECT('ad', OLD.ad, 'soyad', OLD.soyad, 'rol', OLD.rol, 'silindi_mi', OLD.silindi_mi),
        JSON_OBJECT('ad', NEW.ad, 'soyad', NEW.soyad, 'rol', NEW.rol, 'silindi_mi', NEW.silindi_mi),
        NOW()
    );
END$$


-- *** Randevu audit ***
DROP TRIGGER IF EXISTS `tg_audit_randevu_update` $$
CREATE TRIGGER `tg_audit_randevu_update` AFTER UPDATE ON `Randevular` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'UPDATE', 'Randevular', NEW.id,
        JSON_OBJECT('durum', OLD.durum, 'randevu_tarihi', OLD.randevu_tarihi, 'silindi_mi', OLD.silindi_mi),
        JSON_OBJECT('durum', NEW.durum, 'randevu_tarihi', NEW.randevu_tarihi, 'silindi_mi', NEW.silindi_mi),
        NOW()
    );
END$$


DROP TRIGGER IF EXISTS `tg_audit_randevu_delete` $$
CREATE TRIGGER `tg_audit_randevu_delete` BEFORE DELETE ON `Randevular` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'DELETE', 'Randevular', OLD.id,
        JSON_OBJECT('hasta_id', OLD.hasta_id, 'doktor_id', OLD.doktor_id,
                    'randevu_tarihi', OLD.randevu_tarihi, 'durum', OLD.durum),
        NULL, NOW()
    );

    INSERT INTO Log (kullanici_id, actor_type, islem_tipi, detay, tarih)
    VALUES (COALESCE(@audit_user_id, OLD.doktor_id), 'Kullanici', 'KRITIK SILME',
            CONCAT('ID: ', OLD.id, ' olan randevu kalici olarak silindi. Hasta ID: ', OLD.hasta_id),
            NOW());
END$$


-- *** Muayene / Reçete audit ***
DROP TRIGGER IF EXISTS `tg_audit_muayene_insert` $$
CREATE TRIGGER `tg_audit_muayene_insert` AFTER INSERT ON `Muayeneler` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'CREATE', 'Muayeneler', NEW.id,
        NULL,
        JSON_OBJECT('randevu_id', NEW.randevu_id, 'teshis', NEW.teshis, 'bulgular', NEW.bulgular),
        NOW()
    );
END$$


DROP TRIGGER IF EXISTS `tg_audit_recete_insert` $$
CREATE TRIGGER `tg_audit_recete_insert` AFTER INSERT ON `Receteler` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'CREATE', 'Receteler', NEW.id,
        NULL,
        JSON_OBJECT('muayene_id', NEW.muayene_id, 'recete_kod', NEW.recete_kod),
        NOW()
    );
END$$


DROP TRIGGER IF EXISTS `tg_audit_recete_detay_insert` $$
CREATE TRIGGER `tg_audit_recete_detay_insert` AFTER INSERT ON `Recete_detay` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'CREATE', 'Recete_detay', NEW.id,
        NULL,
        JSON_OBJECT('recete_id', NEW.recete_id, 'ilac_id', NEW.ilac_id,
                    'dozaj', NEW.dozaj, 'kutu_sayisi', NEW.kutu_sayisi),
        NOW()
    );
END$$


-- *** İlaç audit ***
DROP TRIGGER IF EXISTS `tg_audit_ilac_update` $$
CREATE TRIGGER `tg_audit_ilac_update` AFTER UPDATE ON `Ilaclar` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'UPDATE', 'Ilaclar', NEW.id,
        JSON_OBJECT('ilac_adi', OLD.ilac_adi, 'barkod_no', OLD.barkod_no, 'silindi_mi', OLD.silindi_mi),
        JSON_OBJECT('ilac_adi', NEW.ilac_adi, 'barkod_no', NEW.barkod_no, 'silindi_mi', NEW.silindi_mi),
        NOW()
    );
END$$


-- *** Hasta geçmişi audit (alerji, kronik, operasyon) ***
DROP TRIGGER IF EXISTS `tg_audit_alerji_insert` $$
CREATE TRIGGER `tg_audit_alerji_insert` AFTER INSERT ON `Hasta_alerjiler` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'CREATE', 'Hasta_alerjiler', NEW.id,
        NULL,
        JSON_OBJECT('hasta_id', NEW.hasta_id, 'alerjen_adi', NEW.alerjen_adi,
                    'reaksiyon', NEW.reaksiyon, 'siddet', NEW.siddet),
        NOW()
    );
END$$


DROP TRIGGER IF EXISTS `tg_audit_alerji_update` $$
CREATE TRIGGER `tg_audit_alerji_update` AFTER UPDATE ON `Hasta_alerjiler` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'UPDATE', 'Hasta_alerjiler', NEW.id,
        JSON_OBJECT('alerjen_adi', OLD.alerjen_adi, 'reaksiyon', OLD.reaksiyon, 'siddet', OLD.siddet),
        JSON_OBJECT('alerjen_adi', NEW.alerjen_adi, 'reaksiyon', NEW.reaksiyon, 'siddet', NEW.siddet),
        NOW()
    );
END$$


DROP TRIGGER IF EXISTS `tg_audit_kronik_insert` $$
CREATE TRIGGER `tg_audit_kronik_insert` AFTER INSERT ON `Hasta_kronik_hastaliklar` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'CREATE', 'Hasta_kronik_hastaliklar', NEW.id,
        NULL,
        JSON_OBJECT('hasta_id', NEW.hasta_id, 'hastalik_adi', NEW.hastalik_adi, 'teshis_tarihi', NEW.teshis_tarihi),
        NOW()
    );
END$$


DROP TRIGGER IF EXISTS `tg_audit_kronik_update` $$
CREATE TRIGGER `tg_audit_kronik_update` AFTER UPDATE ON `Hasta_kronik_hastaliklar` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'UPDATE', 'Hasta_kronik_hastaliklar', NEW.id,
        JSON_OBJECT('hastalik_adi', OLD.hastalik_adi, 'teshis_tarihi', OLD.teshis_tarihi),
        JSON_OBJECT('hastalik_adi', NEW.hastalik_adi, 'teshis_tarihi', NEW.teshis_tarihi),
        NOW()
    );
END$$


DROP TRIGGER IF EXISTS `tg_audit_operasyon_insert` $$
CREATE TRIGGER `tg_audit_operasyon_insert` AFTER INSERT ON `Hasta_operasyonlar` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'CREATE', 'Hasta_operasyonlar', NEW.id,
        NULL,
        JSON_OBJECT('hasta_id', NEW.hasta_id, 'operasyon_adi', NEW.operasyon_adi,
                    'operasyon_tarihi', NEW.operasyon_tarihi),
        NOW()
    );
END$$


DROP TRIGGER IF EXISTS `tg_audit_operasyon_update` $$
CREATE TRIGGER `tg_audit_operasyon_update` AFTER UPDATE ON `Hasta_operasyonlar` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'UPDATE', 'Hasta_operasyonlar', NEW.id,
        JSON_OBJECT('operasyon_adi', OLD.operasyon_adi, 'operasyon_tarihi', OLD.operasyon_tarihi),
        JSON_OBJECT('operasyon_adi', NEW.operasyon_adi, 'operasyon_tarihi', NEW.operasyon_tarihi),
        NOW()
    );
END$$


-- *** Lab / Görüntüleme audit ***
DROP TRIGGER IF EXISTS `tg_audit_lab_insert` $$
CREATE TRIGGER `tg_audit_lab_insert` AFTER INSERT ON `Hasta_lab_sonuclari` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'CREATE', 'Hasta_lab_sonuclari', NEW.id,
        NULL,
        JSON_OBJECT('hasta_id', NEW.hasta_id, 'test_adi', NEW.test_adi,
                    'sonuc', NEW.sonuc, 'birim', NEW.birim),
        NOW()
    );
END$$


DROP TRIGGER IF EXISTS `tg_audit_lab_update` $$
CREATE TRIGGER `tg_audit_lab_update` AFTER UPDATE ON `Hasta_lab_sonuclari` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'UPDATE', 'Hasta_lab_sonuclari', NEW.id,
        JSON_OBJECT('test_adi', OLD.test_adi, 'sonuc', OLD.sonuc, 'birim', OLD.birim),
        JSON_OBJECT('test_adi', NEW.test_adi, 'sonuc', NEW.sonuc, 'birim', NEW.birim),
        NOW()
    );
END$$


DROP TRIGGER IF EXISTS `tg_audit_goruntuleme_insert` $$
CREATE TRIGGER `tg_audit_goruntuleme_insert` AFTER INSERT ON `Hasta_goruntuleme` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'CREATE', 'Hasta_goruntuleme', NEW.id,
        NULL,
        JSON_OBJECT('hasta_id', NEW.hasta_id, 'goruntuleme_tipi', NEW.goruntuleme_tipi,
                    'vucut_bolgesi', NEW.vucut_bolgesi, 'sonuc', NEW.sonuc),
        NOW()
    );
END$$


DROP TRIGGER IF EXISTS `tg_audit_goruntuleme_update` $$
CREATE TRIGGER `tg_audit_goruntuleme_update` AFTER UPDATE ON `Hasta_goruntuleme` FOR EACH ROW
BEGIN
    INSERT INTO Audit_log (kullanici_id, kullanici_rol, islem_tipi, tablo_adi, kayit_id, eski_deger, yeni_deger, tarih)
    VALUES (
        @audit_user_id, COALESCE(@audit_user_rol, 'Sistem'), 'UPDATE', 'Hasta_goruntuleme', NEW.id,
        JSON_OBJECT('goruntuleme_tipi', OLD.goruntuleme_tipi, 'sonuc', OLD.sonuc),
        JSON_OBJECT('goruntuleme_tipi', NEW.goruntuleme_tipi, 'sonuc', NEW.sonuc),
        NOW()
    );
END$$


DELIMITER ;

SET SQL_MODE=@OLD_SQL_MODE;
SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS;
SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS;
