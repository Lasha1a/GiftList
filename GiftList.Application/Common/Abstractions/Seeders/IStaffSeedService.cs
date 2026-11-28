namespace GiftList.Application.Common.Abstractions.Seeders;

public interface IStaffSeedService
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}