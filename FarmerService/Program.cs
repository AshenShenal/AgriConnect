
using AgriConnect.Shared.Data;
using System.Text;
using FarmerService.IServices;
using FarmerService.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers
builder.Services.AddControllers();
builder.Services.AddCors(options =>
    options.AddPolicy("AgriConnectClient", policy =>
        policy.WithOrigins("http://localhost:5141", "https://localhost:7084")
            .AllowAnyHeader()
            .AllowAnyMethod()));

// Connect to SQL Server Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var jwtKey = builder.Configuration["Jwt:Key"] ?? "AgriConnect-Development-Key-Change-In-Production";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "AgriConnect",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "AgriConnectUsers",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

// Add OpenAPI
builder.Services.AddOpenApi();

// Register Services
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<ISupplyRequestService, SupplyRequestService>();

builder.Services.AddScoped<ICropListingService, CropListingService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
// HTTPS redirection disabled for local testing
// app.UseHttpsRedirection();

app.UseCors("AgriConnectClient");

// Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map API Controllers
app.MapControllers();

// Run Application
app.Run();
