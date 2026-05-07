using ChronosAtelier.Application;
using ChronosAtelier.Infrastructure;
using ChronosAtelier.Infrastructure.Persistence;
using ChronosAtelier.Infrastructure.Persistence.Seeder;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "https://localhost:5173",
                "http://127.0.0.1:5173",
                "http://localhost:5174",
                "https://localhost:5174",
                "http://127.0.0.1:5174")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ChronosAtelierDbContext>();
    await dbContext.Database.MigrateAsync();
    await ChronosAtelierDbSeeder.SeedAsync(dbContext);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/openapi/v1.json", "Chronos Atelier API v1");
    });
}

app.UseCors("Frontend");
app.UseStaticFiles();
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new
{
    service = "Chronos Atelier API",
    version = "v1",
    status = "running"
}));

app.MapControllers();
app.Run();
