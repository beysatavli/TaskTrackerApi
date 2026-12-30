📋 TaskTracker — Full-Stack Görev & Kategori Yönetim Uygulaması

ASP.NET Core Web API, Entity Framework Core, PostgreSQL ve React (Vite) kullanılarak geliştirilmiş; katmanlı servis mimarisine, JWT kimlik doğrulamaya, istek hız sınırlamasına (Rate Limiting) ve 2 sütunlu modern bir kullanıcı arayüzüne sahip uçtan uca (Full-Stack) görev yönetim uygulamasıdır.

🚀 Kullanılan Teknolojiler ve Mimari


Backend (ASP.NET Core Web API)

• ASP.NET Core Web API: RESTful Controller mimarisi ve CORS yapılandırması
• PostgreSQL & Entity Framework Core: Code-First yaklaşımı, ilişkisel tablolar (AppTask, Category, AppUser) ve Migration yönetimi
• JWT Authentication & SHA256: Çok kullanıcılı kayıt/giriş sistemi ve kullanıcı bazlı veri izolasyonu
• Rate Limiting: FixedWindowLimiter ile istek hız sınırlama koruması
• Dependency Injection & Service Layer: ITaskService & TaskManager ile iş mantığı soyutlaması
• Global Exception Handling: ExceptionMiddleware ile merkezi hata yakalama ve standart JSON hata yanıtları
• Data Annotations & Swagger: Girdi doğrulama kuralları ve JWT Bearer destekli interaktif API dokümantasyonu

Frontend (tasktracker-ui — React + Vite)

• React & Vite: Hızlı bileşen mimarisi ve localStorage üzerinden JWT oturum yönetimi
• 2 Sütunlu Modern Workspace: İlerleme çubuğu (Progress Bar), kategori ekleme ve görev oluşturma paneli ile geniş görev akışı
• Dinamik Arama & Filtreleme: Başlık/açıklama araması, kategori filtresi ve tamamlanma durumuna göre anlık listeleme
• Görev Düzenleme Modalı & Gecikme Uyarısı: Görevleri modal pencereden güncelleme, tek tıkla tamamlama ve son teslim tarihi geçmiş görevler için üst uyarı şeridi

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


1. Projeyi Klonlayın

bash
git clone https://github.com/beysatavli/TaskTrackerApi.git
cd TaskTrackerApi
Kodu dikkatli kullanın.

2. Backend'i (ASP.NET Core API) Başlatın

1. appsettings.json dosyasındaki DefaultConnection ve JwtSettings alanlarını kendi ortamınıza göre yapılandırın.
2. Veritabanı tablolarını oluşturun ve API sunucusunu ayağa kaldırın:bash
   dotnet ef database update
   dotnet run
   Kodu dikkatli kullanın.
   API sunucusu http://localhost:5013 adresinde, Swagger arayüzü ise http://localhost:5013/swagger adresinde çalışacaktır.

3. Frontend'i (tasktracker-ui) Başlatın

Yeni bir terminal sekmesi açarak React arayüzünü kurun ve çalıştırın:
bash
cd tasktracker-ui
npm install
npm run dev
Kodu dikkatli kullanın.
Uygulama arayüzüne tarayıcınızdan http://localhost:5173 adresinden erişebilirsiniz.