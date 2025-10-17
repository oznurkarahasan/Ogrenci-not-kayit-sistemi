# Öğrenci Not Kayıt Sistemi (WinForms + Entity Framework 6)

Bu depo, SQL Server üzerinde tutulan öğrenci, bölüm, ders ve not verilerini yönetmek için geliştirilmiş bir Windows Forms (WinForms) uygulamasını içerir. Proje, Entity Framework 6 (Database-First, EDMX) kullanır ve .NET Framework 4.7.2 hedefler.

## İçindekiler

- Proje Özeti
- Genel Proje Açıklaması
- Mimarî ve Bileşenler
- Özellikler
- Gereksinimler
- Kurulum ve Çalıştırma
- Veritabanı Kurulumu
- SQL Kurulumu (script.sql ile)
- Yapılandırma (Connection String)
- Geliştirme Notları
- Sık Karşılaşılan Sorunlar

## Proje Özeti

- Hedef: Öğrenci ve not bilgilerinin yönetimi (giriş, görüntüleme, listeleme, kayıt).
- UI: WinForms.
- ORM: Entity Framework 6.2.0 (EDMX üzerinden).
- DB: Microsoft SQL Server (Express uyumlu).

## Genel Proje Açıklaması

Uygulama, öğrencilerin numara ve şifre ile giriş yapabildiği, ders ve not bilgilerinin yönetildiği bir masaüstü uygulamasıdır. Giriş ekranı (`FrmGiris`) üzerinden doğrulanan kullanıcılar, öğrenci paneline (`FrmOgrenciPanel`) yönlendirilir. Yönetim ekranları ile öğrenciler, bölümler ve dersler listelenebilir, yeni kayıtlar eklenebilir. Notlar ekranı üzerinden sınav/quiz/proje puanları görüntülenir ve ortalama değerler takip edilir. Veri erişimi, Entity Framework (Database-First) ile sağlanır; ilişkiler `Model1.edmx` üzerinden haritalıdır. Geliştirme/test kolaylığı için `00000`/`000` girdisi ile `FrmHarita` formuna kısayol bulunmaktadır.

## Mimarî ve Bileşenler

- Çözüm: `Proje_Ogrenci_Not.sln`
- Uygulama Projesi: `Proje_Ogrenci_Not`
  - Giriş Noktası: `Program.cs` → `Application.Run(new Formlar.FrmGiris());`
  - Formlar: `Formlar/` klasörü
    - `FrmGiris`: Kullanıcı giriş ekranı (ADO.NET ile kontrollü geçiş)
    - `FrmOgrenciPanel`, `FrmOgrenci`, `FrmOgrenciKayit`: Öğrenci işlemleri
    - `FrmBolumler`, `FrmBolumListesi`: Bölüm işlemleri
    - `FrmDersListesi`, `FrmYeniDers`: Ders işlemleri
    - `FrmNotlar`: Not görüntüleme/güncelleme
    - `FrmHarita`: Özel/yardımcı ekran (geliştirici kısayolu)
  - Veri Erişimi: `Entity/Model1.edmx` ve üretilen sınıflar
    - Varlıklar: `TBL_Ogrenci`, `TBL_Bolum`, `TBL_Dersler`, `TBL_Notlar`, `TBL_Akademisyen`
    - Görünüm/Kompleks Tip: `View_1`, `Notlar_Result` (FunctionImport)
  - Yapılandırma: `App.config`
  - Paket Yönetimi: `packages.config` (EntityFramework 6.2.0)

## Özellikler

- Öğrenci numara/şifre ile giriş (ADO.NET doğrulama)
- Öğrenci, bölüm, ders listeleri ve detay ekranları
- Not kayıtlarının (sınav/quiz/proje) görüntülenmesi ve ortalama değerleri
- Entity Framework ile veri katmanı; ilişkiler ve Function Import desteği
- Geliştirici kısayolu: `FrmGiris` ekranında numara `00000` ve şifre `000` girildiğinde `FrmHarita` açılır

## Gereksinimler

