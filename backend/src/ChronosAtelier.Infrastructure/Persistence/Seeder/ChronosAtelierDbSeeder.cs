using ChronosAtelier.Domain.Common;
using ChronosAtelier.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChronosAtelier.Infrastructure.Persistence.Seeder;

public static class ChronosAtelierDbSeeder
{
    public static async Task SeedAsync(ChronosAtelierDbContext dbContext, CancellationToken cancellationToken = default)
    {
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        if (await dbContext.Brands.AnyAsync(cancellationToken))
        {
            return;
        }

        var aureliusId = Guid.Parse("107d7fe2-07b0-4c47-998c-cd66a5ba395f");
        var meridianId = Guid.Parse("0e6e8ce6-7dd8-4e6d-ac7f-5486f7906f50");
        var celestiumId = Guid.Parse("7d0a7425-f3d3-43ee-b9ca-a33820865f9f");
        var monarchId = Guid.Parse("cdeeff30-a85b-43b2-b6d3-3717d8543ee6");
        var valenId = Guid.Parse("f6187374-2f0c-40e7-86da-b58e372fafb3");
        var solsticeId = Guid.Parse("263f2ebb-d8b4-4af0-ac96-e6a8f5e16004");

        var brands = new[]
        {
            BuildBrand(aureliusId, "Aurelius", "aurelius", "Haute horlogerie de presencia serena y acabados ceremoniales."),
            BuildBrand(meridianId, "Meridian", "meridian", "Cronografos de lujo para un cliente urbano y tecnico."),
            BuildBrand(celestiumId, "Celestium", "celestium", "Relojeria inspirada en exploracion oceanica y robustez refinada."),
            BuildBrand(monarchId, "Monarch", "monarch", "Piezas escultoricas para coleccionistas contemporaneos."),
            BuildBrand(valenId, "Valen", "valen", "Complicaciones GMT enfocadas en viaje y precision ejecutiva."),
            BuildBrand(solsticeId, "Solstice", "solstice", "Lenguaje heritage con sensibilidad astronomica y museistica.")
        };

        var watches = new[]
        {
            BuildWatch(Guid.Parse("c83f8c2e-a5c4-4fb5-95f9-9d3a6b5ec4b0"), aureliusId, "Aurelius Noir Tourbillon", "aurelius-noir-tourbillon", "Dress Watch", 18400m, 3, true, 99, "Una pieza de presencia serena y alta precision mecanica.", "Caja de titanio DLC de 41 mm, cristal de zafiro y correa de aligator italiano.", "https://images.example.com/aurelius-noir-tourbillon.jpg"),
            BuildWatch(Guid.Parse("ae3451ee-03c7-4c08-89e7-1b91f73fd6d2"), meridianId, "Meridian Chronograph S", "meridian-chronograph-s", "Chronograph", 12600m, 8, true, 94, "Cronografo sobrio con lectura inmediata y arquitectura deportiva.", "Movimiento automatico suizo, bisel ceramico y pulsadores satinados para un perfil urbano premium.", "https://images.example.com/meridian-chronograph-s.jpg"),
            BuildWatch(Guid.Parse("35c79c1c-70cd-49ee-9d1d-3c816c899437"), celestiumId, "Celestium Diver X", "celestium-diver-x", "Diver", 9800m, 11, false, 87, "Robustez tecnica con esfera luminiscente refinada.", "Bisel unidireccional de ceramica, hermeticidad 300 m y brazalete microajustable.", "https://images.example.com/celestium-diver-x.jpg"),
            BuildWatch(Guid.Parse("091aa08a-5cbc-4271-ae03-2ed07817c9f2"), monarchId, "Monarch Skeleton One", "monarch-skeleton-one", "Skeleton", 21400m, 2, true, 96, "Alta relojeria contemporanea con puentes visibles.", "Caja en oro rosa 18k, arquitectura skeleton multicapa y edicion limitada numerada.", "https://images.example.com/monarch-skeleton-one.jpg"),
            BuildWatch(Guid.Parse("9f50736f-c24e-441f-a779-371275ef5472"), valenId, "Valen Orbit GMT", "valen-orbit-gmt", "GMT", 13800m, 6, false, 85, "Doble huso horario con composicion limpia y sofisticada.", "Complicacion GMT independiente, rotor esqueletado visible y correa saffiano.", "https://images.example.com/valen-orbit-gmt.jpg"),
            BuildWatch(Guid.Parse("3a78fed7-8531-49e9-862b-cf62767d4334"), solsticeId, "Solstice Heritage Moon", "solstice-heritage-moon", "Moonphase", 16750m, 4, false, 91, "Esfera sectorial y fase lunar en clave heritage.", "Caja delgada de 39 mm con numerales aplicados, minuteria ferrocarril y hebilla desplegable.", "https://images.example.com/solstice-heritage-moon.jpg")
        };

        await dbContext.Brands.AddRangeAsync(brands, cancellationToken);
        await dbContext.Watches.AddRangeAsync(watches, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static Brand BuildBrand(Guid id, string name, string slug, string description)
    {
        var brand = new Brand(name, slug, description);
        SetId(brand, id);
        return brand;
    }

    private static Watch BuildWatch(Guid id, Guid brandId, string name, string slug, string type, decimal price, int stockQuantity, bool isFeatured, int popularityScore, string shortDescription, string description, string imageUrl)
    {
        var watch = new Watch(brandId, name, slug, type, price, "USD", stockQuantity, shortDescription, description, isFeatured, popularityScore, imageUrl);
        SetId(watch, id);
        return watch;
    }

    private static void SetId(Entity entity, Guid id)
    {
        typeof(Entity).GetProperty(nameof(Entity.Id))!.SetValue(entity, id);
    }
}
