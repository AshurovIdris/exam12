# Library System API

ASP.NET Core 8 Web API for managing a library: users/auth, categories, books & copies, loans, and reservations.

## Stack
- ASP.NET Core 8 (Controllers)
- Entity Framework Core 8 + SQL Server
- JWT access + refresh tokens
- BCrypt password hashing
- MailKit (SMTP email for password reset codes)
- Swagger / OpenAPI

## Setup

1. **Connection string** — edit `appsettings.json` → `ConnectionStrings:DefaultConnection` to point at your SQL Server instance.
2. **JWT secret** — change `JwtSettings:Secret` to a long random string before deploying.
3. **Email (optional but needed for forgot-password flow)** — fill in `EmailSettings` with real SMTP credentials (e.g. a Gmail app password).
4. Restore & run migrations:
   ```bash
   dotnet restore
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
   (The app also calls `EnsureCreated()` + seeds an admin user and default categories on first run via `SeedData`, so migrations are optional if you're fine with `EnsureCreated`.)
5. Run:
   ```bash
   dotnet run
   ```
6. Open `/swagger` to explore and test the API.

## Default seeded admin
- Email: `admin@library.com`
- Password: `Admin@123`

**Change this password immediately in any real deployment.**

## Roles
- `Admin` — full access
- `Librarian` — manage books/categories/loans/reservations, cannot manage users or delete
- `Member` — browse books, manage own loans/reservations

## Key endpoints
- `POST /api/auth/register`, `/login`, `/refresh-token`, `/change-password`, `/forgot-password`, `/verify-code`, `/reset-password`
- `GET/POST/PUT/DELETE /api/users`
- `GET/POST/PUT/DELETE /api/categories`
- `GET/POST/PUT/DELETE /api/books`, `/api/books/copies`, `/api/books/{id}/copies`
- `GET /api/loans`, `POST /api/loans/issue`, `POST /api/loans/return`, `GET /api/loans/overdue`, `GET /api/loans/my-loans`
- `GET/POST /api/reservations`, `POST /api/reservations/{id}/cancel`, `POST /api/reservations/{id}/fulfill`

## Notes
- Fines accrue at $0.50/day for late returns and block new loans until paid.
- Returning a loan auto-promotes the oldest pending reservation for that book by holding the freed copy for 2 days.
- This project was written without network access to NuGet, so package versions were not verified against a live restore — pin/adjust versions in the `.csproj` if `dotnet restore` reports mismatches.
# exam12
