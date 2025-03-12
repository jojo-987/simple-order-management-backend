using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models; // สำหรับ Swagger
using System.Text;
using DotNetEnv;
using simple_order_management_backend.Services;
using Microsoft.EntityFrameworkCore;
using simple_order_management_backend.Data;

var builder = WebApplication.CreateBuilder(args);

// โหลด .env (ถ้ามี)
Env.Load();

// อ่านค่าจาก .env หรือ appsettings.json
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                       ?? builder.Configuration.GetConnectionString("DefaultConnection");

var jwtSettings = new
{
    SecretKey = Environment.GetEnvironmentVariable("JwtSettings__SecretKey")
                ?? builder.Configuration["JwtSettings:SecretKey"],

    Issuer = Environment.GetEnvironmentVariable("JwtSettings__Issuer")
             ?? builder.Configuration["JwtSettings:Issuer"],

    Audience = Environment.GetEnvironmentVariable("JwtSettings__Audience")
               ?? builder.Configuration["JwtSettings:Audience"],

    ExpiryMinutes = int.TryParse(Environment.GetEnvironmentVariable("JwtSettings__ExpiryMinutes"), out int expiry)
                    ? expiry
                    : int.Parse(builder.Configuration["JwtSettings:ExpiryMinutes"] ?? "60")
};

// ตรวจสอบว่า SecretKey ถูกตั้งค่าหรือไม่
if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey))
{
    throw new InvalidOperationException("JWT SecretKey is not configured.");
}

// ตั้งค่า JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience
        };
    });

builder.Services.AddAuthorization();

// ✅ ลงทะเบียน OrderContext ให้กับ Dependency Injection (DI)
builder.Services.AddDbContext<OrderContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IOrderService, OrderService>();

// ✅ เพิ่ม CORS เพื่อให้ API รองรับการเรียกจาก Frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// ✅ เพิ่มการตั้งค่า Swagger (เปิดให้รองรับ Authentication)
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Simple Order Management API", Version = "v1" });

    // ✅ รองรับ JWT Authentication ใน Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer {your JWT token}'"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();



var app = builder.Build();

// ✅ ใช้ CORS ที่ตั้งค่าไว้
app.UseCors("AllowAll");

// ✅ ใช้ HTTPS Redirection (เปิดให้ API รองรับ HTTPS)
app.UseHttpsRedirection();

// ✅ เปิดใช้งาน Swagger UI ในทุก Environment
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Simple Order Management API v1");
    c.RoutePrefix = "swagger"; // เปิด Swagger UI ที่ /swagger
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
