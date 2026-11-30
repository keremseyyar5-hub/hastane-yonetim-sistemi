using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;

namespace Hastane_Uygulamasi
{
    internal class DatabaseManager
    {

        // Sunucu bilgileri kaynak kodda tutulur; parola VPS ortam değişkeninden okunur.
        private const string DB_SERVER = "127.0.0.1";
        private const string DB_PORT = "3306";
        private const string DB_NAME = "hastane_db";
        private const string DB_USER = "hastane_app";

        private static string ConnectionString
        {
            get
            {
                // Öncelik makine düzeyindeki değişkendedir; kullanıcı değişkeni yedek olarak okunur.
                string dbPassword = Environment.GetEnvironmentVariable(
                    "HASTANE_DB_PASSWORD", EnvironmentVariableTarget.Machine);

                if (string.IsNullOrWhiteSpace(dbPassword))
                {
                    dbPassword = Environment.GetEnvironmentVariable(
                        "HASTANE_DB_PASSWORD", EnvironmentVariableTarget.User);
                }

                if (string.IsNullOrWhiteSpace(dbPassword))
                {
                    throw new InvalidOperationException(
                        "HASTANE_DB_PASSWORD ortam değişkeni tanımlı değil. VPS üzerinde veritabanı parolasını ayarlayın.");
                }

                return $"Server={DB_SERVER};Port={DB_PORT};Database={DB_NAME};User ID={DB_USER};Password={dbPassword};" +
                    "Pooling=true;Min Pool Size=2;Max Pool Size=30;Connection Lifetime=300;" +
                    "SslMode=Preferred;Allow User Variables=true;DefaultCommandTimeout=15;";
            }
        }

