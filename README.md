# 💰 Kişisel Finans Takip Uygulaması

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core%20MVC-9.0-512BD4?logo=dotnet)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-9.0.15-512BD4?logo=dotnet)
![MySQL](https://img.shields.io/badge/MySQL-8.0-4479A1?logo=mysql)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap)
![jQuery](https://img.shields.io/badge/jQuery-3.7-0769AD?logo=jquery)
![License](https://img.shields.io/badge/License-MIT-yellow)

> Gelir ve giderlerinizi kolayca takip edebileceğiniz, kategorilere ayırabileceğiniz kişisel finans yönetim platformu.

---

## 📋 İçindekiler

- [Proje Adı ve Açıklaması](#-proje-adı-ve-açıklaması)
- [Özellikler](#-özellikler)
- [Kullanılan Teknolojiler](#-kullanılan-teknolojiler)
- [Veritabanı Şeması (ERD)](#-veritabanı-şeması-erd)
- [Kurulum Adımları](#-kurulum-adımları)
- [Proje Yapısı](#-proje-yapısı)
- [API/Controller Endpoint'leri](#-apicontroller-endpointleri)
- [İş Mantığı](#-iş-mantığı)
- [Ekran Görüntüleri](#-ekran-görüntüleri)
- [Lisans](#-lisans)

---

## 🎯 Proje Adı ve Açıklaması

**Kişisel Finans Takip Uygulaması**, kullanıcıların gelir ve giderlerini kaydedip takip edebildiği, bakiye durumlarını anlık olarak görebildiği bir web uygulamasıdır.

**Amaç:** Kullanıcıların mali durumlarını kontrol altında tutmalarını sağlamak, harcama alışkanlıklarını analiz etmelerine yardımcı olmak.

**Kimler için:** Kişisel bütçesini takip etmek isteyen, gelir-gider dengesini kontrol altında tutmak isteyen herkes.

---

## ✨ Özellikler

- **Kullanıcı Yönetimi**
  - Kayıt olma (ad soyad, email, şifre)
  - Giriş yapma (email + şifre ile)
  - Oturum yönetimi (Session tabanlı)
  - Başlangıç bakiyesi (0 TL)

- **Kategori Yönetimi**
  - Gelir kategorileri (Maaş, Kira Geliri, Faiz, vb.)
  - Gider kategorileri (Fatura, Market, Ulaşım, vb.)
  - Her işlem tipi için ayrı kategoriler (Tip: "Gelir" / "Gider")
  - Kategori listeleme

- **İşlem (Gelir/Gider) Yönetimi**
  - İşlem ekleme (başlık, tutar, tip, kategori, açıklama)
  - İşlem düzenleme
  - İşlem silme
  - Tarih aralığına göre filtreleme
  - İşlem tipine göre filtreleme (Gelir / Gider / Hepsi)

- **Bakiye Yönetimi**
  - Otomatik bakiye güncelleme (gelir eklenince artar, gider eklenince azalır)
  - Düzenleme/silme işlemlerinde bakiye düzeltmesi
  - Anlık bakiye görüntüleme

- **Ana Sayfa**
  - Kullanıcı bakiyesi
  - Son 10 işlem listesi

---

## 🛠 Kullanılan Teknolojiler

| Teknoloji | Sürüm | Amaç |
|-----------|-------|------|
| ASP.NET Core MVC | 9.0 | Web uygulama framework'ü |
| Entity Framework Core | 9.0.15 | ORM - Veritabanı işlemleri |
| MySQL | 8.0+ | Veritabanı yönetim sistemi |
| MySql.EntityFrameworkCore | 9.0.15 | MySQL için EF Core sağlayıcısı |
| Bootstrap | 5 | UI bileşenleri ve responsive tasarım |
| jQuery | 3.7 | JavaScript kütüphanesi |
| .NET SDK | 9.0 | Geliştirme platformu |

---

## 🗄 Veritabanı Şeması (ERD)

### Tablolar ve Sütunlar

#### `Kullanicilar`

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int (PK, Auto Increment) | Birincil anahtar |
| AdSoyad | varchar(255) | Kullanıcının adı ve soyadı |
| Email | varchar(255) | E-posta adresi (benzersiz) |
| Sifre | varchar(255) | Şifre |
| Bakiye | decimal(18,2) | Güncel bakiye (varsayılan: 0) |
| KayitTarihi | datetime | Kayıt tarihi |

#### `Kategoriler`

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int (PK, Auto Increment) | Birincil anahtar |
| Ad | varchar(255) | Kategori adı |
| Tip | varchar(20) | Tip: "Gelir" veya "Gider" |

#### `Islemler`

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int (PK, Auto Increment) | Birincil anahtar |
| Baslik | varchar(255) | İşlem başlığı |
| Tutar | decimal(18,2) | İşlem tutarı (pozitif) |
| Tarih | datetime | İşlem tarihi |
| Tip | varchar(20) | Tip: "Gelir" veya "Gider" |
| KategoriId | int (FK) | Bağlı olduğu kategori |
| KullaniciId | int (FK) | İşlemi yapan kullanıcı |
| Aciklama | text | İşlem açıklaması (opsiyonel) |

### İlişkiler

- **Kullanici (1) ↔ (N) Islem**: Bir kullanıcının birden fazla işlemi olabilir. (Cascade Delete)
- **Kategori (1) ↔ (N) Islem**: Bir kategoriye birden fazla işlem ait olabilir. (Cascade Delete)

---

## 🚀 Kurulum Adımları

### 1. Projeyi Clone'la

```bash
git clone https://github.com/Mopakmtl/kisisel-finans-takip.git
cd kisisel-finans-takip
```

### 2. MySQL'de Veritabanı Oluştur

```sql
CREATE DATABASE FinansTakipDb;
```

### 3. Connection String'i Güncelle

`appsettings.json` dosyasını açın ve kendi MySQL bağlantı bilgilerinizi girin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=FinansTakipDb;User=root;Password=your_password;"
  }
}
```

### 4. Migration'ları Çalıştır

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

> **Not:** Eğer `dotnet ef` komutu bulunamazsa:
> ```bash
> dotnet tool install --global dotnet-ef
> ```

### 5. Projeyi Çalıştır

```bash
dotnet run
```

Uygulama varsayılan olarak `https://localhost:5001` adresinde çalışacaktır.

---

## 📁 Proje Yapısı

```
FinansTakip/
├── Controllers/
│   ├── HomeController.cs        # Ana sayfa (bakiye + son işlemler)
│   ├── IslemController.cs       # İşlem CRUD + filtreleme
│   └── KullaniciController.cs   # Kullanıcı kayıt/giriş/çıkış
├── Data/
│   └── AppDbContext.cs          # EF Core veritabanı bağlamı
├── Models/
│   ├── ErrorViewModel.cs        # Hata görüntüleme modeli
│   ├── Islem.cs                 # İşlem entity'si
│   ├── Kategori.cs              # Kategori entity'si
│   └── Kullanici.cs             # Kullanıcı entity'si
├── Views/
│   ├── Home/
│   │   └── Index.cshtml         # Ana sayfa (bakiye + son 10 işlem)
│   ├── Islem/
│   │   ├── Index.cshtml         # Tüm işlemler (filtreleme ile)
│   │   ├── Create.cshtml        # İşlem ekleme formu
│   │   └── Edit.cshtml          # İşlem düzenleme formu
│   ├── Kullanici/
│   │   ├── Register.cshtml      # Kayıt formu
│   │   └── Login.cshtml         # Giriş formu
│   ├── Shared/
│   │   └── _Layout.cshtml       # Ortak site şablonu
│   └── _ViewStart.cshtml        # Layout başlangıç ayarları
├── wwwroot/                     # Statik dosyalar
├── appsettings.json             # Uygulama yapılandırması
├── Program.cs                   # Uygulama giriş noktası
├── FinansTakip.csproj           # Proje dosyası
└── README.md                    # Bu dosya
```

---

## 🌐 API/Controller Endpoint'leri

### HomeController

| HTTP | Route | Açıklama |
|------|-------|----------|
| GET | `/` veya `/Home/Index` | Ana sayfa - bakiye ve son 10 işlem |

### KullaniciController

| HTTP | Route | Açıklama |
|------|-------|----------|
| GET | `/Kullanici/Register` | Kayıt sayfası |
| POST | `/Kullanici/Register` | Kayıt işlemi |
| GET | `/Kullanici/Login` | Giriş sayfası |
| POST | `/Kullanici/Login` | Giriş işlemi (email + şifre) |
| GET | `/Kullanici/Logout` | Oturumu kapatma |

### IslemController

| HTTP | Route | Açıklama |
|------|-------|----------|
| GET | `/Islem/Index` | Tüm işlemleri listele (filtreleme destekler) |
| GET | `/Islem/Index?tip=Gelir&baslangic=...&bitis=...` | Filtrelenmiş işlem listesi |
| GET | `/Islem/Create` | Yeni işlem ekleme formu |
| POST | `/Islem/Create` | Yeni işlemi kaydet |
| GET | `/Islem/Edit/{id}` | İşlem düzenleme formu |
| POST | `/Islem/Edit/{id}` | İşlem düzenlemeyi kaydet |
| GET | `/Islem/Delete/{id}` | İşlemi sil |

---

## 🧠 İş Mantığı

### Finansal İşlem Akışı

#### Gelir/Gider Ekleme
1. Kullanıcı "Yeni İşlem" formunda başlık, tutar, tip (Gelir/Gider), kategori ve açıklama bilgilerini girer.
2. Sistem aynı anda hem `Islemler` tablosuna kayıt ekler hem de kullanıcının bakiyesini günceller:
   - **Gelir** eklenirse: `Kullanici.Bakiye += Islem.Tutar`
   - **Gider** eklenirse: `Kullanici.Bakiye -= Islem.Tutar`

#### Gelir/Gider Düzenleme
1. Sistem önce eski işlemin bakiyeye etkisini geri alır:
   - Eski işlem Gelir ise: `Bakiye -= eskiTutar`
   - Eski işlem Gider ise: `Bakiye += eskiTutar`
2. Ardından yeni işlem bilgilerini kaydeder ve bakiyeyi yeniden günceller.

#### Gelir/Gider Silme
1. Sistem işlemin bakiyeye etkisini tersine çevirir:
   - Silinen işlem Gelir ise: `Bakiye -= tutar`
   - Silinen işlem Gider ise: `Bakiye += tutar`
2. Ardından işlem kaydını siler.

### Filtreleme Sistemi
- **Tip Filtresi**: Sadece gelirler, sadece giderler veya tümü görüntülenebilir.
- **Tarih Aralığı**: Başlangıç ve bitiş tarihlerine göre işlemler filtrelenebilir.
- Liste en yeni işlemden en eskiye doğru sıralanır.

---

## 📸 Ekran Görüntüleri

> *Ekran görüntüleri eklenecek.*

| Sayfa | Görsel |
|-------|--------|
| Ana Sayfa (Dashboard) | 🖼️ |
| İşlem Listesi | 🖼️ |
| İşlem Ekleme | 🖼️ |
| Bakiye Görünümü | 🖼️ |
| Giriş / Kayıt | 🖼️ |

---

## 📄 Lisans

Bu proje **MIT Lisansı** ile lisanslanmıştır. Daha fazla bilgi için `LICENSE` dosyasına bakınız.

---

<p align="center">⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!</p>