- Windows 10/11
- .NET Framework 4.7.2 Developer Pack
- Microsoft SQL Server 2012+ (SQL Server Express önerilir) ve SQL Server Management Studio (opsiyonel)
- Visual Studio 2019/2022 (Desktop development with .NET iş yükü)

## Kurulum ve Çalıştırma

1. Depoyu klonlayın veya indirin.
2. Visual Studio ile `Proje_Ogrenci_Not.sln` dosyasını açın.
3. NuGet paketlerini geri yükleyin (VS otomatik yapar). Gerekirse: Project → Manage NuGet Packages → Restore.
4. SQL Server üzerinde `OgrenciNot` isimli bir veritabanı oluşturun ve tabloları (aşağıdaki Veritabanı Kurulumu veya `script.sql`) ile kurun.
5. Bağlantı cümlesini sisteminize göre güncelleyin:
   - `App.config` içindeki `OgrenciNotEntities` bağlantısını düzenleyin.
   - `Formlar/FrmGiris.cs` içindeki ADO.NET bağlantı cümlesini düzenleyin.
6. `Proje_Ogrenci_Not` projesini Başlangıç Projesi yapın ve F5 ile çalıştırın.

> Not: Varsayılan ayarlar yerel SQL Express örneğini (`DESKTOP-...\\SQLEXPRESS`) işaret ediyor; kendi sunucu/instance adınızı kullanmalısınız.

## Veritabanı Kurulumu

Veritabanı adı: `OgrenciNot`

Modelin beklediği temel tablolar ve alanlar (özet):

- `TBL_Ogrenci`
  - `OgrenciID` (int, Identity, PK)
  - `OgrenciAd` (nvarchar(20)), `OgrenciSoyad` (nvarchar(25))
  - `OgrenciNumara` (char(5)), `OgrenciMail` (nvarchar(50))
  - `OgrenciSifre` (nvarchar(10)), `OgrenciResim` (nvarchar(100))
  - `OgrenciD_Tarihi` (date), `OgrenciBolum` (int, FK → `TBL_Bolum`)
  - `Ogrenci_durum` (bit)
- `TBL_Bolum`
  - `BolumID` (int, Identity, PK)
  - `BolumAd` (nvarchar(30))
- `TBL_Dersler`
  - `DersID` (int, Identity, PK)
  - `DersAd` (nvarchar(50))
- `TBL_Notlar`
  - `NotID` (int, Identity, PK)
  - `Sinav1/2/3`, `Quiz1/2`, `Proje` (int)
  - `Ortalama` (decimal(5,2))
  - `Ders` (int, FK → `TBL_Dersler`), `Ogrenci` (int, FK → `TBL_Ogrenci`)
- `TBL_Akademisyen` (opsiyonel kullanım)
  - `AkademisyenID` (int, Identity, PK) ve ad/soyad/ünvan/numara/şifre vb.
- (Opsiyonel) `View_1` görünümü ve `Notlar` adlı saklı yordam/function import

> Elinizde DB yedek/senaryo SQL dosyası yoksa, yukarıdaki şemayı temel alarak tabloları oluşturun ve örnek veri ekleyin. EDMX modeliniz tablo ve sütun adlarına duyarlıdır; ad/typları koruyun.

## SQL Kurulumu (script.sql ile)

Depo kökünde `script.sql` dosyası yer alır. Bu betik, `OgrenciNot` veritabanını oluşturur, tabloları ve ilişkileri kurar, `View_1` görünümünü ve `Notlar` saklı yordamını ekler.

