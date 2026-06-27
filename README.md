# OnlineMarketAPI

ASP.NET Core 8 Web API — 3 layerli (DAL / BLL / UI) Online Bazar sistemi.

## Layihənin Strukturu

```
OnlineMarketAPI/
├── OMA.DAL/          ← Data Access Layer (EF Core, Entity-lər, DB Context)
├── OMA.BLL/          ← Business Logic Layer (Service-lər, DTO-lar, Interface-lər)
└── OMA.UI/           ← Presentation Layer (API Controller-lər, Program.cs)
```

## Başlamaq üçün

### Tələblər
- Visual Studio 2022
- .NET 8 SDK
- SQL Server LocalDB (VS ilə avtomatik qurulur)

### Addımlar

1. `OnlineMarketAPI.sln` faylını Visual Studio 2022-də açın
2. `OMA.UI/appsettings.json` faylında connection string-i yoxlayın (LocalDB default-dur)
3. Startup layihəsi olaraq `OMA.UI`-ni seçin
4. **F5** ilə işə salın — DB avtomatik yaranır
5. Swagger UI açılır: `https://localhost:{port}/swagger`

## API Endpoint-lər

| Method | Endpoint | Açıqlama |
|--------|----------|----------|
| GET | `/api/products` | Bütün məhsullar |
| GET | `/api/products/{id}` | ID-yə görə məhsul |
| GET | `/api/products/category/{id}` | Kateqoriyaya görə |
| POST | `/api/products` | Yeni məhsul |
| PUT | `/api/products/{id}` | Məhsulu yenilə |
| DELETE | `/api/products/{id}` | Məhsulu sil (soft) |
| GET | `/api/categories` | Bütün kateqoriyalar |
| POST | `/api/categories` | Yeni kateqoriya |
| GET | `/api/orders` | Bütün sifarişlər |
| GET | `/api/orders/user/{userId}` | İstifadəçinin sifarişləri |
| POST | `/api/orders/{userId}` | Yeni sifariş |
| PATCH | `/api/orders/{id}/status` | Status yenilə |
| POST | `/api/users/register` | Qeydiyyat |
| POST | `/api/users/login` | Giriş |
