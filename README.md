\# TijaraCore – Smart Business API



An ASP.NET Core Web API for smart business and product management, designed as a foundation for a future commercial SaaS platform.



\## Technologies



\- ASP.NET Core 10

\- C# and .NET 10

\- Entity Framework Core 10

\- Microsoft SQL Server

\- ASP.NET Core Identity

\- JWT Bearer Authentication

\- Swagger / OpenAPI 3.0

\- MonsterASP.NET Cloud Hosting



\## Features



\- User registration and login

\- JWT token generation and validation

\- Protected API endpoints

\- Product management

\- CRUD operations

\- Database migrations

\- Swagger API documentation

\- Environment-based configuration



\## Authentication Endpoints



| Method | Endpoint |

|---|---|

| POST | /api/Auth/register |

| POST | /api/Auth/login |

| GET | /api/Auth/me |



\## Product Endpoints



| Method | Endpoint |

|---|---|

| GET | /api/Products |

| GET | /api/Products/{id} |

| POST | /api/Products |

| PUT | /api/Products/{id} |

| DELETE | /api/Products/{id} |



\## Online API Documentation



http://tijaracore.runasp.net/swagger/index.html



HTTPS activation is pending verification. Do not submit credentials or authentication tokens over HTTP.



\## Getting Started



1\. Install the .NET 10 SDK and SQL Server.

2\. Clone this repository.

3\. Configure the database connection and JWT settings using User Secrets or environment variables.

4\. Restore NuGet packages using `dotnet restore`.

5\. Apply Entity Framework database migrations.

6\. Start the application using `dotnet run`.

7\. Open Swagger using the local application URL.



\## Security



Sensitive credentials and production secrets must not be committed to this repository.



\## Future Development



\- Inventory management

\- Sales and purchases

\- Point of Sale (POS)

\- Accounting and financial management

\- Customer and supplier management

\- Multi-branch management

\- Business analytics

\- Flutter mobile and web applications

\- SaaS subscription management



\## Project Status



Version: 1.0.0



Local authentication and CRUD tests completed. Cloud deployment completed. Secure HTTPS access and end-to-end cloud database testing are pending.



\## Developer



Osama Ali Al-Qudsi



TijaraCore Smart Business Management Platform.

