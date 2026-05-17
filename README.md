# 🌐 Nurgül Elmalı - Kişisel Portfolyo Sitesi

ASP.NET MVC5 ile geliştirilmiş, tam yönetilebilir bir kişisel portfolyo uygulaması.

## 🚀 Canlı Demo
[http://nurgulelmali.somee.com](http://nurgulelmali.somee.com)

## 📋 Proje Hakkında

Bu proje, kişisel bilgilerin, yeteneklerin, projelerin ve deneyimlerin dinamik olarak yönetilebildiği bir portfolyo sitesidir. Tüm içerikler admin paneli üzerinden kolayca güncellenebilir.

## ✨ Özellikler

- 🔐 **Güvenli Admin Paneli** — Giriş yapılmadan erişilemeyen yönetim arayüzü
- 👤 **Hakkımda** — Kişisel bilgiler ve profil fotoğrafı yönetimi
- 🛠️ **Yetenekler** — Skill bazlı proje galerisi, her teknoloji için çoklu proje ve görsel desteği
- 💼 **Deneyimler** — İş deneyimleri ve staj bilgileri
- 🎓 **Eğitim** — Eğitim geçmişi ve not bilgileri
- 🏆 **Sertifikalar** — Sertifika yönetimi, aktif/süresi dolmuş durum takibi
- ❤️ **İlgi Alanları** — Hobi ve ilgi alanları yönetimi
- 📱 **Sosyal Medya** — Dinamik sosyal medya link yönetimi
- 📩 **İletişim** — Ziyaretçi mesajlarının kaydedilmesi ve admin panelinden yönetimi

## 🛠️ Kullanılan Teknolojiler

- **Backend:** ASP.NET MVC5, C#, Entity Framework 6
- **Veritabanı:** MS SQL Server
- **Frontend:** Bootstrap 5, Bootstrap Icons, HTML5, CSS3, JavaScript
- **Deployment:** Somee.com (Windows Hosting)

## ⚙️ Kurulum

1. Repoyu klonla:
```bash
   git clone https://github.com/nrglelml/MVCPortfolio.git
```

2. `Web.config.example` dosyasını `Web.config` olarak kopyala:
```bash
   cp Web.config.example Web.config
```

3. `Web.config` içindeki connection string'i kendi veritabanı bilgilerinle güncelle

4. SQL Server'da veritabanını oluştur ve projeyi çalıştır

## 📁 Proje Yapısı

MVCPortfolio/
├── Controllers/
│   ├── HomeController.cs       # Public sayfa yönetimi
│   ├── AdminController.cs      # Admin panel işlemleri
│   └── LoginController.cs      # Giriş işlemleri
├── Models/
│   ├── Entity/                 # Veritabanı modelleri
│   └── ViewModels/             # View modelleri
├── Views/
│   ├── Home/                   # Public sayfalar
│   ├── Admin/                  # Admin panel sayfaları
│   └── Shared/                 # Layout dosyaları
├── uploads/                    # Kullanıcı görselleri
├── Web.config.example          # Örnek yapılandırma
└── README.md

## 🗄️ Veritabanı Tabloları

| Tablo | Açıklama |
|-------|----------|
| Admin | Yönetici bilgileri |
| AboutMe | Kişisel bilgiler |
| Skills | Yetenek/teknoloji listesi |
| Projects | Skill'e bağlı projeler |
| ProjectImages | Proje görselleri |
| Experiences | İş deneyimleri |
| Educations | Eğitim bilgileri |
| Certificates | Sertifikalar |
| Interests | İlgi alanları |
| SocialMedia | Sosyal medya linkleri |
| Contact | İletişim mesajları |

## 📝 Lisans

Bu proje kişisel kullanım amaçlı geliştirilmiştir.
