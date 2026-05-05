using Store001Api.Infrastructure.Persistence.Seeders;

namespace Store001Api.Infrastructure.Persistence;

public static class ApplicationDbContextSeed
{
    public static async Task SeedSampleDataAsync(ApplicationDbContext context)
    {
        // El orden de los seeders importa. Por ejemplo, los productos dependen de que las categorías ya existan.
        await CategorySeeder.SeedAsync(context);
        await ProductSeeder.SeedAsync(context);
    }
}
