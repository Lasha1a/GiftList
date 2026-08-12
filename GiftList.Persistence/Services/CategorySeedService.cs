using GiftList.Persistence.DataBases.Context;

namespace GiftList.Persistence.Services;

public sealed class CategorySeedService(AppDbContext dbContext)
{
    private static readonly string[] Categories =
    [
        "Beauty & Wellness", "Electronics", "Travel", "Home & Living",
        "Cash / Bank Gifts", "Toys", "Fashion", "Books", "Food & Drink"
    ];

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await dbContext.Set<Category>().AnyAsync(cancellationToken))
            return;

        foreach (var name in Categories)
        {
            var category = new Category(name, Slugify(name));
            category.SetCreationTracking("system", null);
            await dbContext.Set<Category>().AddAsync(category, cancellationToken);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static string Slugify(string name) =>
        name.ToLowerInvariant().Replace(" & ", "-").Replace(" / ", "-").Replace(" ", "-");
}