        public static string ComputeSha256(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static bool KullaniciDogrula(string tcKimlik, string parola,
            out int kullaniciId, out string ad, out string soyad, out string rol)
        {
            kullaniciId = 0;
            ad = soyad = rol = string.Empty;

            if (string.IsNullOrWhiteSpace(tcKimlik) || string.IsNullOrWhiteSpace(parola))
                return false;

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    string parolaHash = ComputeSha256(parola);

                    const string query = @"
                        SELECT id, ad, soyad, rol
                        FROM Kullanicilar
                        WHERE tc_no = @tcNo
                          AND sifre = @sifreHash
                          AND silindi_mi = 0";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@tcNo", tcKimlik.Trim());
                        cmd.Parameters.AddWithValue("@sifreHash", parolaHash);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                kullaniciId = reader.GetInt32("id");
                                ad          = reader.GetString("ad");
                                soyad       = reader.GetString("soyad");
                                rol         = reader.GetString("rol");
                                return true;
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL Baglanti Hatasi: {ex.Message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Beklenmeyen Hata: {ex.Message}");
            }

            return false;
        }
        public static bool BaglantiyiTestEt()
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    return conn.Ping();
                }
            }
            catch
            {
                return false;
            }
        }

        private static T ExecuteScalar<T>(string query, params MySqlParameter[] parameters)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            foreach (var p in parameters)
                                cmd.Parameters.Add(p);
                        }
                        object result = cmd.ExecuteScalar();
                        return result == DBNull.Value ? default : (T)Convert.ChangeType(result, typeof(T));
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL Sorgu Hatasi: {ex.Message}");
                return default;
            }
        }

        public static int BugunkuRandevuSayisi()
        {
            const string query = @"
                SELECT COUNT(*)
                FROM Randevular
                WHERE DATE(randevu_tarihi) = CURDATE()
                  AND durum != 'Iptal'
                  AND silindi_mi = 0";
            return ExecuteScalar<int>(query);
        }

        public static int OnayBekleyenRandevuSayisi()
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT COUNT(*)
                        FROM Randevular
                        WHERE durum = 'Bekliyor'
                          AND silindi_mi = 0";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL OnayBekleyenRandevuSayisi Hatasi: {ex.Message}");
                return 0;
            }
        }

        public static int BekleyenHastaSayisi()
        {
            const string query = @"
                SELECT COUNT(*)
                FROM Randevular
                WHERE DATE(randevu_tarihi) = CURDATE()
                  AND durum = 'Bekliyor'
                  AND silindi_mi = 0";
            return ExecuteScalar<int>(query);
        }

        public static int AktifDoktorSayisi()
        {
            const string query = @"
                SELECT COUNT(DISTINCT d.id)
                FROM Doktorlar d
                JOIN Doktor_calisma_saatleri dcs ON d.id = dcs.doktor_id
                WHERE dcs.gun = WEEKDAY(CURDATE()) + 1
                  AND d.silindi_mi = 0";
            return ExecuteScalar<int>(query);
        }

        public static int ToplamHastaSayisi()
        {
            const string query = @"
                SELECT COUNT(*)
                FROM Hastalar
                WHERE silindi_mi = 0";
            return ExecuteScalar<int>(query);
        }

        public static int HastaKaydet(string tcNo, string ad, string soyad, string cinsiyet,
            string kanGrubu, DateTime dogumTarihi, decimal? boy, int? kilo,
            string telefon, string yakinTel, string eposta, string adres,
            int ilceId, string hastaNotlari)
        {
            string hamSifre = tcNo.Substring(0, 5) + dogumTarihi.Year.ToString();
            string sifreHash = ComputeSha256(hamSifre);

            const string kullaniciQuery = @"
                INSERT INTO Kullanicilar (tc_no, ad, soyad, sifre, rol)
                VALUES (@tcNo, @ad, @soyad, @sifre, 'Hasta');
                SELECT LAST_INSERT_ID();";

            const string hastaQuery = @"
                INSERT INTO Hastalar (id, cinsiyet, kan_grubu, dogum_tarihi,
                    boy, kilo, telefon, yakin_tel, eposta, adres, ilce_id, hasta_notlari)
                VALUES (@id, @cinsiyet, @kanGrubu, @dogumTarihi,
                    @boy, @kilo, @telefon, @yakinTel, @eposta, @adres, @ilceId, @hastaNotlari);";

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // --- TC kontrolu ---
                    int mevcutId = 0;
                    bool silinmisMi = false;
                    const string tcKontrol = @"
                        SELECT id, silindi_mi FROM Kullanicilar WHERE tc_no = @tcNo";
                    using (var cmd = new MySqlCommand(tcKontrol, conn))
                    {
                        cmd.Parameters.AddWithValue("@tcNo", tcNo);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                mevcutId = reader.GetInt32("id");
                                silinmisMi = reader.GetBoolean("silindi_mi");
                            }
                        }
                    }

                    if (mevcutId > 0 && !silinmisMi)
                        return -1; // bu TC sistemde zaten kayitli

                    // --- Telefon kontrolu ---
                    int telHastaId = 0;
                    bool telSilinmisMi = false;
                    const string telKontrol = @"
                        SELECT id, silindi_mi FROM Hastalar WHERE telefon = @telefon";
                    using (var cmd = new MySqlCommand(telKontrol, conn))
                    {
                        cmd.Parameters.AddWithValue("@telefon", telefon);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                telHastaId = reader.GetInt32("id");
                                telSilinmisMi = reader.GetBoolean("silindi_mi");
                            }
                        }
                    }

                    if (telHastaId > 0 && !telSilinmisMi && telHastaId != mevcutId)
                        return -1; // aktif baskasi bu telefonu kullaniyor

                    // --- Reaktivasyon: silinmis kaydi geri getir ---
                    if (mevcutId > 0 && silinmisMi)
                    {
                        using (var tx = conn.BeginTransaction())
                        {
                            const string updateKullanici = @"
                                UPDATE Kullanicilar
                                SET ad = @ad, soyad = @soyad, sifre = @sifre,
                                    silindi_mi = 0, silinme_tarihi = NULL
                                WHERE id = @id";

                            using (var cmd = new MySqlCommand(updateKullanici, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@ad", ad);
                                cmd.Parameters.AddWithValue("@soyad", soyad);
                                cmd.Parameters.AddWithValue("@sifre", sifreHash);
                                cmd.Parameters.AddWithValue("@id", mevcutId);
                                cmd.ExecuteNonQuery();
                            }

                            const string updateHasta = @"
                                UPDATE Hastalar
                                SET cinsiyet = @cinsiyet, kan_grubu = @kanGrubu,
                                    dogum_tarihi = @dogumTarihi, boy = @boy, kilo = @kilo,
                                    telefon = @telefon, yakin_tel = @yakinTel, eposta = @eposta,
                                    adres = @adres, ilce_id = @ilceId, hasta_notlari = @hastaNotlari,
                                    aktifmi = 1, silindi_mi = 0, silinme_tarihi = NULL
                                WHERE id = @id";

                            using (var cmd = new MySqlCommand(updateHasta, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@id", mevcutId);
                                cmd.Parameters.AddWithValue("@cinsiyet", cinsiyet);
                                cmd.Parameters.AddWithValue("@kanGrubu", (object)kanGrubu ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@dogumTarihi", dogumTarihi.ToString("yyyy-MM-dd"));
                                cmd.Parameters.AddWithValue("@boy", (object)boy ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@kilo", (object)kilo ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@telefon", telefon);
                                cmd.Parameters.AddWithValue("@yakinTel", string.IsNullOrWhiteSpace(yakinTel) ? (object)DBNull.Value : yakinTel);
                                cmd.Parameters.AddWithValue("@eposta", string.IsNullOrWhiteSpace(eposta) ? (object)DBNull.Value : eposta);
                                cmd.Parameters.AddWithValue("@adres", string.IsNullOrWhiteSpace(adres) ? (object)DBNull.Value : adres);
                                cmd.Parameters.AddWithValue("@ilceId", ilceId);
                                cmd.Parameters.AddWithValue("@hastaNotlari", string.IsNullOrWhiteSpace(hastaNotlari) ? (object)DBNull.Value : hastaNotlari);
                                cmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                        }
                        return mevcutId;
                    }

                    // --- Yeni kayit ---
                    using (var tx = conn.BeginTransaction())
                    {
                        int kullaniciId;
                        using (var cmd = new MySqlCommand(kullaniciQuery, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@tcNo", tcNo);
                            cmd.Parameters.AddWithValue("@ad", ad);
                            cmd.Parameters.AddWithValue("@soyad", soyad);
                            cmd.Parameters.AddWithValue("@sifre", sifreHash);
                            kullaniciId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        using (var cmd = new MySqlCommand(hastaQuery, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", kullaniciId);
                            cmd.Parameters.AddWithValue("@cinsiyet", cinsiyet);
                            cmd.Parameters.AddWithValue("@kanGrubu", (object)kanGrubu ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@dogumTarihi", dogumTarihi.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@boy", (object)boy ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@kilo", (object)kilo ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@telefon", telefon);
                            cmd.Parameters.AddWithValue("@yakinTel", string.IsNullOrWhiteSpace(yakinTel) ? (object)DBNull.Value : yakinTel);
                            cmd.Parameters.AddWithValue("@eposta", string.IsNullOrWhiteSpace(eposta) ? (object)DBNull.Value : eposta);
                            cmd.Parameters.AddWithValue("@adres", string.IsNullOrWhiteSpace(adres) ? (object)DBNull.Value : adres);
                            cmd.Parameters.AddWithValue("@ilceId", ilceId);
                            cmd.Parameters.AddWithValue("@hastaNotlari", string.IsNullOrWhiteSpace(hastaNotlari) ? (object)DBNull.Value : hastaNotlari);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return kullaniciId;
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    System.Diagnostics.Debug.WriteLine($"Mukerrer kayit: {ex.Message}");
                    return -1;
                }
                System.Diagnostics.Debug.WriteLine($"MySQL Hasta Kayit Hatasi: {ex.Message}");
                throw new Exception($"Veritabanı hatası: {ex.Message}", ex);
            }
        }

        public static DataTable SehirListesi()
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = "SELECT id, sehir_ad FROM Sehirler ORDER BY sehir_ad";
                    using (var cmd = new MySqlCommand(query, conn))
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL Sorgu Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static DataTable IlceListesi(int sehirId)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = "SELECT id, ilce_ad FROM Ilceler WHERE sehir_id = @sehirId ORDER BY ilce_ad";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sehirId", sehirId);
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL Sorgu Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static DataTable HastaArama(string ara)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT k.id, k.tc_no, k.ad, k.soyad, h.telefon,
                               h.dogum_tarihi, h.cinsiyet
                        FROM Kullanicilar k
                        JOIN Hastalar h ON k.id = h.id
                        WHERE k.rol = 'Hasta'
                          AND k.silindi_mi = 0
                          AND (k.tc_no LIKE @ara
                               OR k.ad LIKE @ara
                               OR k.soyad LIKE @ara
                               OR h.telefon LIKE @ara)
                        ORDER BY k.ad ASC
                        LIMIT 50";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ara", $"%{ara}%");
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL Hasta Arama Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static DataTable BugunkuRandevuListesi()
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT
                            TIME(r.randevu_tarihi) AS Saat,
                            CONCAT(kh.ad, ' ', kh.soyad) AS HastaAdi,
                            p.ad AS Poliklinik,
                            CONCAT(kd.ad, ' ', kd.soyad) AS Doktor,
                            r.durum AS Durum
                        FROM Randevular r
                        JOIN Hastalar h ON r.hasta_id = h.id
                        JOIN Kullanicilar kh ON h.id = kh.id
                        JOIN Doktorlar d ON r.doktor_id = d.id
                        JOIN Kullanicilar kd ON d.id = kd.id
                        JOIN Poliklinikler p ON d.klinik_id = p.id
                        WHERE DATE(r.randevu_tarihi) = CURDATE()
                          AND r.silindi_mi = 0
                        ORDER BY r.randevu_tarihi ASC";

                    using (var cmd = new MySqlCommand(query, conn))
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL Sorgu Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static DataTable OnayBekleyenRandevuListesi()
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT
                            r.id AS RandevuID,
                            DATE(r.randevu_tarihi) AS Tarih,
                            TIME(r.randevu_tarihi) AS Saat,
                            CONCAT(kh.ad, ' ', kh.soyad) AS HastaAdi,
                            p.ad AS Poliklinik,
                            CONCAT(kd.ad, ' ', kd.soyad) AS Doktor
                        FROM Randevular r
                        JOIN Hastalar h ON r.hasta_id = h.id
                        JOIN Kullanicilar kh ON h.id = kh.id
                        JOIN Doktorlar d ON r.doktor_id = d.id
                        JOIN Kullanicilar kd ON d.id = kd.id
                        JOIN Poliklinikler p ON d.klinik_id = p.id
                        WHERE r.durum = 'Bekliyor'
                          AND r.silindi_mi = 0
                        ORDER BY r.randevu_tarihi ASC";
                    using (var cmd = new MySqlCommand(query, conn))
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL OnayBekleyenRandevuListesi Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static bool RandevuOnayla(int randevuId, int onaylayanId)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;

                        cmd.CommandText = "SET @audit_user_id = @onaylayanId; SET @audit_user_rol = @rol;";
                        cmd.Parameters.AddWithValue("@onaylayanId", onaylayanId);
                        cmd.Parameters.AddWithValue("@rol", "Sekreter");
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = @"
                            UPDATE Randevular
                            SET durum = 'Onaylandi', son_islem_tarihi = NOW()
                            WHERE id = @randevuId
                              AND durum = 'Bekliyor'
                              AND silindi_mi = 0";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@randevuId", randevuId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL RandevuOnayla Hatasi: {ex.Message}");
                return false;
            }
        }

        public static bool RandevuReddet(int randevuId, int reddedenId)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;

                        cmd.CommandText = "SET @audit_user_id = @reddedenId; SET @audit_user_rol = @rol;";
                        cmd.Parameters.AddWithValue("@reddedenId", reddedenId);
                        cmd.Parameters.AddWithValue("@rol", "Sekreter");
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = @"
                            UPDATE Randevular
                            SET durum = 'Iptal'
                            WHERE id = @randevuId
                              AND durum = 'Bekliyor'
                              AND silindi_mi = 0";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@randevuId", randevuId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL RandevuReddet Hatasi: {ex.Message}");
                return false;
            }
        }

        public static int PersonelSubeId(int kullaniciId)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = "SELECT sube_id FROM Personel WHERE id = @id AND silindi_mi = 0";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", kullaniciId);
                        object result = cmd.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL PersonelSubeId Hatasi: {ex.Message}");
                return 0;
            }
        }

        public static int DoktorKlinikId(int doktorId)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = "SELECT klinik_id FROM Doktorlar WHERE id = @id AND silindi_mi = 0";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", doktorId);
                        object result = cmd.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL DoktorKlinikId Hatasi: {ex.Message}");
                return 0;
            }
        }

        public static string SubeAdi(int subeId)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = "SELECT ad FROM Subeler WHERE id = @id AND silindi_mi = 0";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", subeId);
                        return cmd.ExecuteScalar()?.ToString() ?? "";
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL SubeAdi Hatasi: {ex.Message}");
                return "";
            }
        }

        public static string PoliklinikAdi(int poliklinikId)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = "SELECT ad FROM Poliklinikler WHERE id = @id AND silindi_mi = 0";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", poliklinikId);
                        return cmd.ExecuteScalar()?.ToString() ?? "";
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL PoliklinikAdi Hatasi: {ex.Message}");
                return "";
            }
        }

        public static DataTable TumPoliklinikler(int? subeId = null)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    string query;
                    if (subeId.HasValue)
                    {
                        query = @"
                            SELECT p.id, p.ad
                            FROM Poliklinikler p
                            WHERE p.sube_id = @subeId
                            ORDER BY p.ad";
                    }
                    else
                    {
                        query = @"
                            SELECT p.id, CONCAT(s.ad, ' - ', p.ad) AS ad
                            FROM Poliklinikler p
                            JOIN Subeler s ON p.sube_id = s.id
                            ORDER BY s.ad, p.ad";
                    }
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        if (subeId.HasValue)
                            cmd.Parameters.AddWithValue("@subeId", subeId.Value);
                        using (var adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL TumPoliklinikler Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static DataTable TumDoktorlar(int? poliklinikId, int? subeId = null)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    var where = new List<string> { "d.silindi_mi = 0", "k.silindi_mi = 0" };
                    if (poliklinikId.HasValue)
                        where.Add("d.klinik_id = @klinikId");
                    if (subeId.HasValue)
                        where.Add("p.sube_id = @subeId");

                    string query = $@"
                        SELECT d.id, CONCAT(k.ad, ' ', k.soyad) AS adsoyad, d.unvan
                        FROM Doktorlar d
                        JOIN Kullanicilar k ON d.id = k.id
                        JOIN Poliklinikler p ON d.klinik_id = p.id
                        WHERE {string.Join(" AND ", where)}
                        ORDER BY k.ad ASC";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        if (poliklinikId.HasValue)
                            cmd.Parameters.AddWithValue("@klinikId", poliklinikId.Value);
                        if (subeId.HasValue)
                            cmd.Parameters.AddWithValue("@subeId", subeId.Value);
                        using (var adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL TumDoktorlar Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static DataTable RandevuYonetimiListesi(DateTime? baslangic, DateTime? bitis,
            int? poliklinikId, int? doktorId, string durum)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    var where = new List<string> { "r.silindi_mi = 0" };
                    if (baslangic.HasValue)
                        where.Add("DATE(r.randevu_tarihi) >= @baslangic");
                    if (bitis.HasValue)
                        where.Add("DATE(r.randevu_tarihi) <= @bitis");
                    if (poliklinikId.HasValue)
                        where.Add("d.klinik_id = @klinikId");
                    if (doktorId.HasValue)
                        where.Add("r.doktor_id = @doktorId");
                    if (!string.IsNullOrEmpty(durum) && durum != "Tümü")
                        where.Add("r.durum = @durum");

                    string query = $@"
                        SELECT
                            r.id AS RandevuID,
                            DATE(r.randevu_tarihi) AS Tarih,
                            TIME(r.randevu_tarihi) AS Saat,
                            CONCAT(kh.ad, ' ', kh.soyad) AS HastaAdSoyad,
                            h.telefon AS Telefon,
                            p.ad AS Poliklinik,
                            CONCAT(kd.ad, ' ', kd.soyad) AS Doktor,
                            r.durum AS Durum,
                            r.hasta_id AS HastaID,
                            DATE_FORMAT(r.olusturulma_tarihi, '%d.%m.%Y %H:%i') AS Olusturulma,
                            DATE_FORMAT(r.son_islem_tarihi, '%d.%m.%Y %H:%i') AS SonIslem
                        FROM Randevular r
                        JOIN Hastalar h ON r.hasta_id = h.id
                        JOIN Kullanicilar kh ON h.id = kh.id
                        JOIN Doktorlar d ON r.doktor_id = d.id
                        JOIN Kullanicilar kd ON d.id = kd.id
                        JOIN Poliklinikler p ON d.klinik_id = p.id
                        WHERE {string.Join(" AND ", where)}
                        ORDER BY r.randevu_tarihi DESC
                        LIMIT 500";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        if (baslangic.HasValue)
                            cmd.Parameters.AddWithValue("@baslangic", baslangic.Value.ToString("yyyy-MM-dd"));
                        if (bitis.HasValue)
                            cmd.Parameters.AddWithValue("@bitis", bitis.Value.ToString("yyyy-MM-dd"));
                        if (poliklinikId.HasValue)
                            cmd.Parameters.AddWithValue("@klinikId", poliklinikId.Value);
                        if (doktorId.HasValue)
                            cmd.Parameters.AddWithValue("@doktorId", doktorId.Value);
                        if (!string.IsNullOrEmpty(durum) && durum != "Tümü")
                            cmd.Parameters.AddWithValue("@durum", durum);
                        using (var adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL RandevuYonetimiListesi Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static bool RandevuIptalEt(int randevuId, int kullaniciId, out string hataMesaji)
        {
            hataMesaji = null;
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;

                        cmd.CommandText = "SET @audit_user_id = @kullaniciId; SET @audit_user_rol = @rol;";
                        cmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);
                        cmd.Parameters.AddWithValue("@rol", "Sekreter");
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = @"
                            UPDATE Randevular
                            SET durum = 'Iptal', son_islem_tarihi = NOW()
                            WHERE id = @randevuId
                              AND durum IN ('Bekliyor', 'Onaylandi')
                              AND silindi_mi = 0";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@randevuId", randevuId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                hataMesaji = ex.Message;
                System.Diagnostics.Debug.WriteLine($"MySQL RandevuIptalEt Hatasi: {ex.Message}");
                return false;
            }
        }

        public static DataTable SubeListesi()
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = "SELECT id, ad FROM Subeler ORDER BY ad";
                    using (var cmd = new MySqlCommand(query, conn))
                    using (var adapter = new MySqlDataAdapter(cmd))
                        adapter.Fill(dt);
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL SubeListesi Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static DataTable PoliklinikListesi(int subeId)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = "SELECT id, ad FROM Poliklinikler WHERE sube_id = @subeId ORDER BY ad";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@subeId", subeId);
                        using (var adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL PoliklinikListesi Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static DataTable DoktorListesi(int poliklinikId)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT d.id, CONCAT(k.ad, ' ', k.soyad) AS adsoyad, d.unvan
                        FROM Doktorlar d
                        JOIN Kullanicilar k ON d.id = k.id
                        WHERE d.klinik_id = @klinikId
                          AND d.silindi_mi = 0
                          AND k.silindi_mi = 0
                        ORDER BY k.ad ASC";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@klinikId", poliklinikId);
                        using (var adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL DoktorListesi Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static List<TimeSpan> DoluRandevuSaatleri(int doktorId, DateTime tarih)
        {
            var liste = new List<TimeSpan>();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT TIME(randevu_tarihi)
                        FROM Randevular
                        WHERE doktor_id = @doktorId
                          AND DATE(randevu_tarihi) = @tarih
                          AND durum != 'Iptal'
                          AND silindi_mi = 0";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@doktorId", doktorId);
                        cmd.Parameters.AddWithValue("@tarih", tarih.ToString("yyyy-MM-dd"));
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                                liste.Add(reader.GetTimeSpan(0));
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL DoluRandevuSaatleri Hatasi: {ex.Message}");
            }
            return liste;
        }

        public static DataTable DoktorCalismaSaatleri(int doktorId, DateTime tarih)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    int gun = ((int)tarih.DayOfWeek == 0) ? 7 : (int)tarih.DayOfWeek;
                    const string query = @"
                        SELECT baslangic, bitis, randevu_suresi_dk
                        FROM Doktor_calisma_saatleri
                        WHERE doktor_id = @doktorId AND gun = @gun
                        ORDER BY baslangic";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@doktorId", doktorId);
                        cmd.Parameters.AddWithValue("@gun", gun);
                        using (var adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL DoktorCalismaSaatleri Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static HashSet<int> DoktorCalismaGunleri(int doktorId)
        {
            var gunler = new HashSet<int>();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT DISTINCT gun
                        FROM Doktor_calisma_saatleri
                        WHERE doktor_id = @doktorId
                        ORDER BY gun";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@doktorId", doktorId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                                gunler.Add(Convert.ToInt32(reader["gun"]));
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL DoktorCalismaGunleri Hatasi: {ex.Message}");
            }
            return gunler;
        }

        public static bool DoktorIzinliMi(int doktorId, DateTime tarih)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT COUNT(*)
                        FROM Doktor_izinler
                        WHERE doktor_id = @doktorId
                          AND baslangic_tarihi <= @tarih
                          AND bitis_tarihi >= @tarih";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@doktorId", doktorId);
                        cmd.Parameters.AddWithValue("@tarih", tarih.ToString("yyyy-MM-dd"));
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool HastaAktifRandevuVarMi(int hastaId, int doktorId)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT COUNT(*)
                        FROM Randevular r
                        JOIN Doktorlar d ON r.doktor_id = d.id
                        WHERE r.hasta_id = @hastaId
                          AND d.klinik_id = (SELECT klinik_id FROM Doktorlar WHERE id = @doktorId)
                          AND r.durum IN ('Bekliyor', 'Onaylandi')
                          AND r.silindi_mi = 0";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@hastaId", hastaId);
                        cmd.Parameters.AddWithValue("@doktorId", doktorId);
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public static int RandevuKaydet(int hastaId, int doktorId, DateTime randevuTarihi, string sikayet)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        INSERT INTO Randevular (hasta_id, doktor_id, randevu_tarihi, sikayet, olusturulma_tarihi, son_islem_tarihi, durum)
                        VALUES (@hastaId, @doktorId, @randevuTarihi, @sikayet, NOW(), NOW(), 'Onaylandi');
                        SELECT LAST_INSERT_ID();";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@hastaId", hastaId);
                        cmd.Parameters.AddWithValue("@doktorId", doktorId);
                        cmd.Parameters.AddWithValue("@randevuTarihi", randevuTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@sikayet", string.IsNullOrWhiteSpace(sikayet) ? (object)DBNull.Value : sikayet);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1644)
                    throw;
                if (ex.Number == 1062)
                    return -1;
                System.Diagnostics.Debug.WriteLine($"MySQL RandevuKaydet Hatasi: {ex.Message}");
                return 0;
            }
        }

        public static DataTable DoktorGunlukRandevular(int doktorId)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT
                            r.id AS RandevuID,
                            r.hasta_id AS HastaID,
                            TIME(r.randevu_tarihi) AS Saat,
                            k.ad AS Ad,
                            k.soyad AS Soyad,
                            r.durum AS Durum
                        FROM Randevular r
                        JOIN Hastalar h ON r.hasta_id = h.id
                        JOIN Kullanicilar k ON h.id = k.id
                        WHERE r.doktor_id = @doktorId
                          AND DATE(r.randevu_tarihi) = CURDATE()
                          AND r.silindi_mi = 0
                        ORDER BY r.randevu_tarihi ASC";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@doktorId", doktorId);
                        using (var adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL DoktorGunlukRandevular Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static DataTable HastaProfilGetir(int hastaId)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT
                            k.tc_no, k.ad, k.soyad, k.kayit_tarihi,
                            h.cinsiyet, h.kan_grubu, h.dogum_tarihi,
                            h.boy, h.kilo, h.telefon, h.yakin_tel,
                            h.eposta, h.adres, h.ilce_id, h.hasta_notlari,
                            i.ilce_ad, i.sehir_id,
                            s.sehir_ad
                        FROM Kullanicilar k
                        JOIN Hastalar h ON k.id = h.id
                        JOIN Ilceler i ON h.ilce_id = i.id
                        JOIN Sehirler s ON i.sehir_id = s.id
                        WHERE k.id = @hastaId
                          AND k.silindi_mi = 0
                          AND h.silindi_mi = 0";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@hastaId", hastaId);
                        using (var adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MySQL HastaProfilGetir Hatasi: {ex.Message}");
            }
            return dt;
        }

        public static bool HastaProfilGuncelle(int hastaId,
            Dictionary<string, object> changedFields,
            string auditOldJson, string auditNewJson,
            string telefon, bool telefonDegisti,
            int guncelleyenId, out string hataMesaji)
        {
            hataMesaji = null;

            if (changedFields == null || changedFields.Count == 0)
                return true;

            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // Telefon benzersizlik kontrolu — sadece telefon degisti ise
                    if (telefonDegisti)
                    {
                        const string telKontrol = @"
                            SELECT id FROM Hastalar
                            WHERE telefon = @telefon AND id != @hastaId AND silindi_mi = 0";
                        using (var cmd = new MySqlCommand(telKontrol, conn))
                        {
                            cmd.Parameters.AddWithValue("@telefon", telefon);
                            cmd.Parameters.AddWithValue("@hastaId", hastaId);
                            object sonuc = cmd.ExecuteScalar();
                            if (sonuc != null && sonuc != DBNull.Value)
                            {
                                hataMesaji = "Bu telefon numarası başka bir hasta tarafından kullanılıyor.";
                                return false;
                            }
                        }
                    }

                    using (var cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;

                        // Session degiskenleri: audit kullanici + diff JSON
                        cmd.CommandText = "SET @audit_user_id = @guncId; SET @audit_user_rol = @rol;"
                                        + " SET @audit_old_json = @oldJson; SET @audit_new_json = @newJson;";
                        cmd.Parameters.AddWithValue("@guncId", guncelleyenId);
                        cmd.Parameters.AddWithValue("@rol", "Sekreter");
                        cmd.Parameters.AddWithValue("@oldJson", auditOldJson);
                        cmd.Parameters.AddWithValue("@newJson", auditNewJson);
                        cmd.ExecuteNonQuery();

                        // Dinamik SET cumlecigi: sadece degisen kolonlar
                        var setClauses = new List<string>();
                        int paramIndex = 0;
                        foreach (var kv in changedFields)
                        {
                            string paramName = "@p" + paramIndex;
                            setClauses.Add(kv.Key + " = " + paramName);
                            cmd.Parameters.AddWithValue(paramName,
                                (object)kv.Value ?? DBNull.Value);
                            paramIndex++;
                        }

                        cmd.CommandText = "UPDATE Hastalar SET " + string.Join(", ", setClauses)
                                        + " WHERE id = @hastaId";
                        cmd.Parameters.Clear();

                        paramIndex = 0;
                        foreach (var kv in changedFields)
                        {
                            string paramName = "@p" + paramIndex;
                            cmd.Parameters.AddWithValue(paramName,
                                (object)kv.Value ?? DBNull.Value);
                            paramIndex++;
                        }
                        cmd.Parameters.AddWithValue("@hastaId", hastaId);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                hataMesaji = ex.Message;
                System.Diagnostics.Debug.WriteLine($"MySQL HastaProfilGuncelle Hatasi: {ex.Message}");
                return false;
            }
        }

        public static DataTable HastaAlerjileriGetir(int hastaId)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT alerjen_adi, reaksiyon, siddet
                        FROM Hasta_alerjiler
                        WHERE hasta_id = @hastaId AND silindi_mi = 0
                        ORDER BY FIELD(siddet, 'Hayati', 'Agir', 'Orta', 'Hafif'), alerjen_adi";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@hastaId", hastaId);
                        using (var da = new MySqlDataAdapter(cmd))
                            da.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"HastaAlerjileriGetir: {ex.Message}");
            }
            return dt;
        }

        public static DataTable HastaKronikHastaliklariGetir(int hastaId)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT hastalik_adi, teshis_tarihi, aciklama
                        FROM Hasta_kronik_hastaliklar
                        WHERE hasta_id = @hastaId AND silindi_mi = 0
                        ORDER BY teshis_tarihi DESC";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@hastaId", hastaId);
                        using (var da = new MySqlDataAdapter(cmd))
                            da.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"HastaKronikHastaliklariGetir: {ex.Message}");
            }
            return dt;
        }

        public static int MuayeneKaydet(int randevuId, string sikayet, string bulgular,
            string teshis, int doktorId)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.CommandText = @"
                            SET @audit_user_id = @doktorId;
                            SET @audit_user_rol = 'Doktor';
                            INSERT INTO Muayeneler (randevu_id, sikayet, bulgular, teshis)
                            VALUES (@randevuId, @sikayet, @bulgular, @teshis);
                            SELECT LAST_INSERT_ID();";
                        cmd.Parameters.AddWithValue("@doktorId", doktorId);
                        cmd.Parameters.AddWithValue("@randevuId", randevuId);
                        cmd.Parameters.AddWithValue("@sikayet",
                            (object)sikayet ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@bulgular",
                            (object)bulgular ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@teshis", teshis);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MuayeneKaydet: {ex.Message}");
                throw;
            }
        }

        public static DataTable IlacArama(string ara)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT id, ilac_adi, barkod_no
                        FROM Ilaclar
                        WHERE silindi_mi = 0 AND ilac_adi LIKE @ara
                        ORDER BY ilac_adi
                        LIMIT 50";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ara", "%" + ara + "%");
                        using (var da = new MySqlDataAdapter(cmd))
                            da.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"IlacArama: {ex.Message}");
            }
            return dt;
        }

        public static int ReceteKaydet(int muayeneId, int doktorId)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;
                        string receteKod = "RN-" +
                            DateTime.Now.ToString("yyyyMMdd") + "-" +
                            muayeneId.ToString("D6") + "-" +
                            new Random().Next(1000, 9999).ToString();
                        cmd.CommandText = @"
                            SET @audit_user_id = @doktorId;
                            SET @audit_user_rol = 'Doktor';
                            INSERT INTO Receteler (muayene_id, recete_kod, tarih)
                            VALUES (@muayeneId, @receteKod, NOW());
                            SELECT LAST_INSERT_ID();";
                        cmd.Parameters.AddWithValue("@doktorId", doktorId);
                        cmd.Parameters.AddWithValue("@muayeneId", muayeneId);
                        cmd.Parameters.AddWithValue("@receteKod", receteKod);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"ReceteKaydet: {ex.Message}");
                throw;
            }
        }

        public static void ReceteDetayEkle(int receteId, int ilacId, string dozaj,
            string kullanimSekli, int kutuSayisi, int? kullanimSuresiGun, int doktorId)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.CommandText = @"
                            SET @audit_user_id = @doktorId;
                            SET @audit_user_rol = 'Doktor';
                            INSERT INTO Recete_detay
                                (recete_id, ilac_id, dozaj, kullanim_sekli,
                                 kutu_sayisi, kullanim_suresi_gun)
                            VALUES
                                (@receteId, @ilacId, @dozaj, @kullanimSekli,
                                 @kutuSayisi, @kullanimSuresiGun);";
                        cmd.Parameters.AddWithValue("@doktorId", doktorId);
                        cmd.Parameters.AddWithValue("@receteId", receteId);
                        cmd.Parameters.AddWithValue("@ilacId", ilacId);
                        cmd.Parameters.AddWithValue("@dozaj",
                            (object)dozaj ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@kullanimSekli",
                            (object)kullanimSekli ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@kutuSayisi", kutuSayisi);
                        cmd.Parameters.AddWithValue("@kullanimSuresiGun",
                            (object)kullanimSuresiGun ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"ReceteDetayEkle: {ex.Message}");
                throw;
            }
        }

        public static DataTable HastaGecmisiGetir(int hastaId)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    const string query = @"
                        SELECT 'Muayene' AS KayitTuru, m.muayene_tarihi AS Tarih,
                               CONCAT('Dr. ', k.ad, ' ', k.soyad) AS Doktor,
                               m.teshis AS Aciklama
                        FROM Muayeneler m
                        JOIN Randevular r ON m.randevu_id = r.id
                        JOIN Doktorlar d ON r.doktor_id = d.id
                        JOIN Kullanicilar k ON d.id = k.id
                        WHERE r.hasta_id = @hastaId AND m.silindi_mi = 0
                        UNION ALL
                        SELECT 'Lab', hl.test_tarihi, hl.test_adi,
                               CONCAT(hl.sonuc, ' (',
                                  COALESCE(hl.referans_araligi, '-'), ' ',
                                  COALESCE(hl.birim, ''), ')')
                        FROM Hasta_lab_sonuclari hl
                        WHERE hl.hasta_id = @hastaId AND hl.silindi_mi = 0
                        UNION ALL
                        SELECT 'Goruntuleme', hg.cekim_tarihi, hg.goruntuleme_tipi,
                               COALESCE(CONCAT(hg.vucut_bolgesi, ': ', hg.sonuc),
                                        hg.sonuc)
                        FROM Hasta_goruntuleme hg
                        WHERE hg.hasta_id = @hastaId AND hg.silindi_mi = 0
                        ORDER BY Tarih DESC
                        LIMIT 100";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@hastaId", hastaId);
                        using (var da = new MySqlDataAdapter(cmd))
                            da.Fill(dt);
                    }
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"HastaGecmisiGetir: {ex.Message}");
            }
            return dt;
        }
    }
}
