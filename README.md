📋 TaskTracker API

ASP.NET Core Web API, Entity Framework Core ve PostgreSQL kullanılarak geliştirilmiş; katmanlı servis mimarisine, JWT kimlik doğrulamaya ve istek hız sınırlamasına (Rate Limiting) sahip çok kullanıcılı görev ve kategori yönetim servisidir.

🚀 Kullanılan Teknolojiler ve Mimari

• ASP.NET Core Web API (RESTful Controller mimarisi)
• PostgreSQL & Entity Framework Core (Code-First yaklaşımı, ilişkisel tablolar ve Migration yönetimi)
• JWT Authentication & SHA256 (Çok kullanıcılı kayıt/giriş sistemi ve kullanıcı bazlı veri izolasyonu)
• Rate Limiting (FixedWindowLimiter ile istek hız sınırlama koruması)
• Dependency Injection & Service Layer (ITaskService & TaskManager ile iş mantığı soyutlaması)
• Global Exception Handling (ExceptionMiddleware ile merkezi hata yakalama ve standart JSON hata yanıtları)
• Data Annotations ([Required], [MinLength], [MaxLength], [Range] ile girdi doğrulama)
• Swagger / OpenAPI (JWT Bearer destekli interaktif API dokümantasyonu)

📂 Proje Klasör Yapısı

Kodu Göster
Diyagram SVG'sini indir

🔗 API Uç Noktaları (Endpoints)


Kimlik Doğrulama (/api/Auth)


Metot	Uç Nokta	Açıklama
POST
/api/Auth/register	Yeni kullanıcı kaydı oluşturur
POST
/api/Auth/login	Kullanıcı girişi yapar ve JWT Token üretir

Kimlik Doğrulama (/api/Auth)E-Tablolar'a aktar

Görevler (/api/Tasks) — 🔒 [Authorize] Korumalı


Metot	Uç Nokta	Açıklama
GET
/api/Tasks	Giriş yapan kullanıcıya ait görevleri kategori adlarıyla listeler
POST
/api/Tasks	Yeni görev oluşturur (Öncelik seviyesi ve son teslim tarihi destekli)
PUT
/api/Tasks	Mevcut görevi günceller
DELETE
/api/Tasks/{id}	Belirtilen ID'ye sahip görevi siler
PATCH
/api/Tasks/{id}/toggle	Görevin tamamlanma durumunu tek işlemle tersine çevirir
GET
/api/Tasks/filter	Kategori, durum, öncelik ve anahtar kelimeye göre dinamik arama yapar
GET
/api/Tasks/paged	Sayfalama (page, pageSize) ve sıralama (sortBy) destekli liste döner
GET
/api/Tasks/overdue	Son teslim tarihi geçmiş ve henüz tamamlanmamış görevleri listeler
GET
/api/Tasks/stats	Kullanıcıya özel görev istatistiklerini ve tamamlanma oranını döner

Görevler (/api/Tasks) — 🔒 [Authorize] KorumalıE-Tablolar'a aktar

Kategoriler (/api/Categories)


Metot	Uç Nokta	Açıklama
GET
/api/Categories	Tüm kategorileri listeler
POST
/api/Categories	Yeni kategori ekler

Kategoriler (/api/Categories)E-Tablolar'a aktar

⚙️ Kurulum ve Çalıştırma

1. Projeyi klonlayın:bash
   git clone https://github.com/beysatavli/TaskTrackerApi.git
   cd TaskTrackerApi
   Kodu dikkatli kullanın.

2. Veritabanı ve JWT ayarlarını yapılandırın:
   appsettings.json dosyasındaki DefaultConnection ve JwtSettings alanlarını kendi ortamınıza göre güncelleyin.

3. Veritabanı tablolarını oluşturun:bash
   dotnet ef database update
   Kodu dikkatli kullanın.

4. Uygulamayı başlatın:bash
   dotnet run
   Kodu dikkatli kullanın.
   Tarayıcınızda http://localhost:5013/swagger adresine giderek önce /api/Auth/login üzerinden aldığınız Token ile sağ üstteki Authorize kilidini açıp tüm uç noktaları test edebilirsiniz.