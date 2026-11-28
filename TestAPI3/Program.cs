
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using TestAPI3.Data;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. إعداد خدمات التطبيق
// ==========================================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDataProtection();

// ==========================================
// 2. إعداد قاعدة بيانات SQL Server
// ==========================================

var connectionString =
    builder.Configuration.GetConnectionString(
        "DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Database connection string is missing.");
}

builder.Services.AddDbContext<DataBaseContext>(options =>
{
    options.UseSqlServer(connectionString);
});

// ==========================================
// 3. إعداد نظام إدارة المستخدمين Identity
// ==========================================

builder.Services
    .AddIdentityCore<IdentityUser>(options =>
    {
        // عدم السماح بتكرار البريد الإلكتروني
        options.User.RequireUniqueEmail = true;

        // شروط كلمة المرور
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        // إعدادات قفل الحساب عند تكرار المحاولات
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;

        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(5);
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<DataBaseContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

// ==========================================
// 4. قراءة إعدادات JWT
// ==========================================

var jwtKey = builder.Configuration["Jwt:Key"];

var jwtIssuer = builder.Configuration["Jwt:Issuer"];

var jwtAudience = builder.Configuration["Jwt:Audience"];

// التحقق من وجود المفتاح السري

if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException(
        "JWT Key is missing.");
}

// التحقق من قوة المفتاح

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "JWT Key must be at least 32 bytes.");
}

// التحقق من مصدر التوكن

if (string.IsNullOrWhiteSpace(jwtIssuer))
{
    throw new InvalidOperationException(
        "JWT Issuer is missing.");
}

// التحقق من الجمهور المستهدف

if (string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "JWT Audience is missing.");
}

// ==========================================
// 5. إعداد JWT Authentication
// ==========================================

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.MapInboundClaims = false;

    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,

            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)),

            ClockSkew = TimeSpan.Zero
        };
});

// ==========================================
// 6. إعداد الصلاحيات Authorization
// ==========================================

builder.Services.AddAuthorization();

// ==========================================
// 7. إعداد Swagger والهوية التجارية
// ==========================================

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TijaraCore - Smart Business API",

        Version = "v1",

        Description =
            "TijaraCore Smart Business Management Platform. " +
            "Built with ASP.NET Core 10, SQL Server, " +
            "Entity Framework Core, Identity and JWT.",

        Contact = new OpenApiContact
        {
            Name = "TijaraCore Development Team",

            Url = new Uri(
                "https://tijaracore.runasp.net")
        }
    });

    // إعداد المصادقة داخل Swagger

    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",

            Type = SecuritySchemeType.Http,

            Scheme = "bearer",

            BearerFormat = "JWT",

            In = ParameterLocation.Header,

            Description = "Enter your JWT access token."
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});

// ==========================================
// 8. بناء التطبيق
// ==========================================

var app = builder.Build();

// ==========================================
// 9. إعداد Swagger للتطوير والاستضافة
// ==========================================

if (app.Environment.IsDevelopment() ||
    app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "TijaraCore API v1");

        options.DocumentTitle =
            "TijaraCore - Smart Business Platform";

        options.RoutePrefix = "swagger";
    });
}

// ==========================================
// 10. تأمين الاتصال
// ==========================================

app.UseHttpsRedirection();

// ==========================================
// 11. المصادقة والصلاحيات
// ==========================================

app.UseAuthentication();

app.UseAuthorization();

// ==========================================
// 12. الصفحة الرئيسية للمشروع
// ==========================================

app.MapGet("/", () => Results.Ok(new
{
    name = "TijaraCore",
    description = "Smart Business Management Platform",
    version = "1.0.0",
    status = "Running",
    framework = "ASP.NET Core 10",
    documentation = "/swagger/index.html"
}))
.AllowAnonymous()
.ExcludeFromDescription();

// ==========================================
// 13. ربط Controllers
// ==========================================

app.MapControllers();

// ==========================================
// 14. تشغيل التطبيق
// ==========================================

app.Run();
