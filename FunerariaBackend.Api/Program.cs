using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using FunerariaBackend.Api.Endpoints;
using FunerariaBackend.Api.Middleware;
using FunerariaBackend.Application.Configuration;
using FunerariaBackend.Application.Interfaces;
using FunerariaBackend.Application.Services;
using FunerariaBackend.Domain.Interfaces;
using FunerariaBackend.Infrastructure.Auth;
using FunerariaBackend.Infrastructure.FileStorage;
using FunerariaBackend.Infrastructure.Persistence;
using FunerariaBackend.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Settings
builder.Services.Configure<FileStorageSettings>(builder.Configuration.GetSection(FileStorageSettings.SectionName));
builder.Services.Configure<StockSettings>(builder.Configuration.GetSection(StockSettings.SectionName));
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddAuthorization();

// Domain Repositories
builder.Services.AddScoped<IServicioFunerarioRepository, ServicioFunerarioRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IInventarioRepository, InventarioRepository>();
builder.Services.AddScoped<IMovimientoInventarioRepository, MovimientoInventarioRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IDocumentoServicioRepository, DocumentoServicioRepository>();
builder.Services.AddScoped<ISucursalRepository, SucursalRepository>();
builder.Services.AddScoped<IReporteFinancieroReadRepository, ReporteFinancieroReadRepository>();
builder.Services.AddScoped<IReporteFinancieroService, ReporteFinancieroService>();
builder.Services.AddScoped<IServicioCargoExtraRepository, ServicioCargoExtraRepository>();

// Infrastructure Services
builder.Services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<IFileStorage, LocalFileStorage>();

// Application Services
builder.Services.AddScoped<IServicioFunerarioService, ServicioFunerarioService>();
builder.Services.AddScoped<IInventarioService, InventarioService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IReporteService, ReporteService>();
builder.Services.AddScoped<IKpiService, KpiService>();
builder.Services.AddScoped<IServicioCargoExtraService, ServicioCargoExtraService>();
builder.Services.AddScoped<FluentValidation.IValidator<FunerariaBackend.Application.DTOs.CrearCargoExtraDto>, FunerariaBackend.Application.Validators.CrearCargoExtraValidator>();



var app = builder.Build();

// Apply migrations on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Fix corrupted migration: TotalCobrar column missing but migration marked as applied
    // Use raw SQL to check and fix
    var conn = dbContext.Database.GetDbConnection();
    conn.Open();
    using (var cmd = conn.CreateCommand())
    {
        // Check if column exists
        cmd.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'funerariadb' AND TABLE_NAME = 'ServiciosFunerarios' AND COLUMN_NAME = 'TotalCobrar'";
        var columnExists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;

        if (!columnExists)
        {
            // Check if migration record exists
            cmd.CommandText = "SELECT COUNT(*) FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206224004_AddTotalCobrarToServicioFunerario'";
            var migrationExists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;

            if (migrationExists)
            {
                // Remove bad migration record
                cmd.CommandText = "DELETE FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206224004_AddTotalCobrarToServicioFunerario'";
                cmd.ExecuteNonQuery();
            }

            // Add missing column
            cmd.CommandText = "ALTER TABLE `ServiciosFunerarios` ADD COLUMN `TotalCobrar` decimal(65,30) NOT NULL DEFAULT 0";
            cmd.ExecuteNonQuery();

            // Re-insert migration record
            cmd.CommandText = "INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`) VALUES ('20261206224004_AddTotalCobrarToServicioFunerario', '9.0.0')";
            cmd.ExecuteNonQuery();
        }
    }
    conn.Close();

    // Fix admin password hash (bcrypt for "Admin1234")
    dbContext.Database.ExecuteSqlRaw(
        "UPDATE `Usuarios` SET `PasswordHash` = '$2a$11$Zxz2ZzRLZkINFHgYBVbRAehXiy21Jlt5VuplMMqehYoFQbohBQpeu' WHERE `Email` = 'admin@funeraria.com'");

    dbContext.Database.Migrate();

    // Fix admin password hash (bcrypt for "Admin1234")
    dbContext.Database.ExecuteSqlRaw(
        "UPDATE `Usuarios` SET `PasswordHash` = '$2a$11$Zxz2ZzRLZkINFHgYBVbRAehXiy21Jlt5VuplMMqehYoFQbohBQpeu' WHERE `Email` = 'admin@funeraria.com'");
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();
app.UseStaticFiles();
app.UseCors("PermitirFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapProductoEndpoints();
app.MapInventarioEndpoints();
app.MapServicioFunerarioEndpoints();
app.MapServicioCargoExtraEndpoints();
app.MapReportesEndpoints();
app.MapReporteEndpoints();

app.Run();
