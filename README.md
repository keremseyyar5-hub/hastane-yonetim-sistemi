# Hastane Yönetim Uygulaması

C# Windows Forms ve MySQL kullanılarak geliştirilmiş masaüstü hastane yönetim uygulaması. Uygulama, sekreter ve doktor rollerine göre farklı çalışma ekranları sunar.

> **Proje durumu:** Windows VPS üzerinde Release derlemesi çalıştırıldı ve MySQL veritabanına bağlantı doğrulandı. Bu proje şu an bir Windows masaüstü uygulamasıdır; tarayıcıdan açılan bir web uygulaması değildir.

## Özellikler

### Sekreter işlemleri
- Sekreter kullanıcı girişi
- Hasta kaydı oluşturma
- Hasta arama ve hasta profili görüntüleme
- Randevu oluşturma ve randevu yönetimi
- Randevu durumunu görüntüleme ve uygun işlemleri yapma
- Doktor takvimini görüntüleme

### Doktor işlemleri
- Doktor kullanıcı girişi
- Günlük randevuları görüntüleme
- Doktor takviminde randevuları görüntüleme
- Muayene akışında hasta ve randevu bilgilerine erişme
- Muayene/teşhis bilgisi kaydetme akışı

### Randevu akışı
- Şube, poliklinik, doktor ve tarih seçimi
- Doktorun çalışma günleri ve uygun saat aralıklarına göre randevu saati seçimi
- Randevuların sekreter ve doktor ekranlarında görüntülenmesi

## Teknolojiler

- C#
- Windows Forms (.NET Framework 4.7.2)
- MySQL 8.x
- MySql.Data (ADO.NET sağlayıcısı)
- Visual Studio

## Mimari ve veritabanı

Uygulama masaüstü istemcisi olarak çalışır ve MySQL veritabanıyla `MySql.Data` üzerinden iletişim kurar. Veritabanı işlemleri `DatabaseManager` sınıfında toplanmıştır. Kullanıcı rolleri ve iş akışları uygulama tarafında ayrıştırılmıştır.

Veritabanı adı: `hastane_db`  
Uygulama veritabanı kullanıcısı: `hastane_app`

Veritabanı parolası kaynak koda yazılmaz. Uygulama, Windows ortam değişkenlerinden `HASTANE_DB_PASSWORD` değerini okur. Sunucu/port/veritabanı/kullanıcı ayarlarını kendi kurulum ortamınıza göre `DatabaseManager.cs` içinden kontrol edin.

## Kurulum özeti

1. Visual Studio'da çözümü/projeyi açın.
2. Gerekli NuGet paketlerinin geri yüklenmesini sağlayın.
3. MySQL 8.x üzerinde `hastane_db` veritabanını ve proje SQL betiğinde tanımlanan tablo/trigger yapısını oluşturun.
4. Uygulamanın bağlanacağı MySQL kullanıcısını oluşturun ve yalnızca gerekli veritabanı izinlerini verin.
5. Uygulamayı çalıştıran Windows hesabında `HASTANE_DB_PASSWORD` ortam değişkenini tanımlayın. Değer, `hastane_app` kullanıcısının parolası olmalıdır.
6. Visual Studio'da **Release** yapılandırmasını seçip projeyi derleyin.
7. Çıktı klasöründeki tüm dosyaları birlikte dağıtın; yalnızca `.exe` dosyasını kopyalamayın.

> Ortam değişkeni tanımlandıktan sonra uygulama yeni bir işlem olarak başlatılmalıdır. Açık uygulama süreçleri yeni ortam değişkenlerini otomatik olarak almaz.

## Doğrulanan senaryolar

Geliştirme ve VPS kurulumunda aşağıdaki temel akışlar denendi:

- MySQL bağlantısı ve uygulama kullanıcısı ile oturum açma
- Sekreter ve doktor kullanıcı girişi
- Hasta kaydı, arama ve profil görüntüleme
- Randevu oluşturma
- Randevunun sekreter ve doktor ekranlarında görüntülenmesi

## Ekran görüntüleri

GitHub'a yüklemeden önce uygulamadan alınmış, gerçek kişi bilgisi içermeyen ekran görüntülerini `docs/screenshots/` klasörüne ekleyin. Örnek dosya adları:

- `login.png`
- `secretary-dashboard.png`
- `patient-search.png`
- `appointment-management.png`
- `doctor-calendar.png`

Ekran görüntülerinde gerçek veya kişisel hasta verisi, TC kimlik numarası, telefon, e-posta ya da parola bulunmamalıdır. Yalnızca yapay/demo kayıtlar kullanın.

## Güvenlik notları ve geliştirme hedefleri

- Gerçek hasta verilerini GitHub'a, ekran görüntülerine veya demo veritabanına koymayın.
- Veritabanı parolası, Windows VPS parolası ve diğer gizli anahtarlar kaynak koda eklenmemelidir.
- Kimlik doğrulama kodundaki mevcut SHA-256 parola özeti, üretim ortamı için yeterli parola saklama yöntemi değildir. Üretim kullanımı öncesinde PBKDF2, bcrypt veya Argon2 gibi tuzlu ve maliyetli parola türetme yöntemi kullanılmalıdır.
- Gerçek sağlık verileriyle kullanım öncesinde yetkilendirme, denetim kayıtları, yedekleme, veri koruma ve güvenlik kontrolleri ayrıca gözden geçirilmelidir.
- Bu depo portföy/eğitim amaçlı sunum içindir; üretim ortamında kullanılmaya hazır bir sağlık bilgi sistemi olarak değerlendirilmemelidir.

## Katkı

Bu proje bir ekip çalışmasıdır. Portföy sunumunda kendi katkınızı doğru ve somut biçimde belirtin (ör. geliştirdiğiniz ekranlar, yazdığınız veritabanı işlemleri, hata giderme veya dağıtım adımları). Ekip arkadaşınızın katkılarını kendinize mal etmeyin.
