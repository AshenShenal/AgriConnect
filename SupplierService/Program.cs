using AgriConnect.Shared.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SupplierService.IServices;
using SupplierService.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddCors(options =>
    options.AddPolicy("AgriConnectClient", policy =>
        policy.WithOrigins("http://localhost:5141", "https://localhost:7084")
            .AllowAnyHeader()
            .AllowAnyMethod()));
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ISupplierService, SupplierServiceImpl>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.UseCors("AgriConnectClient");
app.UseAuthorization();
app.MapControllers();
app.Run();
