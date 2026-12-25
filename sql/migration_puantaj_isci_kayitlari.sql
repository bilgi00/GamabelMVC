CREATE TABLE IF NOT EXISTS puantaj_isci_kayitlari (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    personel_id VARCHAR(50) NOT NULL,
    yil INT NOT NULL,
    ay INT NOT NULL,
    gun INT NOT NULL,
    baslangic_saati TIME NOT NULL,
    bitis_saati TIME NOT NULL,
    aciklama VARCHAR(500) NULL,
    kayit_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE KEY uq_puantaj_isci_personel_gun (personel_id, yil, ay, gun),
    KEY idx_puantaj_isci_donem (yil, ay),
    KEY idx_puantaj_isci_personel (personel_id)
);
