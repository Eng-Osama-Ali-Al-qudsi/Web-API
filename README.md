<div align="center">

# TijaraCore

### Smart Business Management API

![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge)
![CSharp](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL_Server-2025-CC2927?style=for-the-badge)
![JWT](https://img.shields.io/badge/JWT-Authentication-black?style=for-the-badge)
![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge)

**A foundation for intelligent business management.**

[Live API Documentation](http://tijaracore.runasp.net/swagger/index.html)

</div>

---

## Overview

TijaraCore is an ASP.NET Core Web API designed for product
management and secure user authentication, with future
expansion into a comprehensive business management platform.

## Technologies

- ASP.NET Core 10
- C# and .NET 10
- Entity Framework Core 10
- Microsoft SQL Server
- ASP.NET Core Identity
- JWT Bearer Authentication
- Swagger / OpenAPI
- MonsterASP.NET Hosting

## Authentication API

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Auth/register` | Register user |
| POST | `/api/Auth/login` | Login and generate JWT |
| GET | `/api/Auth/me` | Current user information |

## Products API

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Products` | Get all products |
| GET | `/api/Products/{id}` | Get product by ID |
| POST | `/api/Products` | Create product |
| PUT | `/api/Products/{id}` | Update product |
| DELETE | `/api/Products/{id}` | Delete product |

## Security

- ASP.NET Core Identity
- JWT authentication
- Protected API endpoints
- Password validation
- Environment variables
- User Secrets

Production credentials must never be committed to GitHub.

## Getting Started

Requires .NET 10 SDK and SQL Server.

Configure the database connection and JWT settings using
User Secrets or environment variables before running.

```bash
dotnet restore
dotnet build
dotnet run --project TestAPI3
```

Apply the existing EF Core migrations to your local database.

## Development Roadmap

- [x] ASP.NET Core Web API
- [x] Identity and JWT
- [x] Product CRUD
- [x] SQL Server database
- [x] Swagger documentation
- [x] Cloud deployment
- [ ] Production HTTPS verification
- [ ] Cloud authentication and CRUD verification
- [ ] Inventory management
- [ ] Sales and purchases
- [ ] Point of Sale (POS)
- [ ] Accounting system
- [ ] Customer and supplier management
- [ ] Business analytics
- [ ] Flutter mobile and web applications
- [ ] SaaS subscriptions

## Live Deployment

http://tijaracore.runasp.net/swagger/index.html

HTTPS activation is pending verification.
Do not send credentials or tokens over HTTP.

## Developer

**Osama Ali Al-Qudsi**

TijaraCore | Smart Business Management Platform

---

<div align="center">

**TijaraCore 2026 — Version 1.0.0**

</div>