- Betiği çalıştırma adımları (SSMS önerilir):

  1. `script.sql` dosyasını SQL Server Management Studio (SSMS) ile açın.
  2. Üstteki `USE [master]` kısmı ile başlayarak tüm betiği çalıştırmadan önce dosya yollarını kontrol edin.
  3. Şu satırlardaki MDF/LDF dosya yollarını kendi SQL Server kurulumunuza göre güncelleyin veya kaldırın:
     - `CREATE DATABASE [OgrenciNot] ... FILENAME = 'C:\\Program Files\\Microsoft SQL Server\\MSSQL16.SQLEXPRESS\\MSSQL\\DATA\\OgrenciNot.mdf'` vb.
     - Alternatif: FILENAME kısımlarını kaldırıp varsayılan veri dizinini kullanın.
  4. `Compatibility Level = 160` (SQL Server 2022) olarak ayarlanmıştır. Daha eski bir sürüm kullanıyorsanız şu değeri sürümünüze göre düşürün (örn. 150 = 2019, 140 = 2017).
  5. Betiği `Execute` ile çalıştırın.

- Notlar:
  - Betikte `AUTO_CLOSE ON` ve `ENABLE_BROKER` gibi ayarlar vardır; kurumsal ortamlarda politika gereği değiştirmeniz gerekebilir.
  - `View_1` birincil anahtar içermediğinden EF tarafından salt-okunur olarak haritalanır (tasarım uyarısı normaldir).

## Yapılandırma (Connection String)

- `App.config` (Entity Framework bağlantısı):

```
<add name="OgrenciNotEntities" connectionString="metadata=res://*/Entity.Model1.csdl|res://*/Entity.Model1.ssdl|res://*/Entity.Model1.msl;provider=System.Data.SqlClient;provider connection string=&quot;data source=SUNUCUNUZ\INSTANCE;initial catalog=OgrenciNot;integrated security=True;encrypt=False;MultipleActiveResultSets=True;App=EntityFramework&quot;" providerName="System.Data.EntityClient" />
```

- `Formlar/FrmGiris.cs` (ADO.NET ile doğrudan kullanım):

```
new SqlConnection("Data Source=SUNUCUNUZ\\INSTANCE;Initial Catalog=OgrenciNot;Integrated Security=True;Encrypt=False");
```

> Eğer SQL Authentication kullanıyorsanız, `Integrated Security=False;User ID=...;Password=...` şeklinde düzenleyin.

## Geliştirme Notları

- Hedef Çatı: `.NET Framework v4.7.2` (`Proje_Ogrenci_Not.csproj` → `TargetFrameworkVersion`)
- NuGet: `EntityFramework 6.2.0`
- EF Stratejisi: Database-First (`Entity/Model1.edmx`), `CodeGenerationStrategy=None` (POCO sınıflar TT ile üretilmiş)
- Lazy Loading: Açık (`OgrenciNotEntities` konteyneri LazyLoadingEnabled=true)
- Uygulama, `FrmGiris` ile başlar. Giriş başarılı olursa `FrmOgrenciPanel` açılır.
- Geliştirici kısayolu: `00000`/`000` girildiğinde `FrmHarita` açılır (demo/test amaçlı).

## Sık Karşılaşılan Sorunlar

- EF bağlantı hatası: Sunucu adı ya da instance yanlış olabilir. `App.config` ve `FrmGiris.cs` bağlantı cümlelerini eşleştirin.
- Giriş yapamama: `TBL_Ogrenci` tablosunda `OgrenciNumara` ve `OgrenciSifre` alanlarında uygun veri olduğundan emin olun.
- `View_1` anahtar uyarısı: Görünümde PK tanımı yoksa EF salt-okunur olarak haritalar; bu beklenen davranıştır.
- Paket restore: İnternet veya kaynak kısıtı varsa `packages/EntityFramework.6.2.0` klasörü elde mevcut; ancak yine de NuGet üzerinden restore önerilir.

## Bazı Sayfalar

![Ekran 1](docs/image1.png)

![Ekran 2](docs/image2.png)

![Ekran 3](docs/image3.png)

![Ekran 4](docs/image4.png)

![Ekran 5](docs/image5.png)

![Ekran 6](docs/image6.png)

---

Bu README, depodaki mevcut dosya, `script.sql` ve EDMX tanımlarına göre hazırlanmıştır. Farklı bir SQL Server adı/kurulumu kullanıyorsanız bağlantı cümlelerini ve veri dosyası yollarını kendi ortamınıza göre güncelleyiniz.
