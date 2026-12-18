# LibroNet — Library Management System

**C# · ASP.NET Core 8 Web API · MVC · Entity Framework Core · SQL**

A web-based library management application for cataloguing books and physical copies, member registration, loan and return workflows, and reporting. The project demonstrates API/UI separation, role-based access, relational database design and database-level transaction workflows.

[Developer portfolio](https://github.com/DmrErdinc)

> Security note: the documented registration code is for local demonstration only. Replace any default credentials and disable publicly accessible administrator registration before deployment.

## Türkçe dokümantasyon

## 🚀 Projeyi Çalıştırma Adımları

### 1. Veritabanı Hazırlığı
```bash
# Migration'ları uygula
cd KutuphaneOtomasyon-DataAccess
dotnet ef database update --project ../KutuphaneOtomasyon
```

### 2. API Sunucusunu Başlat (Terminal 1)
```bash
cd KutuphaneOtomasyon
dotnet run
```
API: https://localhost:7084

### 3. Web Arayüzünü Başlat (Terminal 2)
```bash
cd KutuphaneOtomasyon-UI
dotnet run
```
UI: https://localhost:7144

### 4. İlk Kullanıcı Kaydı
- **Kayıt Ol** sayfasına git
- Admin olmak için: `AdminCode = "ADMIN2024"`
- Normal kullanıcı için: AdminCode boş bırak

## 📚 Kullanım Senaryosu

### Adım 1: Kitap Ekle
1. **Kitaplar** menüsüne git
2. **Yeni Kitap Ekle** butonuna tıkla
3. Kitap bilgilerini gir (ISBN, Başlık, Yazar, vb.)

### Adım 2: Fiziksel Kopya Ekle
1. Kitap kartındaki **Kopyalar** (mavi ikon) butonuna tıkla
2. Raf konumu gir (örn: "A-12")
3. **Kopyayı Envantere Ekle** butonuna tıkla

### Adım 3: Üye Ekle
1. **Üyeler** menüsüne git
2. **Yeni Üye Ekle** butonuna tıkla
3. Üye bilgilerini gir

### Adım 4: Kitap Ödünç Ver
1. **Emanetler** menüsüne git
2. **Yeni Ödünç Ver** butonuna tıkla
3. Üye seç
4. Mevcut kopya seç
5. **Ödünç İşlemini Onayla**

### Adım 5: Kitap İade Al
1. **Emanetler** listesinde
2. Aktif ödüncün yanındaki **İade Al** butonuna tıkla

### Adım 6: Raporları İncele
1. **Raporlar** menüsüne git
2. En çok okunan kitapları gör
3. Aktif emanetleri ve gecikmeleri takip et
4. Üye aktivitelerini incele

## 🎯 Özellikler

### ✅ Kitap Yönetimi
- Kitap ekleme, güncelleme, silme
- Fiziksel kopya takibi
- Raf konumu yönetimi

### ✅ Üye Yönetimi
- Üye kayıt sistemi
- Rol bazlı yetkilendirme (Yönetici/Okuyucu)
- Üye durumu takibi (Aktif/Pasif)

### ✅ Ödünç Verme Sistemi
- Otomatik 14 günlük ödünç süresi
- Maksimum 3 aktif ödünç limiti
- Kopya durumu kontrolü (Mevcut/Ödünçte/Hasarlı/Kayıp)
- Transaction güvenliği (Stored Procedures)

### ✅ Raporlama
- En çok okunan 10 kitap (son 30 gün)
- Aktif emanetler ve gecikme takibi
- Üye bazında okuma istatistikleri

### ✅ Güvenlik
- JWT tabanlı kimlik doğrulama
- Rol bazlı yetkilendirme
- Admin paneli koruması

## 🛠️ Teknolojiler

- **Backend**: ASP.NET Core 8.0 Web API
- **Frontend**: ASP.NET Core MVC (Razor Pages)
- **Database**: SQL Server / PostgreSQL
- **ORM**: Entity Framework Core
- **Auth**: ASP.NET Identity + JWT
- **UI**: Bootstrap 5 + Custom Dark Theme

## 📝 Veritabanı Nesneleri

### Views
- `vw_active_loans`: Aktif ödünçler
- `vw_top_books_last30`: Son 30 günün popüler kitapları

### Stored Procedures
- `sp_borrow_copy`: Kitap ödünç verme
- `sp_return_copy`: Kitap iade alma

### Functions
- `fn_top_books_between`: Tarih aralığına göre popüler kitaplar

## 🎨 Tasarım Özellikleri

- **Premium Dark Theme**: Glassmorphism efektleri
- **Responsive Design**: Mobil uyumlu
- **Smooth Animations**: Hover ve transition efektleri
- **Modern UI**: Gradient butonlar, badge'ler, ikonlar

## ⚠️ Önemli Notlar

1. **Kopya Eklemeyi Unutmayın**: Kitap ekledikten sonra mutlaka fiziksel kopya ekleyin
2. **Admin Kodu**: İlk admin kullanıcısı için `ADMIN2024` kodunu kullanın
3. **Ödünç Limiti**: Bir üye aynı anda en fazla 3 kitap alabilir
4. **Durum Kontrolü**: Sadece "Mevcut" durumundaki kopyalar ödünç verilebilir

## 🐛 Sorun Giderme

### Kopya Listesi Boş Görünüyor
- Kitaplar → Kopyalar → Raf konumu ekleyin

### Ödünç Verme Çalışmıyor
- Kopyaların durumunu kontrol edin (Mevcut olmalı)
- Üyenin aktif ödünç sayısını kontrol edin (max 3)

### Build Hataları
```bash
# Tüm işlemleri kapat
taskkill /F /IM dotnet.exe /T
taskkill /F /IM KutuphaneOtomasyon.exe /T

# Temizle ve derle
dotnet clean
dotnet build
```

## 📧 İletişim

Proje Sahibi: [Erdinç Demir](https://github.com/DmrErdinc)
Portföy: [ED Software](https://www.edsoftwaree.com/)

---
**LibroNet** - Modern Kütüphane Yönetim Sistemi 📚
