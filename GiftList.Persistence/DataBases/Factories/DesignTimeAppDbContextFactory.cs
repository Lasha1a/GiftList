using GiftList.Persistence.DataBases.Context;
using Microsoft.EntityFrameworkCore.Design;

namespace GiftList.Persistence.DataBases.Factories;

public class DesignTimeAppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=giftlist_db;Username=postgres;Password=postgres2026");
        return new AppDbContext(optionsBuilder.Options);
    }
}