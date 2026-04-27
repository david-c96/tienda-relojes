using ChronosAtelier.Application;
using ChronosAtelier.Infrastructure;
using ChronosAtelier.Infrastructure.Persistence;
using ChronosAtelier.Infrastructure.Persistence.Seeder;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "https://localhost:5173",
                "http://127.0.0.1:5173"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ChronosAtelierDbContext>();

    // Crear / actualizar tablas
    await dbContext.Database.MigrateAsync();

    // Insertar datos iniciales
    await ChronosAtelierDbSeeder.SeedAsync(dbContext);
}

app.UseCors("Frontend");
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new
{
    service = "Chronos Atelier API",
    version = "v1",
    status = "running"
}));

app.MapControllers();

app.Run();
