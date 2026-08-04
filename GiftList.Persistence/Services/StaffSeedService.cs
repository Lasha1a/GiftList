using GiftList.Application.Common.Abstractions.Seeders;
using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Domain.Entities.ContextDb.StaffUsers.Enums;
using GiftList.Persistence.DataBases.Context;
using Microsoft.Extensions.Logging;

namespace GiftList.Persistence.Services;

public sealed class StaffSeedService(
    AppDbContext dbContext,
    IPasswordService passwordService,
    ILogger<StaffSeedService> logger)
    : IStaffSeedService
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        const string email = "admin@giftlist.ge";

        var alreadyExists = await dbContext.Set<StaffUser>()
            .AnyAsync(s => s.Email == email, cancellationToken);

        if (alreadyExists)
        {
            logger.LogInformation("Staff seed skipped — admin already exists: {Email}", email);
            return;
        }

        var passwordHash = passwordService.HashPassword("Admin123!", out var salt);

        var admin = new StaffUser(
            firstName: "System",
            lastName: "Admin",
            email: email,
            username: "admin",
            mobileNumber: null,
            passwordHash: passwordHash,
            passwordSalt: Convert.ToHexString(salt),
            role: StaffRole.SystemAdmin);

        admin.SetCreationTracking("system", null);
        admin.SetEmailConfirmed();

        await dbContext.Set<StaffUser>().AddAsync(admin, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Staff admin seeded — staffId: {StaffId}, email: {Email}", admin.Id, email);
    }
}