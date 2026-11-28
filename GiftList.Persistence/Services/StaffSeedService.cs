using GiftList.Application.Common.Abstractions.Seeders;
using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Domain.Entities.ContextDb.StaffUsers.Enums;
using GiftList.Persistence.DataBases.Context;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GiftList.Persistence.Services;

public sealed class StaffSeedService(
    AppDbContext dbContext,
    IPasswordService passwordService,
    IConfiguration configuration,
    ILogger<StaffSeedService> logger)
    : IStaffSeedService
{
    private const int MinPasswordLength = 12;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        // Credentials come only from deployment config / env vars (StaffSeed__Email, StaffSeed__Password),
        // never from source. Without a password, no admin is created.
        var email = configuration["StaffSeed:Email"] ?? "admin@giftlist.ge";
        var password = configuration["StaffSeed:Password"];

        if (string.IsNullOrWhiteSpace(password) || password.Length < MinPasswordLength)
        {
            logger.LogInformation(
                "Staff seed skipped — StaffSeed:Password is not set (min {MinLength} chars)", MinPasswordLength);
            return;
        }

        var alreadyExists = await dbContext.Set<StaffUser>()
            .AnyAsync(s => s.Email == email, cancellationToken);

        if (alreadyExists)
        {
            logger.LogInformation("Staff seed skipped — admin already exists: {Email}", email);
            return;
        }

        var passwordHash = passwordService.HashPassword(password, out var salt);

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