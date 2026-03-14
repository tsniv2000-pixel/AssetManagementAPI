using AssetManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// -----------------------------------------------------------
// 1. Add Controller Support
// Enables API controllers in the application
// -----------------------------------------------------------
builder.Services.AddControllers();


// -----------------------------------------------------------
// 2. Configure Database Connection (SQL Server)
// Registers DbContext for Dependency Injection
// -----------------------------------------------------------
builder.Services.AddDbContext<AssetManagementDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


// -----------------------------------------------------------
// 3. Register Repository Layer (Data Access Layer)
// -----------------------------------------------------------

builder.Services.AddScoped<IAuthRepository, AuthRepository>();

builder.Services.AddScoped<IVendorRepository, VendorRepository>();

builder.Services.AddScoped<IAssetRepository, AssetRepository>();


// -----------------------------------------------------------
// 4. Register Service Layer (Business Logic Layer)
// -----------------------------------------------------------

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IVendorService, VendorService>();

builder.Services.AddScoped<IAssetService, AssetService>();




// -----------------------------------------------------------
// 5. Enable API Explorer (useful for debugging and Postman)
// -----------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();


// -----------------------------------------------------------
// 6. Build Application
// -----------------------------------------------------------
var app = builder.Build();


// -----------------------------------------------------------
// 7. Middleware Pipeline
// -----------------------------------------------------------

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Authorization Middleware
app.UseAuthorization();

// Map Controller Routes
app.MapControllers();


// -----------------------------------------------------------
// 8. Run Application
// -----------------------------------------------------------
app.Run();