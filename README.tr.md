# Task Management System

[English](README.md) | **Türkçe**

**ASP.NET Core 8** ile **Clean Architecture** ve **CQRS** prensiplerine göre geliştirilmiş bir görev yönetimi REST API'si.
Admin kullanıcılar proje oluşturur ve görev atar; kullanıcılar kendilerine atanan görevleri takip eder, günceller ve
yorumlar üzerinden tartışır.

> Bu proje, modern .NET kalıplarını ve araçlarını denemek için hazırlanmış bir öğrenme ve portfolyo projesidir.

## Özellikler

- **Kimlik doğrulama**: JWT access token, refresh token yenileme (rotation), çıkış ve token iptali
- **Token güvenliği**: refresh token'lar veritabanında yalnızca SHA-256 özeti (hash) olarak saklanır; daha önce
  kullanılmış bir token tekrar gelirse kullanıcının tüm oturumları kapatılır; aynı token'ın aynı anda kullanımı
  optimistic concurrency ile engellenir
- **İstek sınırlama (rate limiting)**: giriş ve token yenileme uç noktaları IP adresi başına sınırlıdır
  (`429 Too Many Requests`)
- **Rol tabanlı yetkilendirme**: `Admin` ve `User` rolleri, kayıt seviyesinde kontroller (kullanıcılar yalnızca kendi
  görevlerini görür)
- **Projeler, görevler ve yorumlar**: tam CRUD, görev durum akışı (`Todo → InProgress ⇄ Completed`)
- Liste uç noktalarında **filtreleme, sıralama ve sayfalama**
- MediatR pipeline behavior içinde FluentValidation ile **doğrulama**
- RFC 7807 `ProblemDetails` ile **tutarlı hata cevapları**
- **Veritabanı seviyesinde veri bütünlüğü**: büyük-küçük harf duyarsız (`citext`) benzersiz e-posta, kullanıcı adı,
  proje adı ve (proje içinde) görev başlığı; benzersizlik ihlalleri `500` yerine `409 Conflict` olarak döner
- **Denetim kaydı (audit) ve soft delete**: `CreatedBy/At`, `UpdatedBy/At`, `DeletedBy/At` alanları bir EF Core
  interceptor'ı tarafından otomatik doldurulur; silinen kayıtlar global query filter ile gizlenir.
  Bir proje silindiğinde görevleri ve yorumları da aynı işlem (transaction) içinde silinir
- Serilog ile **yapılandırılmış loglama** (konsol ve günlük dosya)

## Teknolojiler

| Alan | Teknoloji |
|---|---|
| Framework | .NET 8, ASP.NET Core Web API |
| Veri erişimi | Entity Framework Core 8, PostgreSQL 16 (Npgsql) |
| Uygulama | MediatR (CQRS), FluentValidation |
| Güvenlik | JWT Bearer, BCrypt ile parola hash'leme |
| Loglama | Serilog |
| API dokümantasyonu | Swagger / OpenAPI |
| Test | xUnit, Moq, FluentAssertions |
| Altyapı | Docker Compose |

## Mimari

```mermaid
flowchart TD
    API[API<br/>Controller'lar, hata yönetimi, aktif kullanıcı]
    APP[Application<br/>Command'lar, query'ler, validator'lar, arayüzler]
    DOM[Domain<br/>Entity'ler, enum'lar, sabitler]
    PER[Persistence<br/>EF Core, repository'ler, migration'lar, seed]
    INF[Infrastructure<br/>JWT, refresh token, parola hash'leme]

    API --> APP
    API --> PER
    API --> INF
    APP --> DOM
    PER --> APP
    INF --> APP
```

Bağımlılıklar içe doğrudur: **Domain** hiçbir katmana bağımlı değildir. **Application** yalnızca Domain'e bağımlıdır ve
**Persistence** ile **Infrastructure** katmanlarının uyguladığı arayüzleri (repository'ler, token servisleri) tanımlar.
**API** katmanı hepsini birbirine bağlar.

```
src/
  TaskManagementSystem.API/             # Controller'lar, middleware, Program.cs
  TaskManagementSystem.Application/     # Features/<Alan>/{Commands,Queries}, behavior'lar, exception'lar
  TaskManagementSystem.Domain/          # Entity'ler, enum'lar, sabitler
  TaskManagementSystem.Infrastructure/  # Kimlik doğrulama ve güvenlik servisleri
  TaskManagementSystem.Persistence/     # DbContext, configuration'lar, repository'ler, migration'lar
tests/
  TaskManagementSystem.Application.Tests/
```

## Kurulum

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/) (PostgreSQL için)

