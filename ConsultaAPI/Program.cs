using Application.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// --- 1. Configuración de Servicios ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Configuración de la Base de Datos SQLite y el Contexto (Infrastructure)
// Uso de AddDbContext para inyectar ApplicationDbContext
// En Docker, la base de datos se guardará en /app/data para persistencia
var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "data", "RiosDelDesierto.db");
// Asegura que el directorio existe
Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// 3. Inyección de Dependencias de Repositorio (Clean Architecture)
// Mapeamos la INTERFACE (Application) con la IMPLEMENTACIÓN (Infrastructure)
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();

// 4. Inyección de Dependencias de Servicios de Reporte
builder.Services.AddScoped<IReporteService, ReporteService>();
// Configuraremos esto en el siguiente paso.
// builder.Services.AddScoped<IReporteService, ReporteService>();


// 5. Configuración CORS (Importante para que el Front-end pueda llamar a la API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              // Esto debe ser restringido a tu dominio de Front-end en producción
              .AllowAnyOrigin();
    });
});

var app = builder.Build();

// --- 6. Aplicación de Migraciones automáticamente al iniciar ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        // Aplica las migraciones pendientes automáticamente
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al aplicar las migraciones de la base de datos.");
    }
}

// --- Configuración del Pipeline HTTP ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("CorsPolicy"); // Usa la política CORS definida

app.UseAuthorization();
app.MapControllers();

app.Run();
