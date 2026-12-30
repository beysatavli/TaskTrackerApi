📋 TaskTracker API

ASP.NET Core Web API, Entity Framework Core ve PostgreSQL kullanılarak geliştirilmiş; katmanlı mimari prensiplerine uygun, ilişkisel veri tabanı yapısına sahip modern bir görev ve kategori yönetim servisidir.

🚀 Kullanılan Teknolojiler ve Mimari

• .NET 8 / ASP.NET Core Web API (Controller tabanlı RESTful mimari)
• PostgreSQL & Entity Framework Core (Code-First yaklaşımı ve Migration yönetimi)
• Dependency Injection (DI) (ITaskService & TaskManager ile iş mantığı soyutlaması)
• Global Exception Handling (ExceptionMiddleware ile merkezi hata yakalama ve standart JSON hata yanıtları)
• Data Annotations ([Required], [MinLength], [MaxLength], [Range] ile girdi doğrulama)
• Swagger / OpenAPI (İnteraktif API dokümantasyonu ve canlı test arayüzü)

📂 Proje Klasör Yapısı

Kodu Göster
Diyagram SVG'sini indir

🔗 API Uç Noktaları (Endpoints)


Görevler (/api/Tasks)


Metot	Uç Nokta	Açıklama
GET
/api/Tasks	Tüm görevleri kategori adlarıyla birlikte listeler
POST
/api/Tasks	Yeni görev oluşturur (Öncelik seviyesi ve son tarih destekli)
PUT
/api/Tasks	Mevcut bir görevi günceller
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
/api/Tasks/stats	Toplam, tamamlanan ve yüksek öncelikli görev istatistiklerini döner

Görevler (/api/Tasks)E-Tablolar'a aktar

Kategoriler (/api/Categories)


Metot	Uç Nokta	Açıklama
GET
/api/Categories	Tüm kategorileri listeler
POST
/api/Categories	Yeni kategori ekler

Kategoriler (/api/Categories)E-Tablolar'a aktar

⚙️ Kurulum ve Çalıştırma

1. Projeyi klonlayın:bash
   git clone https://github.com/kullanici-adin/TaskTrackerApi.git
   cd TaskTrackerApi/TaskTracker.Api
   Kodu dikkatli kullanın.

2. Veritabanı bağlantısını yapılandırın:
   appsettings.json dosyasındaki DefaultConnection alanını kendi PostgreSQL sunucu bilgilerinizle güncelleyin.

3. Veritabanı tablolarını oluşturun:bash
   dotnet ef database update
   Kodu dikkatli kullanın.

4. Uygulamayı başlatın:bash
   dotnet run
   Kodu dikkatli kullanın.
   Tarayıcınızda http://localhost:5013/swagger adresine giderek uç noktaları test edebilirsiniz.