### 1. Veritabanını başlatın

```bash
cp .env.example .env        # ardından .env içindeki POSTGRES_PASSWORD değerini belirleyin
docker compose up -d
```

### 2. Gizli değerleri ayarlayın

Gizli değerler hiçbir zaman repoda tutulmaz. Yerel geliştirmede
[.NET User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) içinde saklanır:

```bash
cd src/TaskManagementSystem.API

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=TaskManagementDB;Username=postgres;Password=<sifreniz>"
dotnet user-secrets set "Jwt:SecretKey" "$(openssl rand -base64 48)"
dotnet user-secrets set "Seed:AdminPassword" "<admin-sifresi>"
```

Windows'ta (PowerShell) JWT anahtarını şu komutla oluşturabilirsiniz:

```powershell
dotnet user-secrets set "Jwt:SecretKey" ([Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(48)))
```

Diğer ortamlarda aynı anahtarlar environment variable olarak (örneğin `Jwt__SecretKey`,
`ConnectionStrings__DefaultConnection`) veya Azure Key Vault gibi bir secret store üzerinden verilir.

### 3. API'yi çalıştırın

```bash
dotnet run --project src/TaskManagementSystem.API
```

`Development` ortamında API açılırken bekleyen migration'ları uygular; `Admin` ve `User` rollerini ve bir admin
hesabını oluşturur.

Swagger arayüzü: <http://localhost:5052/swagger>

`admin@test.com` ve `Seed:AdminPassword` olarak belirlediğiniz şifreyle giriş yapın, ardından aldığınız access
token'ı Swagger'daki **Authorize** butonuyla kullanın.

### 4. Testleri çalıştırın

```bash
dotnet test
```

## API Özeti

| Metod | Uç nokta | Erişim | Açıklama |
|---|---|---|---|
| POST | `/api/auth/login` | Herkes, istek sınırlı | Access ve refresh token al |
| POST | `/api/auth/refresh` | Herkes, istek sınırlı | Refresh token'ı yenile |
| POST | `/api/auth/logout` | Herkes | Refresh token'ı iptal et |
| POST | `/api/users` | Admin | Kullanıcı oluştur |
| GET | `/api/projects` | Giriş yapmış | Projeleri listele (sayfalı, filtrelenebilir) |
| GET | `/api/projects/{id}` | Giriş yapmış | Proje getir |
| POST | `/api/projects` | Admin | Proje oluştur |
| PUT | `/api/projects/{id}` | Admin | Proje güncelle |
| DELETE | `/api/projects/{id}` | Admin | Projeyi görevleri ve yorumlarıyla birlikte sil (soft delete) |
| GET | `/api/taskitems` | Giriş yapmış | Görevleri listele (sayfalı, filtrelenebilir) |
| GET | `/api/taskitems/{id}` | Giriş yapmış | Görev getir |
| POST | `/api/taskitems` | Admin | Görev oluştur ve ata |
| PUT | `/api/taskitems/{id}` | Admin | Görev güncelle |
| PATCH | `/api/taskitems/{id}/status` | Görevin sahibi veya Admin | Görev durumunu değiştir |
| DELETE | `/api/taskitems/{id}` | Admin | Görev sil (soft delete) |
| GET | `/api/taskcomments?taskItemId={id}` | Görevin sahibi veya Admin | Görevin yorumlarını listele |
| POST | `/api/taskcomments` | Görevin sahibi veya Admin | Yorum ekle |
| DELETE | `/api/taskcomments/{id}` | Yorumu yazan | Yorum sil |

Admin olmayan kullanıcılar yalnızca kendilerine atanan proje ve görevleri görür.

## Yol Haritası

- [x] Hash'lenmiş refresh token'lar ve tekrar kullanım tespiti, giriş istek sınırlaması
- [x] Veritabanı seviyesinde büyük-küçük harf duyarsız benzersizlik kuralları
- [ ] GitHub Actions ile CI
- [ ] Testcontainers ile entegrasyon testleri
- [ ] Health check'ler
- [ ] .NET 10'a geçiş, yerleşik OpenAPI ve Scalar
- [ ] Yerel orkestrasyon ve gözlemlenebilirlik için .NET Aspire
